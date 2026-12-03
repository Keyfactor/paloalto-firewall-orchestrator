// Copyright 2026 Keyfactor
// 
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Keyfactor.Extensions.Orchestrator.PaloAlto.Client;
using Keyfactor.Extensions.Orchestrator.PaloAlto.Models.Responses;
using Keyfactor.Orchestrators.Common.Enums;
using Keyfactor.Orchestrators.Extensions;

namespace Keyfactor.Extensions.Orchestrator.PaloAlto
{
    public class Validators
    {
       
        public static string BuildPaloError(ErrorSuccessResponse bindingsResponseResult)
        {
            var errorResponse = string.Empty;
            foreach (var errorLine in bindingsResponseResult.LineMsg.Line) errorResponse += errorLine + ", ";

            //remove extra comma at the end
            if (!string.IsNullOrEmpty(errorResponse)) return errorResponse.Substring(0, errorResponse.Length - 2);

            return errorResponse;
        }

        private static string GetTemplateName(string storePath)
        {
            string pattern = @"\/template\/entry\[@name='([^']+)'\]";
            Regex regex = new Regex(pattern);
            Match match = regex.Match(storePath);

            string templateName = string.Empty;
            if (match.Success)
            {
                templateName = match.Groups[1].Value;
            }

            return templateName;
        }

        public static bool IsValidPanoramaFormat(string input)
        {
            string pattern = @"^/config/devices/entry\[@name='[^\]]+'\]/template/entry\[@name='[^']+'\]/config/shared$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(input);
        }

        public static bool IsValidFirewallVsysFormat(string input)
        {
            string pattern = @"^/config/devices/entry\[@name='localhost\.localdomain'\]/vsys/entry\[@name='[^']+'\]$";
            return Regex.IsMatch(input, pattern);

        }

        public static (bool valid, JobResult result) ValidateStoreProperties(JobProperties storeProperties,
            string storePath, IPaloAltoClient client, long jobHistoryId)
        {
            var errors = string.Empty;

            //Check path Validity for either panorama shared location or firewall shared location or panorama level certificates
            if (storePath != "/config/panorama" && storePath != "/config/shared" && !IsValidPanoramaFormat(storePath) && !IsValidFirewallVsysFormat(storePath) && !(IsValidPanoramaVsysFormat(storePath)))
            {
                errors +=
                    $"Path '{storePath}' is invalid needs to be /config/panorama, /config/shared or in format of /config/devices/entry[@name='localhost.localdomain']/template/entry[@name='TemplateName']/config/shared or /config/devices/entry[@name='localhost.localdomain']/template/entry[@name='TemplateName']/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='VsysName'] (the device entry names are optional)";
            }

            // If it is a firewall (store path of /) then you don't need the Group Name
            if (!storePath.Contains("template", System.StringComparison.CurrentCultureIgnoreCase))
            {
                if (!string.IsNullOrEmpty(storeProperties?.DeviceGroup))
                {
                    errors +=
                        "You do not need a device group with a Palo Alto Firewall.  It is only required for Panorama.";
                }
                if (!string.IsNullOrEmpty(storeProperties?.TemplateStack))
                {
                    errors +=
                        "You do not need a Template Stack with a Palo Alto Firewall.  It is only required for Panorama.";
                }
            }


            // Considered Panorama device if store path is not "/" and there is a valid value for store path
            if (storePath.Contains("template", System.StringComparison.CurrentCultureIgnoreCase))
            {
                if (!string.IsNullOrEmpty(storeProperties?.DeviceGroup))
                {
                    var deviceGroups = SplitResourceList(storeProperties.DeviceGroup);
                    var deviceList = client.GetDeviceGroupList().GetAwaiter().GetResult();
                    var deviceListNames = deviceList.Result.Entry.Select(p => p.Name).ToList();
                    var missingDevices = deviceGroups.Where(p => !deviceListNames.Contains(p)).ToList();
                    if (missingDevices.Any())
                    {
                        var missingString = string.Join(", ", missingDevices);
                        var validDevices = string.Join(", ", deviceListNames);
                        errors +=
                            $"Could not find Device Group(s) {missingString} in Panorama.  Valid Device Groups are: {validDevices}";
                    }
                }

                if (!string.IsNullOrEmpty(storeProperties?.TemplateStack))
                {
                    var templateStacks = SplitResourceList(storeProperties.TemplateStack);
                    var templateStackList = client.GetTemplateStackList().GetAwaiter().GetResult();
                    var templateStackListNames = templateStackList.Result.Entry.Select(p => p.Name).ToList();
                    var missingTemplateStacks = templateStacks.Where(p => !templateStackListNames.Contains(p)).ToList();
                    if (missingTemplateStacks.Any())
                    {
                        var missingString = string.Join(", ", missingTemplateStacks);
                        var validTemplateStacks = string.Join(", ", templateStackListNames);
                        errors +=
                            $"Could not find Template Stack(s) {missingString} in Panorama. Valid Template Stacks are: {validTemplateStacks}";
                    }
                }


                //Validate Template Exists in Panorama, required for Panorama
                var templateList = client.GetTemplateList();
                var templates = templateList.Result.Result.Entry.Where(d => d.Name == GetTemplateName(storePath));
                if (!templates.Any())
                {
                    errors +=
                        $"Could not find your Template In Panorama.  Valid Templates are {string.Join(",", templateList.Result.Result.Entry.Select(t => t.Name))}";
                }
            }

            var hasErrors = (errors.Length > 0);

            if (hasErrors)
            {
                var result = new JobResult
                {
                    Result = OrchestratorJobStatusJobResult.Failure,
                    JobHistoryId = jobHistoryId,
                    FailureMessage = $"The store setup is not valid. {errors}"
                };

                return (false, result);
            }

            return (true, new JobResult());
        }
        
        /// <summary>
        /// Panorama and Firewall have different constraints around certificate name. Panorama will not allow
        /// certificate names longer than 31 characters, while Firewall has this limit at 63 characters.
        /// Even if certificate is pushed to Firewall via Panorama, Panorama will reject certificate names longer than 31 characters.
        ///
        /// See: https://docs.paloaltonetworks.com/ngfw/administration/certificate-management/obtain-certificates/generate-certificate#generate-certificate-pan-os
        /// </summary>
        /// <param name="storePath">The store path the certificate will be pushed to</param>
        /// <param name="alias">The alias (logical name) of the certificate in Panorama / Firewall</param>
        /// <returns>A bool indicating if validation succeeds. If false, the JobResult contains the failure object.</returns>
        public static (bool valid, JobResult result) ValidateCertificateAlias(string storePath, string alias)
        {
            if (string.IsNullOrWhiteSpace(alias))
            {
                var result = new JobResult
                {
                    Result = OrchestratorJobStatusJobResult.Failure,
                    FailureMessage = "Certificate alias must not be empty"
                };
                
                return (false, result);
            }

            int maxLength = 63;

            if (storePath == "/config/panorama" || IsValidPanoramaFormat(storePath)  ||
                IsValidPanoramaVsysFormat(storePath))
            {
                maxLength = 31;
            }

            if (alias.Length > maxLength)
            {
                var result = new JobResult
                {
                    Result = OrchestratorJobStatusJobResult.Failure,
                    FailureMessage = $"Certificate alias '{alias}' is too long, it must not be more than {maxLength} characters. Current length: {alias.Length}"
                };

                return (false, result);
            }
            
            return (true, null);
        }

        public static bool IsValidPanoramaVsysFormat(string storePath)
        {
            // The device entry may be written with or without its name (entry or entry[@name='localhost.localdomain']).
            string pattern = @"^/config/devices/entry(\[@name='[^']+'\])?/template/entry\[@name='[^']+'\]/config/devices/entry(\[@name='[^']+'\])?/vsys/entry\[@name='[^']+'\]$";
            return Regex.IsMatch(storePath, pattern);
        }

        public static IReadOnlyCollection<string> SplitResourceList(string list)
        {
            var result = new List<string>();

            if (!string.IsNullOrWhiteSpace(list))
            {
                result.AddRange(list.Split(";").Select(s => s.Trim()));
            }
            
            return result;
        }
    }
}
