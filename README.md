<h1 align="center" style="border-bottom: none">
    Palo Alto Universal Orchestrator Extension
</h1>

<p align="center">
  <!-- Badges -->
<img src="https://img.shields.io/badge/integration_status-production-3D1973?style=flat-square" alt="Integration Status: production" />
<a href="https://github.com/Keyfactor/paloalto-firewall-orchestrator/releases"><img src="https://img.shields.io/github/v/release/Keyfactor/paloalto-firewall-orchestrator?style=flat-square" alt="Release" /></a>
<img src="https://img.shields.io/github/issues/Keyfactor/paloalto-firewall-orchestrator?style=flat-square" alt="Issues" />
<img src="https://img.shields.io/github/downloads/Keyfactor/paloalto-firewall-orchestrator/total?style=flat-square&label=downloads&color=28B905" alt="GitHub Downloads (all assets, all releases)" />
</p>

<p align="center">
  <!-- TOC -->
  <a href="#support">
    <b>Support</b>
  </a>
  ·
  <a href="#installation">
    <b>Installation</b>
  </a>
  ·
  <a href="#license">
    <b>License</b>
  </a>
  ·
  <a href="https://github.com/orgs/Keyfactor/repositories?q=orchestrator">
    <b>Related Integrations</b>
  </a>
</p>

## Overview

The Palo Alto Orchestrator Extension is an integration that can replace and inventory certificates on either a Panoroama instance or Firewall Instance, depending on the configuration.  The certificate store types that can be managed in the current version are: 

* PaloAlto - Manages the certificates themselves: inventory, deploy, renew, re-enroll, and remove. See [Test Cases](#test-cases) For Specific Use Cases that are supported.
* PASPBin (Palo Alto Service Profile Binding) - Manages SSL/TLS Service Profiles: creates a profile, binds a certificate that is already on the device to it, and optionally binds the profile to the management interface. Use it in addition to PaloAlto when the service profile and management interface assignment should be automated too.

The Palo Alto Universal Orchestrator extension implements 2 Certificate Store Types. Depending on your use case, you may elect to use one, or both of these Certificate Store Types. Descriptions of each are provided below.
- [PaloAlto](#PaloAlto)
- [PaloAltoSPBinding](#PASPBin)

## Compatibility

This integration is compatible with Keyfactor Universal Orchestrator version 10.4 and later.

## Support

The Palo Alto Universal Orchestrator extension is supported by Keyfactor. If you require support for any issues or have feature request, please open a support ticket by either contacting your Keyfactor representative or via the Keyfactor Support Portal at https://support.keyfactor.com.

> If you want to contribute bug fixes or additional enhancements, use the **[Pull requests](../../pulls)** tab.

## Requirements & Prerequisites

Before installing the Palo Alto Universal Orchestrator extension, we recommend that you install [kfutil](https://github.com/Keyfactor/kfutil). Kfutil is a command-line tool that simplifies the process of creating store types, installing extensions, and instantiating certificate stores in Keyfactor Command.

### Tested Versions

This integration has been tested and verified against the following PAN-OS versions:

| Product | Tested Version |
|---|---|
| Panorama | PAN-OS 11.2.0 |
| Firewall | PAN-OS 11.1.0 |

Compatibility with other versions is likely but not guaranteed. If you encounter issues on a different version, please open a support ticket.

## Certificate Store Types

To use the Palo Alto Universal Orchestrator extension, you **must** create the Certificate Store Types required for your use-case. This only needs to happen _once_ per Keyfactor Command instance.

The Palo Alto Universal Orchestrator extension implements 2 Certificate Store Types. Depending on your use case, you may elect to use one, or both of these Certificate Store Types.

### PaloAlto

<details><summary>Click to expand details</summary>

The **PaloAlto** (`PaloAlto`) store type manages **certificate objects** on a Palo Alto Firewall or on Panorama. It is the store type to use when you want Keyfactor Command to inventory, deploy, renew, re-enroll, or remove the certificates themselves.

| Operation | What it does |
|---|---|
| Inventory | Reports the certificates stored at the store path, with or without private keys. Trusted root certificates are included only if `Inventory Trusted Certs` is enabled. |
| Management Add | Imports a certificate, with or without its private key, under the alias supplied on the job. On Panorama, the change is committed and pushed to the configured template, template stack, and device groups. |
| Management Remove | Deletes the certificate object with the given alias. |
| Reenrollment (ODKG) | Generates the key pair on the device and enrolls the resulting CSR. |

**Use this store type when** the goal is to get a certificate onto a device and keep it current: first-time deployment, renewal, replacement, or removal.

**This store type does not create SSL/TLS Service Profiles and does not assign them to anything, including the management interface.** It only deploys the certificate object (and, where a binding already exists, replaces the certificate behind it; see [Release 2.2 Update on Entry Params](#release-22-update-on-entry-params)). If you need Keyfactor Command to create an SSL/TLS Service Profile that references a certificate, or to bind a profile to the management interface, use the **PASPBin** (Palo Alto Service Profile Binding) store type **in addition to** this one:

1. Use a **PaloAlto** store to deploy or renew the certificate on the device.
2. Then use a **PASPBin** store to bind that certificate to a service profile (and, optionally, the management interface).

The two store types are independent. Command does not run the PASPBin job automatically after the PaloAlto job, so the certificate must already exist on the device, with its private key, before the PASPBin Management Add job runs.

#### Supported Operations

| Operation    | Is Supported |
|--------------|--------------|
| Add          | ✅ Checked |
| Remove       | ✅ Checked |
| Discovery    | 🔲 Unchecked |
| Reenrollment | ✅ Checked |
| Create       | 🔲 Unchecked |

#### Store Type Creation

##### Using kfutil:
`kfutil` is a custom CLI for the Keyfactor Command API and can be used to create certificate store types.
For more information on [kfutil](https://github.com/Keyfactor/kfutil) check out the [docs](https://github.com/Keyfactor/kfutil?tab=readme-ov-file#quickstart)

   <details><summary>Click to expand PaloAlto kfutil details</summary>

   ##### Using online definition from GitHub:
   This will reach out to GitHub and pull the latest store-type definition
   ```shell
   # PaloAlto
   kfutil store-types create PaloAlto
   ```

   ##### Offline creation using integration-manifest file:
   If required, it is possible to create store types from the [integration-manifest.json](./integration-manifest.json) included in this repo.
   You would first download the [integration-manifest.json](./integration-manifest.json) and then run the following command
   in your offline environment.
   ```shell
   kfutil store-types create --from-file integration-manifest.json
   ```
   </details>

#### Manual Creation
Below are instructions on how to create the PaloAlto store type manually in
the Keyfactor Command Portal

   <details><summary>Click to expand manual PaloAlto details</summary>

   Create a store type called `PaloAlto` with the attributes in the tables below:

   ##### Basic Tab
   | Attribute | Value | Description |
   | --------- | ----- | ----- |
   | Name | PaloAlto | Display name for the store type (may be customized) |
   | Short Name | PaloAlto | Short display name for the store type |
   | Capability | PaloAlto | Store type name orchestrator will register with. Check the box to allow entry of value |
   | Supports Add | ✅ Checked | Indicates that the Store Type supports Management Add |
   | Supports Remove | ✅ Checked | Indicates that the Store Type supports Management Remove |
   | Supports Discovery | 🔲 Unchecked | Indicates that the Store Type supports Discovery |
   | Supports Reenrollment | ✅ Checked | Indicates that the Store Type supports Reenrollment |
   | Supports Create | 🔲 Unchecked | Indicates that the Store Type supports store creation |
   | Needs Server | ✅ Checked | Determines if a target server name is required when creating store |
   | Blueprint Allowed | 🔲 Unchecked | Determines if store type may be included in an Orchestrator blueprint |
   | Uses PowerShell | 🔲 Unchecked | Determines if underlying implementation is PowerShell |
   | Requires Store Password | 🔲 Unchecked | Enables users to optionally specify a store password when defining a Certificate Store. |
   | Supports Entry Password | 🔲 Unchecked | Determines if an individual entry within a store can have a password. |

   The Basic tab should look like this:

   ![PaloAlto Basic Tab](docsource/images/PaloAlto-basic-store-type-dialog.svg)

   ##### Advanced Tab
   | Attribute | Value | Description |
   | --------- | ----- | ----- |
   | Supports Custom Alias | Required | Determines if an individual entry within a store can have a custom Alias. |
   | Private Key Handling | Optional | This determines if Keyfactor can send the private key associated with a certificate to the store. |
   | PFX Password Style | Default | 'Default' - PFX password is randomly generated, 'Custom' - PFX password may be specified when the enrollment job is created (Requires the Allow Custom Password application setting to be enabled.) |

   The Advanced tab should look like this:

   ![PaloAlto Advanced Tab](docsource/images/PaloAlto-advanced-store-type-dialog.svg)

   > For Keyfactor **Command versions 24.4 and later**, a Certificate Format dropdown is available with PFX and PEM options. Ensure that **PFX** is selected, as this determines the format of new and renewed certificates sent to the Orchestrator during a Management job. Currently, all Keyfactor-supported Orchestrator extensions support only PFX.

   ##### Custom Fields Tab
   Custom fields operate at the certificate store level and are used to control how the orchestrator connects to the remote target server containing the certificate store to be managed. The following custom fields should be added to the store type:

   | Name | Display Name | Description | Type | Default Value/Options | Required |
   | ---- | ------------ | ---- | --------------------- | -------- | ----------- |
   | ServerUsername | Server Username | Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration). | Secret |  | 🔲 Unchecked |
   | ServerPassword | Server Password | Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration). | Secret |  | 🔲 Unchecked |
   | ServerUseSsl | Use SSL | Should be true, http is not supported. | Bool | true | ✅ Checked |
   | DeviceGroup | Device Group | A semicolon delimited list of Device Groups that Panorama will push changes to (i.e. 'Group 1', 'Group 1;Group 2', or 'Group 1; Group 2', etc.). | String |  | 🔲 Unchecked |
   | InventoryTrustedCerts | Inventory Trusted Certs | If false, will not inventory default trusted certs, saves time. | Bool | false | ✅ Checked |
   | TemplateStack | Template Stack | A semicolon delimited list of Template Stacks used for device push of certificates via Template (i.e. `Stack 1`, `Stack 1;Stack2`, or `Stack 1; Stack 2`, etc.). | String |  | 🔲 Unchecked |
   | PushFailureBehavior | Push Failure Behavior | Controls the job result when Panorama fails to commit to a device group, template, or template stack. 'Failure' will fail the management job and trigger a retry, while 'Warning' records the failure message but marks the job as completed. | MultipleChoice | Failure,Warning | 🔲 Unchecked |

   The Custom Fields tab should look like this:

   ![PaloAlto Custom Fields Tab](docsource/images/PaloAlto-custom-fields-store-type-dialog.svg)

   ###### Server Username
   Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration).


   > [!IMPORTANT]
   > This field is created by the `Needs Server` on the Basic tab, do not create this field manually.


   ###### Server Password
   Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration).


   > [!IMPORTANT]
   > This field is created by the `Needs Server` on the Basic tab, do not create this field manually.


   ###### Use SSL
   Should be true, http is not supported.

   ![PaloAlto Custom Field - ServerUseSsl](docsource/images/PaloAlto-custom-field-ServerUseSsl-dialog.svg)
   ![PaloAlto Custom Field - ServerUseSsl](docsource/images/PaloAlto-custom-field-ServerUseSsl-validation-options-dialog.svg)


   ###### Device Group
   A semicolon delimited list of Device Groups that Panorama will push changes to (i.e. 'Group 1', 'Group 1;Group 2', or 'Group 1; Group 2', etc.).

   ![PaloAlto Custom Field - DeviceGroup](docsource/images/PaloAlto-custom-field-DeviceGroup-dialog.svg)
   ![PaloAlto Custom Field - DeviceGroup](docsource/images/PaloAlto-custom-field-DeviceGroup-validation-options-dialog.svg)


   ###### Inventory Trusted Certs
   If false, will not inventory default trusted certs, saves time.

   ![PaloAlto Custom Field - InventoryTrustedCerts](docsource/images/PaloAlto-custom-field-InventoryTrustedCerts-dialog.svg)
   ![PaloAlto Custom Field - InventoryTrustedCerts](docsource/images/PaloAlto-custom-field-InventoryTrustedCerts-validation-options-dialog.svg)


   ###### Template Stack
   A semicolon delimited list of Template Stacks used for device push of certificates via Template (i.e. `Stack 1`, `Stack 1;Stack2`, or `Stack 1; Stack 2`, etc.).

   ![PaloAlto Custom Field - TemplateStack](docsource/images/PaloAlto-custom-field-TemplateStack-dialog.svg)
   ![PaloAlto Custom Field - TemplateStack](docsource/images/PaloAlto-custom-field-TemplateStack-validation-options-dialog.svg)


   ###### Push Failure Behavior
   Controls the job result when Panorama fails to commit to a device group, template, or template stack. 'Failure' will fail the management job and trigger a retry, while 'Warning' records the failure message but marks the job as completed.

   ![PaloAlto Custom Field - PushFailureBehavior](docsource/images/PaloAlto-custom-field-PushFailureBehavior-dialog.svg)
   ![PaloAlto Custom Field - PushFailureBehavior](docsource/images/PaloAlto-custom-field-PushFailureBehavior-validation-options-dialog.svg)


   </details>
</details>

### PASPBin

<details><summary>Click to expand details</summary>

The **PASPBin** (Palo Alto Service Profile Binding, `PaloAltoSPBinding`) store type manages **SSL/TLS Service Profiles** on a Palo Alto Firewall or on Panorama. A service profile is the PAN-OS object that tells a service which certificate to present and which TLS protocol settings to use. This store type lets Keyfactor Command do three things:

- **Create** a service profile that references a certificate, if the profile does not exist yet.
- **Bind** a certificate to an existing service profile, replacing the certificate it references.
- Optionally **bind the service profile to the management interface** (Device > Setup > Management > General Settings > SSL/TLS Service Profile), so the device's HTTPS management connections present that certificate.

**Use this store type when** you want the whole lifecycle of a certificate to be automated, including the service profile and the management interface assignment. These steps otherwise require a one-time manual configuration by a PAN-OS administrator.

**Use the PaloAlto store type for the certificate itself.** PASPBin does not import, generate, or delete certificates. It binds a certificate that is **already on the device**. A complete workflow uses both store types, in this order:

1. A **PaloAlto** store deploys (or renews) the certificate object, including its private key, on the device.
2. A **PASPBin** store binds that certificate to a service profile, and optionally to the management interface.

Command does not sequence the two jobs for you. The PASPBin Management Add job must run after the PaloAlto job has deployed the certificate; if the certificate cannot be found on the device, the PASPBin job fails with a message saying so.

#### How it works

| Operation | Supported | Behavior |
|---|---|---|
| Inventory | Yes | Reports one inventory item per service profile in the store. See [Inventory](#inventory). |
| Management Add | Yes | Binds the certificate on the job to the service profile named by the job's alias, creating the profile if necessary. See [Management Add](#management-add). |
| Management Remove | **No** | PAN-OS does not allow a service profile to have no certificate, so a certificate cannot be removed from a profile. To retire a profile, delete it in PAN-OS. |
| Create, Discovery, Reenrollment | No | |

#### PaloAltoSPBinding Requirements

- **The certificate must already be on the device, with its private key.** Deploy it with a PaloAlto store first.
- **The job must supply the certificate in PEM format, without a private key.** The integration does not accept a PFX. This store type is configured with `Private Key Handling` set to `Forbidden`.
- **The API user** needs the same permissions as the PaloAlto store type. See _API User Setup Permissions in Panorama or Firewall Required_ in the [Store Path Details](#store-path-details-and-api-security-considerations) section.
- **Panorama template stores** use the `Template Stack` and `Push Failure Behavior` store properties to push to firewalls. See [Pushing to firewalls](#pushing-to-firewalls). Device groups are not used by this store type.
- **Template-controlled service profiles cannot be overwritten through the API.** See [Troubleshooting](#troubleshooting).

#### Supported Operations

| Operation    | Is Supported |
|--------------|--------------|
| Add          | ✅ Checked |
| Remove       | 🔲 Unchecked |
| Discovery    | 🔲 Unchecked |
| Reenrollment | 🔲 Unchecked |
| Create       | 🔲 Unchecked |

#### Store Type Creation

##### Using kfutil:
`kfutil` is a custom CLI for the Keyfactor Command API and can be used to create certificate store types.
For more information on [kfutil](https://github.com/Keyfactor/kfutil) check out the [docs](https://github.com/Keyfactor/kfutil?tab=readme-ov-file#quickstart)

   <details><summary>Click to expand PASPBin kfutil details</summary>

   ##### Using online definition from GitHub:
   This will reach out to GitHub and pull the latest store-type definition
   ```shell
   # PaloAltoSPBinding
   kfutil store-types create PASPBin
   ```

   ##### Offline creation using integration-manifest file:
   If required, it is possible to create store types from the [integration-manifest.json](./integration-manifest.json) included in this repo.
   You would first download the [integration-manifest.json](./integration-manifest.json) and then run the following command
   in your offline environment.
   ```shell
   kfutil store-types create --from-file integration-manifest.json
   ```
   </details>

#### Manual Creation
Below are instructions on how to create the PASPBin store type manually in
the Keyfactor Command Portal

   <details><summary>Click to expand manual PASPBin details</summary>

   Create a store type called `PASPBin` with the attributes in the tables below:

   ##### Basic Tab
   | Attribute | Value | Description |
   | --------- | ----- | ----- |
   | Name | PaloAltoSPBinding | Display name for the store type (may be customized) |
   | Short Name | PASPBin | Short display name for the store type |
   | Capability | PaloAltoSPBinding | Store type name orchestrator will register with. Check the box to allow entry of value |
   | Supports Add | ✅ Checked | Indicates that the Store Type supports Management Add |
   | Supports Remove | 🔲 Unchecked | Indicates that the Store Type supports Management Remove |
   | Supports Discovery | 🔲 Unchecked | Indicates that the Store Type supports Discovery |
   | Supports Reenrollment | 🔲 Unchecked | Indicates that the Store Type supports Reenrollment |
   | Supports Create | 🔲 Unchecked | Indicates that the Store Type supports store creation |
   | Needs Server | ✅ Checked | Determines if a target server name is required when creating store |
   | Blueprint Allowed | 🔲 Unchecked | Determines if store type may be included in an Orchestrator blueprint |
   | Uses PowerShell | 🔲 Unchecked | Determines if underlying implementation is PowerShell |
   | Requires Store Password | 🔲 Unchecked | Enables users to optionally specify a store password when defining a Certificate Store. |
   | Supports Entry Password | 🔲 Unchecked | Determines if an individual entry within a store can have a password. |

   The Basic tab should look like this:

   ![PASPBin Basic Tab](docsource/images/PASPBin-basic-store-type-dialog.svg)

   ##### Advanced Tab
   | Attribute | Value | Description |
   | --------- | ----- | ----- |
   | Supports Custom Alias | Required | Determines if an individual entry within a store can have a custom Alias. |
   | Private Key Handling | Forbidden | This determines if Keyfactor can send the private key associated with a certificate to the store. |
   | PFX Password Style | Default | 'Default' - PFX password is randomly generated, 'Custom' - PFX password may be specified when the enrollment job is created (Requires the Allow Custom Password application setting to be enabled.) |

   The Advanced tab should look like this:

   ![PASPBin Advanced Tab](docsource/images/PASPBin-advanced-store-type-dialog.svg)

   > For Keyfactor **Command versions 24.4 and later**, a Certificate Format dropdown is available with PFX and PEM options. Ensure that **PFX** is selected, as this determines the format of new and renewed certificates sent to the Orchestrator during a Management job. Currently, all Keyfactor-supported Orchestrator extensions support only PFX.

   ##### Custom Fields Tab
   Custom fields operate at the certificate store level and are used to control how the orchestrator connects to the remote target server containing the certificate store to be managed. The following custom fields should be added to the store type:

   | Name | Display Name | Description | Type | Default Value/Options | Required |
   | ---- | ------------ | ---- | --------------------- | -------- | ----------- |
   | ServerUsername | Server Username | Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration). | Secret |  | 🔲 Unchecked |
   | ServerPassword | Server Password | Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration). | Secret |  | 🔲 Unchecked |
   | ServerUseSsl | Use SSL | Should be true, http is not supported. | Bool | true | ✅ Checked |
   | TemplateStack | Template Stack | A semicolon delimited list of Template Stacks used for device push of certificates via Template (i.e. `Stack 1`, `Stack 1;Stack2`, or `Stack 1; Stack 2`, etc.). | String |  | 🔲 Unchecked |
   | PushFailureBehavior | Push Failure Behavior | Controls the job result when Panorama fails to commit to a device group, template, or template stack. 'Failure' will fail the management job and trigger a retry, while 'Warning' records the failure message but marks the job as completed. | MultipleChoice | Failure,Warning | 🔲 Unchecked |

   The Custom Fields tab should look like this:

   ![PASPBin Custom Fields Tab](docsource/images/PASPBin-custom-fields-store-type-dialog.svg)

   ###### Server Username
   Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration).


   > [!IMPORTANT]
   > This field is created by the `Needs Server` on the Basic tab, do not create this field manually.


   ###### Server Password
   Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration).


   > [!IMPORTANT]
   > This field is created by the `Needs Server` on the Basic tab, do not create this field manually.


   ###### Use SSL
   Should be true, http is not supported.

   ![PASPBin Custom Field - ServerUseSsl](docsource/images/PASPBin-custom-field-ServerUseSsl-dialog.svg)
   ![PASPBin Custom Field - ServerUseSsl](docsource/images/PASPBin-custom-field-ServerUseSsl-validation-options-dialog.svg)


   ###### Template Stack
   A semicolon delimited list of Template Stacks used for device push of certificates via Template (i.e. `Stack 1`, `Stack 1;Stack2`, or `Stack 1; Stack 2`, etc.).

   ![PASPBin Custom Field - TemplateStack](docsource/images/PASPBin-custom-field-TemplateStack-dialog.svg)
   ![PASPBin Custom Field - TemplateStack](docsource/images/PASPBin-custom-field-TemplateStack-validation-options-dialog.svg)


   ###### Push Failure Behavior
   Controls the job result when Panorama fails to commit to a device group, template, or template stack. 'Failure' will fail the management job and trigger a retry, while 'Warning' records the failure message but marks the job as completed.

   ![PASPBin Custom Field - PushFailureBehavior](docsource/images/PASPBin-custom-field-PushFailureBehavior-dialog.svg)
   ![PASPBin Custom Field - PushFailureBehavior](docsource/images/PASPBin-custom-field-PushFailureBehavior-validation-options-dialog.svg)


   ##### Entry Parameters Tab

   | Name | Display Name | Description | Type | Default Value | Entry has a private key | Adding an entry | Removing an entry | Reenrolling an entry |
   | ---- | ------------ | ---- | ------------- | ----------------------- | ---------------- | ----------------- | ------------------- | ----------- |
   | CertificateAlias | Certificate Alias |  | String |  | 🔲 Unchecked | 🔲 Unchecked | 🔲 Unchecked | 🔲 Unchecked |
   | BindToManagementInterface | Bind to Management Interface |  | Bool | false | 🔲 Unchecked | 🔲 Unchecked | 🔲 Unchecked | 🔲 Unchecked |

   The Entry Parameters tab should look like this:

   ![PASPBin Entry Parameters Tab](docsource/images/PASPBin-entry-parameters-store-type-dialog.svg)
   ##### Certificate Alias
   

   ![PASPBin Entry Parameter - CertificateAlias](docsource/images/PASPBin-entry-parameters-store-type-dialog-CertificateAlias.svg)
   ![PASPBin Entry Parameter - CertificateAlias](docsource/images/PASPBin-entry-parameters-store-type-dialog-CertificateAlias-validation-options.svg)


   ##### Bind to Management Interface
   

   ![PASPBin Entry Parameter - BindToManagementInterface](docsource/images/PASPBin-entry-parameters-store-type-dialog-BindToManagementInterface.svg)
   ![PASPBin Entry Parameter - BindToManagementInterface](docsource/images/PASPBin-entry-parameters-store-type-dialog-BindToManagementInterface-validation-options.svg)


   </details>
</details>


## Installation

1. **Download the latest Palo Alto Universal Orchestrator extension from GitHub.**

    Navigate to the [Palo Alto Universal Orchestrator extension GitHub version page](https://github.com/Keyfactor/paloalto-firewall-orchestrator/releases/latest). Refer to the compatibility matrix below to determine which asset should be downloaded. Then, click the corresponding asset to download the zip archive.

   | Universal Orchestrator Version | Latest .NET version installed on the Universal Orchestrator server | `rollForward` condition in `Orchestrator.runtimeconfig.json` | `paloalto-firewall-orchestrator` .NET version to download |
   | --------- | ----------- | ----------- | ----------- |
   | Between `11.0.0` and `11.5.1` (inclusive) | `net8.0` | `LatestMajor` | `net8.0` |
   | `11.6` _and_ newer | `net8.0` | | `net8.0` |
   | `25.5` _and_ newer | `net10.0` | | `net10.0` |

    Unzip the archive containing extension assemblies to a known location.

    > **Note** If you don't see an asset with a corresponding .NET version, you should always assume that it was compiled for `net10.0`.

2. **Locate the Universal Orchestrator extensions directory.**

    * **Default on Windows** - `C:\Program Files\Keyfactor\Keyfactor Orchestrator\extensions`
    * **Default on Linux** - `/opt/keyfactor/orchestrator/extensions`

3. **Create a new directory for the Palo Alto Universal Orchestrator extension inside the extensions directory.**

    Create a new directory called `paloalto-firewall-orchestrator`.
    > The directory name does not need to match any names used elsewhere; it just has to be unique within the extensions directory.

4. **Copy the contents of the downloaded and unzipped assemblies from __step 2__ to the `paloalto-firewall-orchestrator` directory.**

5. **Restart the Universal Orchestrator service.**

    Refer to [Starting/Restarting the Universal Orchestrator service](https://software.keyfactor.com/Core-OnPrem/Current/Content/InstallingAgents/NetCoreOrchestrator/StarttheService.htm).

6. **(optional) PAM Integration**

    The Palo Alto Universal Orchestrator extension is compatible with all supported Keyfactor PAM extensions to resolve PAM-eligible secrets. PAM extensions running on Universal Orchestrators enable secure retrieval of secrets from a connected PAM provider.

    To configure a PAM provider, [reference the Keyfactor Integration Catalog](https://keyfactor.github.io/integrations-catalog/content/pam) to select an extension and follow the associated instructions to install it on the Universal Orchestrator (remote).

> The above installation steps can be supplemented by the [official Command documentation](https://software.keyfactor.com/Core-OnPrem/Current/Content/InstallingAgents/NetCoreOrchestrator/CustomExtensions.htm?Highlight=extensions).

## Defining Certificate Stores

The Palo Alto Universal Orchestrator extension implements 2 Certificate Store Types, each of which implements different functionality. Refer to the individual instructions below for each Certificate Store Type that you deemed necessary for your use case from the installation section.

<details><summary>PaloAlto (PaloAlto)</summary>

### Store Creation

#### Manually with the Command UI

<details><summary>Click to expand details</summary>

1. **Navigate to the _Certificate Stores_ page in Keyfactor Command.**

    Log into Keyfactor Command, toggle the _Locations_ dropdown, and click _Certificate Stores_.

2. **Add a Certificate Store.**

    Click the Add button to add a new Certificate Store. Use the table below to populate the **Attributes** in the **Add** form.

   | Attribute | Description |
   | --------- | ----------- |
   | Category | Select "PaloAlto" or the customized certificate store name from the previous step. |
   | Container | Optional container to associate certificate store with. |
   | Client Machine | Either the Panorama or Palo Alto Firewall URI or IP address. |
   | Store Path | The Store Path field should be reviewed in the store path explanation section.  It varies depending on configuration. |
   | Orchestrator | Select an approved orchestrator capable of managing `PaloAlto` certificates. Specifically, one with the `PaloAlto` capability. |
   | ServerUsername | Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | ServerPassword | Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | ServerUseSsl | Should be true, http is not supported. |
   | DeviceGroup | A semicolon delimited list of Device Groups that Panorama will push changes to (i.e. 'Group 1', 'Group 1;Group 2', or 'Group 1; Group 2', etc.). |
   | InventoryTrustedCerts | If false, will not inventory default trusted certs, saves time. |
   | TemplateStack | A semicolon delimited list of Template Stacks used for device push of certificates via Template (i.e. `Stack 1`, `Stack 1;Stack2`, or `Stack 1; Stack 2`, etc.). |
   | PushFailureBehavior | Controls the job result when Panorama fails to commit to a device group, template, or template stack. 'Failure' will fail the management job and trigger a retry, while 'Warning' records the failure message but marks the job as completed. |

</details>

#### Using kfutil CLI

<details><summary>Click to expand details</summary>

1. **Generate a CSV template for the PaloAlto certificate store**

    ```shell
    kfutil stores import generate-template --store-type-name PaloAlto --outpath PaloAlto.csv
    ```
2. **Populate the generated CSV file**

    Open the CSV file, and reference the table below to populate parameters for each **Attribute**.

   | Attribute | Description |
   | --------- | ----------- |
   | Category | Select "PaloAlto" or the customized certificate store name from the previous step. |
   | Container | Optional container to associate certificate store with. |
   | Client Machine | Either the Panorama or Palo Alto Firewall URI or IP address. |
   | Store Path | The Store Path field should be reviewed in the store path explanation section.  It varies depending on configuration. |
   | Orchestrator | Select an approved orchestrator capable of managing `PaloAlto` certificates. Specifically, one with the `PaloAlto` capability. |
   | Properties.ServerUsername | Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | Properties.ServerPassword | Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | Properties.ServerUseSsl | Should be true, http is not supported. |
   | Properties.DeviceGroup | A semicolon delimited list of Device Groups that Panorama will push changes to (i.e. 'Group 1', 'Group 1;Group 2', or 'Group 1; Group 2', etc.). |
   | Properties.InventoryTrustedCerts | If false, will not inventory default trusted certs, saves time. |
   | Properties.TemplateStack | A semicolon delimited list of Template Stacks used for device push of certificates via Template (i.e. `Stack 1`, `Stack 1;Stack2`, or `Stack 1; Stack 2`, etc.). |
   | Properties.PushFailureBehavior | Controls the job result when Panorama fails to commit to a device group, template, or template stack. 'Failure' will fail the management job and trigger a retry, while 'Warning' records the failure message but marks the job as completed. |

3. **Import the CSV file to create the certificate stores**

    ```shell
    kfutil stores import csv --store-type-name PaloAlto --file PaloAlto.csv
    ```

</details>

#### PAM Provider Eligible Fields
<details><summary>Attributes eligible for retrieval by a PAM Provider on the Universal Orchestrator</summary>

If a PAM provider was installed _on the Universal Orchestrator_ in the [Installation](#Installation) section, the following parameters can be configured for retrieval _on the Universal Orchestrator_.

   | Attribute | Description |
   | --------- | ----------- |
   | ServerUsername | Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | ServerPassword | Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |

Please refer to the **Universal Orchestrator (remote)** usage section ([PAM providers on the Keyfactor Integration Catalog](https://keyfactor.github.io/integrations-catalog/content/pam)) for your selected PAM provider for instructions on how to load attributes orchestrator-side.
> Any secret can be rendered by a PAM provider _installed on the Keyfactor Command server_. The above parameters are specific to attributes that can be fetched by an installed PAM provider running on the Universal Orchestrator server itself.

</details>

> The content in this section can be supplemented by the [official Command documentation](https://software.keyfactor.com/Core-OnPrem/Current/Content/ReferenceGuide/Certificate%20Stores.htm?Highlight=certificate%20store).

</details>

<details><summary>PaloAltoSPBinding (PASPBin)</summary>

### Store Path

The store path points at the place in the PAN-OS configuration where the service profiles live. **The client machine is the Firewall or Panorama address, so the store path is what makes each store unique in Command.** The following five formats are supported. `localhost.localdomain` is a constant; do not substitute another value.

| # | Platform | Scope | Store path | Management interface binding |
|---|---|---|---|---|
| 1 | Firewall | Shared | `/config/shared` | **Yes**: binds the firewall's own management interface |
| 2 | Firewall | vsys | `/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']` | No |
| 3 | Panorama | Panorama | `/config/panorama` | **Yes**: binds Panorama's own management interface |
| 4 | Panorama | Template, shared | `/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='MyTemplate']/config/shared` | No |
| 5 | Panorama | Template, vsys | `/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='MyTemplate']/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']` | No |

Every `entry` after `/devices` includes the device name (`entry[@name='localhost.localdomain']`), the same form shown by the Panorama XML API. The PaloAlto store type accepts this form for its Panorama vsys path too.

#### When to use each path

| # | Use it when |
|---|---|
| 1 | You manage a standalone firewall and want a device-wide service profile. **This is the path to use to automate the firewall's management interface certificate.** |
| 2 | You manage a firewall with multiple virtual systems and the profile serves a single vsys (for example a GlobalProtect portal or gateway, or Authentication Portal, in that vsys). The management interface is device-level, so it cannot be bound from this path. |
| 3 | You want a profile used by Panorama itself. **This is the path to use to automate Panorama's own management interface certificate.** It is not pushed to the firewalls Panorama manages. |
| 4 | You want a profile defined in a Panorama template at shared scope and pushed to the firewalls that use the template. |
| 5 | Same as 4, but for a single vsys in the template. |

#### Which certificates can be bound

A service profile can reference only certificates visible from its own scope. The integration finds the certificate on the device by comparing the certificate content on the job to the certificates at these locations (in the order shown) and binds the matching certificate's name.

| Store path | Certificates searched |
|---|---|
| 1. Firewall shared | `/config/shared` |
| 2. Firewall vsys | The vsys, then `/config/shared` |
| 3. Panorama | `/config/panorama` |
| 4. Template shared | The template's shared scope |
| 5. Template vsys | The template's vsys, then the template's shared scope |

The searched locations are the same ones a PaloAlto store type reaches for the equivalent firewall, template, and Panorama paths.

> [!NOTE]
> **Precedence between scopes is assumed, not verified.** When a certificate name exists in both a vsys (or template vsys) and its shared scope, the integration assumes the vsys certificate takes precedence, as the order above shows. This could not be confirmed on the platform, because it requires a firewall with a data interface. To avoid depending on the assumption, give certificates unique names across the vsys and shared scopes. If the certificate being bound shares its name with a *different* certificate in another searched scope, the job still binds the name but returns a **Warning**, and the details are logged. Check in PAN-OS which certificate the service profile actually uses.

### Entry Parameters

| Name | Type | Default | Used by | Description |
|---|---|---|---|---|
| `BindToManagementInterface` | Bool | `false` | Management Add and Inventory | Bind-only flag. When `true` on a Management Add job, the service profile is also bound to the management interface (see [Binding the management interface](#binding-the-management-interface)). On Inventory it is reported as `true` for the profile currently bound to the management interface. |
| `CertificateAlias` | String | | Inventory only | The name of the certificate object on the device that the profile references. It is informational: it shows which certificate each service profile points to. **The Management Add job never reads it.** |

### The alias is the service profile name

On a Management Add job, **the alias identifies the service profile**, not the certificate. The alias is the name of the service profile the certificate is bound to.

- The alias is required. It may contain letters, numbers, spaces, hyphens, underscores, and periods. Leading and trailing whitespace is removed.
- You do not supply the certificate's name on the device. The integration identifies the certificate automatically by matching the certificate content on the job to the certificates on the device, and binds the name it finds. If the thumbprint on the job does not match the content, the job fails.
- If the same certificate is stored under more than one name, the first match in the search order above is used and a warning is logged.
- If a *different* certificate has the same name in another searched scope, the job binds the name but returns a **Warning** (see the note under [Which certificates can be bound](#which-certificates-can-be-bound)). The Warning is returned on every run while the ambiguity exists, even when the profile is already bound.

### Management Add

The job proceeds as follows:

1. The store path is validated. On Panorama, the template named in the path must exist.
2. The certificate on the job is matched to a certificate on the device. If it is not found, the job fails and names the locations searched.
3. The service profile named by the alias is looked up:
   - **It does not exist:** it is **created**, referencing the certificate, with all protocol settings enabled.
   - **It exists without a certificate:** the certificate is bound to it.
   - **It exists and already references this certificate:** no change is needed to the profile.
   - **It exists and references a different certificate:** the job fails unless the job's **Overwrite** flag is set, in which case the certificate is replaced. The profile's protocol settings are not changed.
4. If `BindToManagementInterface` is `true`, the management interface is bound (see below).
5. The changes are committed. For template store paths, the change is also committed to the template and pushed to the template stacks listed in the store's `Template Stack` property. See [Pushing to firewalls](#pushing-to-firewalls). If nothing changed, nothing is committed.

If any step fails, the job fails and is retried by Command, unless noted below.

### Pushing to firewalls

For the template store paths (4 and 5), a service profile saved in a Panorama template reaches the managed firewalls **only through the Template Stacks that contain that template**. **To push the service profile to the associated firewalls, list those stacks in the `Template Stack` store property** (semicolon delimited). After each Management Add that changes the profile, the integration commits to the template and then pushes to every stack listed there.

- A stack that is not listed is not pushed, so firewalls that use the template only through that stack do not receive the change until it is pushed another way.
- Panorama must have the template in each listed stack, and the stack must exist, or the push fails.
- `Push Failure Behavior` decides whether a failed push returns a Failure (retried, the default) or a Warning (not retried). See [Push Failure Behavior](#push-failure-behavior).
- Device groups are not used by this store type, and the `Template Stack` property is ignored for firewall paths (1, 2) and the Panorama path (3), which are committed on the device itself and not pushed.

### Binding the management interface

`BindToManagementInterface` is a **bind-only** flag:

- `true` binds the service profile to the management interface.
- `false`, or not supplied, **never changes the management interface**. In particular, `false` does not unbind it, even when the profile named by the alias is the one currently bound. This is intentional, to avoid unintentionally unbinding the management interface. **Unbinding must be done manually** in PAN-OS.

Binding replaces whichever profile is currently bound. If the profile is already bound, the API call is skipped.

| Store path | `BindToManagementInterface` = `true` |
|---|---|
| `/config/shared`, `/config/panorama` | The profile is bound to the device's management interface. If the bind is rejected by PAN-OS, the job **fails** (and is retried) without committing. |
| Any other store path | **No effect.** The service profile is still created or updated and committed, but it is not bound, and the job returns a **Warning**. The store path cannot be changed by a retry, so a Warning is returned instead of a failure. |

> **Warning: binding an invalid or weak certificate to the management interface can make the instance inaccessible.** Recovery is manual and requires access to the device's CLI (console or SSH). Use **extreme caution**, and test on a non-production device first. Committing a management interface change can also briefly interrupt connections to the device; the device may refuse connections for a short time while the change is applied.
>
> To recover, log in to the PAN-OS CLI and run:
>
> ```bash
> # enter PAN-OS configuration mode
> configure
>
> # view current system configuration
> show deviceconfig system
>
> # set management interface TLS Service Profile to alternate profile
> set deviceconfig system ssl-tls-service-profile <profile-name>
>
> # or, remove a TLS Service Profile binding
> delete deviceconfig system ssl-tls-service-profile
>
> # save changes to device
> commit
>
> # exit configuration mode
> exit
> ```
>
> Run `commit` before `exit` if you want the change kept; `exit` on its own abandons uncommitted changes.

### Inventory

Inventory reports **one item per service profile** at the store path:

- The item's **alias is the service profile name**.
- The item's certificate is the certificate the profile references, found by searching the locations in [Which certificates can be bound](#which-certificates-can-be-bound). Because a service profile references a certificate rather than holding one, the item never has a private key.
- The `CertificateAlias` entry parameter is the certificate's name on the device.
- The `BindToManagementInterface` entry parameter is `true` for the profile currently bound to the management interface, and `false` for all others. This is checked only on `/config/shared` and `/config/panorama`; on every other store path it is always `false`.

A service profile whose certificate cannot be found (or that references no certificate) is skipped and reported in a warning. The remaining profiles are still inventoried.

If a profile's certificate name is also used by a *different* certificate in another searched scope (for example in both a vsys and the shared scope), the profile is still inventoried using the certificate found first in the [search order](#which-certificates-can-be-bound), but the job returns a **Warning** naming the profile, the certificate, and the scope of the conflict. Which scope PAN-OS resolves first is not verified, so the reported certificate may not be the one the profile uses.

### Troubleshooting

| Symptom | Cause and resolution |
|---|---|
| `set failed, may need to override template object <name> first` | A Panorama **template controls** the service profile, and PAN-OS will not let the integration overwrite it. This cannot be done through the API. In the Panorama UI, open the service profile and click the **Override** button, then re-run the job. |
| The job returns a Warning that a different certificate is also named `<name>` in another scope | On a Management Add or an Inventory job: the service profile references a certificate by name, and which scope PAN-OS resolves first is not verified. Check which certificate the profile uses in PAN-OS, and rename one of the certificates so names are unique across the scopes. |
| The job returns a Warning that the service profile was not bound to the management interface | `BindToManagementInterface` was enabled on a store path that does not support it. Use `/config/shared` (firewall) or `/config/panorama` (Panorama), or bind the profile manually. |
| The job fails saying it could not find a certificate with the job's thumbprint | The certificate is not on the device, or is in a scope this store cannot see. Deploy it with a PaloAlto store first, and check the [searched locations](#which-certificates-can-be-bound) for the store path. |
| The job fails saying the profile is already bound to a different certificate | Re-run the job with **Overwrite** to replace the certificate. |

### Store Creation

#### Manually with the Command UI

<details><summary>Click to expand details</summary>

1. **Navigate to the _Certificate Stores_ page in Keyfactor Command.**

    Log into Keyfactor Command, toggle the _Locations_ dropdown, and click _Certificate Stores_.

2. **Add a Certificate Store.**

    Click the Add button to add a new Certificate Store. Use the table below to populate the **Attributes** in the **Add** form.

   | Attribute | Description |
   | --------- | ----------- |
   | Category | Select "PaloAltoSPBinding" or the customized certificate store name from the previous step. |
   | Container | Optional container to associate certificate store with. |
   | Client Machine | Either the Panorama or Palo Alto Firewall URI or IP address. |
   | Store Path | The Store Path field should be reviewed in the store path explanation section.  It varies depending on configuration. |
   | Orchestrator | Select an approved orchestrator capable of managing `PASPBin` certificates. Specifically, one with the `PaloAltoSPBinding` capability. |
   | ServerUsername | Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | ServerPassword | Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | ServerUseSsl | Should be true, http is not supported. |
   | TemplateStack | A semicolon delimited list of Template Stacks used for device push of certificates via Template (i.e. `Stack 1`, `Stack 1;Stack2`, or `Stack 1; Stack 2`, etc.). |
   | PushFailureBehavior | Controls the job result when Panorama fails to commit to a device group, template, or template stack. 'Failure' will fail the management job and trigger a retry, while 'Warning' records the failure message but marks the job as completed. |

</details>

#### Using kfutil CLI

<details><summary>Click to expand details</summary>

1. **Generate a CSV template for the PASPBin certificate store**

    ```shell
    kfutil stores import generate-template --store-type-name PASPBin --outpath PASPBin.csv
    ```
2. **Populate the generated CSV file**

    Open the CSV file, and reference the table below to populate parameters for each **Attribute**.

   | Attribute | Description |
   | --------- | ----------- |
   | Category | Select "PaloAltoSPBinding" or the customized certificate store name from the previous step. |
   | Container | Optional container to associate certificate store with. |
   | Client Machine | Either the Panorama or Palo Alto Firewall URI or IP address. |
   | Store Path | The Store Path field should be reviewed in the store path explanation section.  It varies depending on configuration. |
   | Orchestrator | Select an approved orchestrator capable of managing `PASPBin` certificates. Specifically, one with the `PaloAltoSPBinding` capability. |
   | Properties.ServerUsername | Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | Properties.ServerPassword | Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | Properties.ServerUseSsl | Should be true, http is not supported. |
   | Properties.TemplateStack | A semicolon delimited list of Template Stacks used for device push of certificates via Template (i.e. `Stack 1`, `Stack 1;Stack2`, or `Stack 1; Stack 2`, etc.). |
   | Properties.PushFailureBehavior | Controls the job result when Panorama fails to commit to a device group, template, or template stack. 'Failure' will fail the management job and trigger a retry, while 'Warning' records the failure message but marks the job as completed. |

3. **Import the CSV file to create the certificate stores**

    ```shell
    kfutil stores import csv --store-type-name PASPBin --file PASPBin.csv
    ```

</details>

#### PAM Provider Eligible Fields
<details><summary>Attributes eligible for retrieval by a PAM Provider on the Universal Orchestrator</summary>

If a PAM provider was installed _on the Universal Orchestrator_ in the [Installation](#Installation) section, the following parameters can be configured for retrieval _on the Universal Orchestrator_.

   | Attribute | Description |
   | --------- | ----------- |
   | ServerUsername | Palo Alto or Panorama Api User. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |
   | ServerPassword | Palo Alto or Panorama Api Password. (or valid PAM key if the username is stored in a KF Command configured PAM integration). |

Please refer to the **Universal Orchestrator (remote)** usage section ([PAM providers on the Keyfactor Integration Catalog](https://keyfactor.github.io/integrations-catalog/content/pam)) for your selected PAM provider for instructions on how to load attributes orchestrator-side.
> Any secret can be rendered by a PAM provider _installed on the Keyfactor Command server_. The above parameters are specific to attributes that can be fetched by an installed PAM provider running on the Universal Orchestrator server itself.

</details>

> The content in this section can be supplemented by the [official Command documentation](https://software.keyfactor.com/Core-OnPrem/Current/Content/ReferenceGuide/Certificate%20Stores.htm?Highlight=certificate%20store).

</details>


## Release 2.5.1 Update on Alias Constraints
**Important Note** For management jobs, the alias provided for the job is validated to ensure the length of the alias is not longer than Panorama / Firewall allows. For Panorama, alias length **must not** be more than 31 characters. For Firewall, alias length **must not** be more than 63 characters. If your store path points to Panorama, even if you are pushing the certificate to Firewall, you must keep alias length to at most 31 characters. Please see the [Panorama documentation](https://docs.paloaltonetworks.com/ngfw/administration/certificate-management/obtain-certificates/generate-certificate#generate-certificate-pan-os) for more information on certificate name length.

If the alias length exceeds the maximum length, you will receive a job failure with the following error message:
```
Certificate alias 'alias' is too long, it must not be more than 31 characters. Current length: 32.
```

## Release 2.2 Update on Entry Params
**Important Note** Entry params are no longer used.  This version of the extension will only update certs on existing bindings and not add a cert to a new binding location.  This was done to simplify the process since there are so many binding locations and reference issues.

**Important Note** Please review the new path considerations in the section below.  It explains how the paths work for Panorama and the Firewalls.  `'locahost.localdomain'` will always be that `constant value` do not make that **anything else!**.

## Release 2.5.2 Update on Panorama Commits
> [!IMPORTANT]
>
> The 2.5.2 release updates commit behavior to update commits (device group / template / template stack) to return a Warning instead of an Error. Commits that were unsuccessful will be logged and noted in the job status message. Please ensure any failed commits are manually handled to prevent an unintended outage.

## Commit Behavior

### Push Failure Behavior

When a Panorama management / re-enrollment job completes, the integration performs a two-phase commit:

1. **Phase 1 — Commit to Panorama**: Saves the candidate configuration changes to Panorama's running config. This phase always returns a **Failure** result if unsuccessful, regardless of any store configuration, and the job will be retried by Keyfactor.

2. **Phase 2 — Push to devices**: Pushes the committed configuration from Panorama out to managed firewalls via the configured device groups, templates, and/or template stacks. The behavior when this phase fails is controlled by the **Push Failure Behavior** store property.

The **Push Failure Behavior** store property accepts two values:

| Value | Job Result | Retry Triggered? | When to Use |
|---|---|---|---|
| `Failure` *(default)* | Failure | Yes | Use in most environments. Ensures the push to managed firewalls is confirmed before the job is marked complete. If the push fails, Keyfactor will automatically retry the job. |
| `Warning` | Warning | No | Use when push failures are expected or tolerable — for example, in environments where Panorama commits are slow, device groups are intermittently unreachable, or where retrying the management / re-enrollment job would cause unintended side effects. The failure message is still recorded in the job history. |

> [!IMPORTANT]
> Setting Push Failure Behavior to `Warning` means a failed push to a device group, template, or template stack **will not trigger a retry**. The certificate will be saved in Panorama's configuration, but managed firewalls may not receive the updated certificate until the next successful push. Ensure you have a plan to verify or manually trigger delivery in these cases.

If the Push Failure Behavior property is absent or blank, the integration defaults to `Failure`.

### Commit Timeout

When Panorama processes a commit asynchronously, it returns a job ID. The integration polls that job until it reaches a terminal state (success or failure). Polling uses exponential backoff, starting at 10 seconds and capping at 90 seconds between polls.

If a commit job does not complete within **60 minutes**, the integration stops polling and the management / re-enrollment job returns a **Failure**. This timeout exists to prevent jobs from hanging indefinitely due to a stuck or queued Panorama job. If you observe frequent timeouts, check Panorama's job queue for backlogs or increase commit concurrency limits in your Panorama configuration.

## STORE PATH DETAILS AND API SECURITY CONSIDERATIONS
<details>
<summary>Store Path Permutations</summary>

### Store Path Quick Reference

The store path tells the integration where certificates live in the PAN-OS configuration tree and which device (Firewall or Panorama) is being managed. Choose the path format that matches your topology.

| Format | Example | Endpoint | Scope | Phase 2 Push? |
|---|---|---|---|---|
| `/config/shared` | `/config/shared` | Firewall | Shared across all vsys on the device | No |
| Firewall vsys | `/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']` | Firewall | Single virtual system | No |
| Panorama template (shared) | `/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='MyTemplate']/config/shared` | Panorama | Template shared scope | Yes — template, and device group / template stack if configured |
| Panorama template (vsys) | `/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='MyTemplate']/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']` | Panorama | Template + specific vsys | Yes — template, and device group / template stack if configured |
| `/config/panorama` | `/config/panorama` | Panorama | Panorama administrative certificates | No |

**Key points:**
- `/config/shared` targets the local Firewall only. Querying this path against a Panorama instance will return no certificates.
- Panorama paths trigger a two-phase commit: the certificate is first saved to Panorama, then pushed to managed firewalls. Firewall paths only commit locally.
- The `localhost.localdomain` device name is a constant — do not substitute another value.
- Panorama alias length is limited to 31 characters; Firewall allows up to 63.

### Store Path Explanation
**Important Note** The store path permutations are show below

#### FIREWALL SHARED SYSTEM PATH
_________________________________
**Path Example** /config/shared

**/config**:
This indicates that the path is within the configuration section of the firewall device. It contains all the configuration settings and parameters for the device.

**/shared**:
This section specifies that the path is within the shared settings. Shared settings are common configurations that can be used across multiple virtual systems (vsys) or contexts within the firewall.
_________________________________

#### FIREWALL VIRTUAL SYSTEM PATH
_________________________________
**Path Example**: /config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']

**Note** `'locahost.localdomain'` will always be that `constant value` do not make that **anything else!**.

**/config**:
This indicates that the path is within the configuration section of the firewall device. It contains all the configuration settings and parameters for the device.

**/devices**:
This part specifies that the configuration relates to devices. In the context of a single firewall, this generally refers to the firewall itself.

**/entry[@name='localhost.localdomain']**:
Note `'locahost.localdomain'` will always be that `constant value` do not make that **anything else!**.  The entry tag with the attribute @name='localhost.localdomain' identifies a specific device by its name. In this case, it refers to the device named "localhost.localdomain," which is a default or placeholder name for the firewall device.

**/vsys**:
This section specifies that the path is within the virtual systems (vsys) section. Virtual systems allow multiple virtualized instances of firewall configurations within a single physical firewall.

**/entry[@name='vsys1']**:
The entry tag with the attribute @name='vsys1' identifies a specific virtual system by its name. In this case, it refers to a virtual system named "vsys1."
_________________________________

#### PANORAMA SHARED TEMPLATE PATH
_________________________________
**Path Example**: /config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared

**Note** `'locahost.localdomain'` will always be that `constant value` do not make that **anything else!**.

**/config**:
This section indicates that the path is within the configuration section of the Panorama device. It contains all the configuration settings and parameters for the device.

**/devices**:
This part specifies that the configuration relates to devices managed by Panorama. Panorama can manage multiple devices, such as firewalls.

**/entry[@name='localhost.localdomain']**:
Note `'locahost.localdomain'` will always be that `constant value` do not make that **anything else!**.  The entry tag with the attribute @name='localhost.localdomain' identifies a specific device by its name. In this case, it refers to the device named "localhost.localdomain," which is a default or placeholder name for the device.

**/template**:
This section indicates that the path is within the templates section. Templates in Panorama are used to define configuration settings that can be applied to multiple devices.

**/entry[@name='CertificatesTemplate']**:
The entry tag with the attribute @name='CertificatesTemplate' identifies a specific template by its name. In this case, it refers to a template named "CertificatesTemplate."

**/config/shared**:
This part of the path indicates that the configuration settings within this template are shared settings. Shared settings are common configurations that can be used across multiple devices or contexts within the Panorama management system.
_________________________________

#### PANORAMA VIRTUAL SYSTEM PATH
__________________________________
**Path Example**: /config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys2']

The `[@name='localhost.localdomain']` on the two `entry` segments after `/devices` is optional: `/config/devices/entry/template/entry[@name='CertificatesTemplate']/config/devices/entry/vsys/entry[@name='vsys2']` is also accepted. Use the named form to match the XML API paths shown in Panorama; existing stores using the short form keep working.

**/config**:
This indicates that the path is within the configuration section of the Panorama device. It contains all the configuration settings and parameters for the device.

**/devices**:
This part specifies that the configuration relates to devices managed by Panorama. Panorama can manage multiple devices, such as firewalls.

**/entry[@name='localhost.localdomain']**:
The device entry. `localhost.localdomain` is the constant device name Panorama uses; the `[@name=...]` part may be omitted (a bare `/entry`).

**/template**:
This section indicates that the path is within the templates section. Templates in Panorama are used to define configuration settings that can be applied to multiple devices.

**/entry[@name='CertificatesTemplate']**:
The entry tag with the attribute @name='CertificatesTemplate' identifies a specific template by its name. In this case, it refers to a template named "CertificatesTemplate."

**/config/devices**:
This part of the path specifies that the configuration settings within this template apply to devices.

**/entry[@name='localhost.localdomain']**:
The device entry inside the template. As above, the `[@name=...]` part may be omitted. It leads to the virtual systems (vsys) section.

**/vsys**:
This section specifies that the path is within the virtual systems (vsys) section. Virtual systems allow multiple virtualized instances of firewall configurations within a single physical firewall.

**/entry[@name='vsys2']**:
The entry tag with the attribute @name='vsys2' identifies a specific virtual system by its name. In this case, it refers to a virtual system named "vsys2."
__________________________________

#### PANORAMA LEVEL
__________________________________
**Path Example**: /config/panorama

**/config**:
This indicates that the path is within the configuration section of the Panorama device. It contains all the configuration settings and parameters for the device.

**/panorama**:
This section specifies that the path is within the Panorama-specific configuration settings. This part of the configuration contains settings that are specific to the Panorama management system itself, rather than the devices it manages.
__________________________________

</details>

<details>
<summary>API User Setup Permissions in Panorama or Firewall Required</summary>

Tab          |  Security Items	
--------------|--------------------------
Xml Api       |Report,Log,Configuration,Operational Requests,Commit,Export,Import
Rest Api      |Objects/Devices,Panorama/Scheduled Config Push,Panorama/Templates,Panorama/Template Stacks,Panorama/Device Groups,System/Configuration,Plugins/Plugins
*** 

</details>

## Re-Enrollment / ODKG

Version 3.0.0 of this integration introduces support for re-enrollment, also known as [On-Device Key Generation (ODKG)](https://software.keyfactor.com/Core-Hosted/Current/Content/ReferenceGuide/On-Device-Key-Generation.htm). 

### Supported Key Sizes / Types for ODKG
As of writing, PAN-OS supports the following key types and sizes:
- RSA
    - 512
    - 1024
    - 2048
    - 3072
    - 4096
    - **If your next-generation firewall is in FIPS-CC mode, RSA key sizes must be either 2048 or 3072 bits.**
- ECC / ECDSA
    - 256
    - 384

Reference: [Palo Alto Generate Certificate documentation](https://docs.paloaltonetworks.com/ngfw/administration/certificate-management/obtain-certificates/generate-certificate)

> [!IMPORTANT]
> While this integration enforces the supported key types for ODKG, **this integration does not enforce key size restrictions for ODKG.** It is the responsibility of the user to ensure that the key sizes are compatible with their PAN-OS device and its configuration. PAN-OS will reject the request if the key size is not supported. Enrollment Pattern / Certificate Template configuration in Keyfactor Command can control the key size requirements for certificates issued through this integration.

### Alias Length

Similar to the note [2.5.1 release notes regarding alias length constraints](#release-251-update-on-alias-constraints), re-enrollment jobs also enforce the same alias length restrictions. For Panorama, alias length **must not** be more than 31 characters. For Firewall, alias length **must not** be more than 63 characters. If your store path points to Panorama, even if you are pushing the certificate to Firewall, you must keep alias length to at most 31 characters.

### Supported SANs
As of writing, PAN-OS supports the following SANs:
- DNS
- IP
- Email

PAN-OS allows multiple SANs of each supported type to be included in a certificate. The ODKG flow in Keyfactor Command supports specifying these SANs during the re-enrollment process. SAN types other than DNS, IP and Email are not included in the CSR and will be missing from the issued certificate.

### Trust Chain Building

On re-enrollment, due to a technical limitation in Keyfactor Command, only the end-entity certificate is returned from the CSR enrollment process. However, standard TLS implementations expect a full certificate chain to be provided for proper validation of the end-entity certificate with a trusted root.

PAN-OS presents only the certificates that were imported along with the end-entity certificate. Having the intermediate or root certificates in the device's certificate store does **not** cause PAN-OS to present them. If only the end-entity certificate is imported, clients connecting to the firewall may not be able to validate the certificate and **may not trust it**.

To work around this, the integration attempts to rebuild the trust chain before importing the certificate to PAN-OS. This process involves retrieving the intermediate and root certificates via the certificate's AIA information, or by accessing the orchestrator machine's trust store. If the trust chain cannot be built, only the end-entity certificate will be sent to PAN-OS.

Failure to build the trust chain will not fail the re-enrollment job, but it will return a Warning status if the rest of the job processed successfully. The message begins with:

```text
Enrollment completed but the certificate's trust chain could not be built.
```

If the job also produces a Panorama push warning (see [Push Failure Behavior](#push-failure-behavior)), both messages are returned together in the same Warning.

We recommend ensuring either the intermediate and root certificates have AIA information that is reachable from the orchestrator machine, or, in the case of a private CA, that the intermediate and root certificates are available in the orchestrator machine's trust store.

## Integration Tests

This project includes an [Integration Test](./PaloAlto.IntegrationTests) suite to help run the [test cases](#test-cases) below. Here are the steps to run the integration tests:

- Make sure you have .NET 6 or above installed
- Inside the Integration Tests directory, copy the `.env.test.example` to `.env.test` within the same directory.
- If needed, update the Properties of the file to "Copy always" to the output directory. This ensures the `.env.test` file is visible to the test runner.
- Inside your IDE of choice (Rider / Visual Studio), run the selected tests or run all tests.

## Test Cases
<details>
<summary>Firewall, Panorama Template and Panorama Level</summary>

Case Number|Case Name|Store Path|Enrollment Params|Expected Results|Passed|Screenshots
-------|----------|------------------|--------------------|----------------------------|----|--------
TC1|Firewall Enroll No Bindings|/config/shared|**Alias**:<br>www.certandchain.com<br>**Overwrite**:<br>false|Cert and Chain Installed on Firewall|True|![](images/TC1.gif)
TC1a|Firewall Enroll Template Stack|/config/shared|**Alias**:<br>www.tc1a.com<br>**Overwrite**:<br>false|Error Stating Template Stacks Not Used for Firewall|True|![](images/TC1a.gif)
TC2|Firewall Replace No Bindings|/config/shared|**Alias**:<br>www.certandchain.com<br>**Overwrite**:<br>true|Cert and Chain Installed on Firewall|True|![](images/TC2.gif)
TC3|Firewall Remove Bound Certificate|/config/shared|**Alias**:<br>0.13757535891685202<br>**Overwrite**:<br>false|Cert will **not** be removed because bound|True|![](images/TC3.gif)
TC4|Firewall Enroll Bindings|/config/shared|**Alias**:0.13757535891685202<br>**Overwrite**:<br>false|Will not replace cert since Overwrite=false|True|![](images/TC4.gif)
TC5|Firewall Replace Bound Certificate|/config/shared|**Alias**:0.13757535891685202<br>**Overwrite**:<br>true|Will replace cert bindings get automatically updated since Overwrite=true|True|![](images/TC5.gif)
TC6|Firewall Inventory|/config/shared|N/A|Inventory will finish and certs from shared location inventoried.|True|![](images/TC6.gif)
TC6a|Firewall Inventory No Trusted Certs|/config/shared|N/A|Inventory will finish no Trusted Certs and certs from shared location inventoried.|True|![](images/TC6.gif)
TC7|Firewall Inventory With Virtual System|/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']|N/A|Will Inventory all certificates from vsys1 on firewall|True|![](images/TC7.gif)
TC8|Firewall Enroll cert and chain to Virtual System|/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']|**Alias**:<br>www.ejbcacertandchain.com|Cert is installed along with chain.|True|![](images/TC8.gif)
TC9|Firewall Remove unbound cert from Virtual System|/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']|N/A|Will remove cert from test case 8 from Firewall Virtual System|True|![](images/TC9.gif)
TC10|Firewall Remove bound cert from Virtual System|/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']|**Alias**:<br>0.8168##|Cert will not be removed because it is bound.|True|![](images/TC10.gif)
TC11|Firewall Replace without Overwrite on Virtual System|/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']|**Alias**:<br>0.8168##<br>**Overwrite**:<br>true|User is warned Overwrite needs checked.|True|![](images/TC11.gif)
TC12|Firewall Renew cert on Shared and Virtual System|/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1'] and /config/shared|**Alias**:<br>www.renewtester.com|Cert renewed on vsys and shared locations|True|![](images/TC12.gif)
TC13|Firewall Replace bound cert on Virtual System|/config/devices/entry[@name='localhost.localdomain']/vsys/entry[@name='vsys1']|**Alias**:<br>0.8168##<br>**Overwrite**:<br>true|Cert will be replaced and binding updated on vsys.|True|![](images/TC13.gif)
TC14|Panorama Template Enroll Certificate|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>www.pantemptc1.com|Certificate is enrolled to shared location for template|True|![](images/TC14.gif)
TC14a|Panorama Invalid Template Stack|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>www.tc14a.com|Error Occurs with list of valid Template Stacks To Use|True|![](images/TC14a.gif)
TC15|Panorama Template Replace Certificate|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>www.pantemptc1.com<br>**Overwrite**:<br>true|Certificate is replaced in shared location for template|True|![](images/TC15.gif)
TC16|Panorama Template Remove unbound Certificate|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>www.pantemptc1.com|Certificate is removed from shared location for template|True|![](images/TC16.gif)
TC16a|Panorama Template Stack Push|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>www.tc16a.com|Certificate pushed to Template and Template Stack|True|![](images/TC16a.gif)
TC16c|Panorama Multiple Device Group Push|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>com.example.devicegroup|Certificate pushed to Template and Device Groups|True|![](images/TC16c.gif)
TC17|Panorama Template Replace bound Certificate|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>LongNameTest<br>**Overwrite**:<br>true|Certificate is replaced, binding updated in shared location for template|True|![](images/TC17.gif)
TC18|Panorama Template Remove bound Certificate|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>LongNameTest|Certificate is not removed because it is bound|True|![](images/TC18.gif)
TC18b|Panorama Template Remove multiple device groups bound Certificate|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|**Alias**:<br>com.example.devicegroup|Certificate is removed|True|![](images/TC18b.gif)
TC19|Panorama Template Shared Inventory|/config/devices/entry[@name='localhost.localdomain']/template/entry[@name='CertificatesTemplate']/config/shared|N/A|Certificates are inventoried from this location|True|![](images/TC19.gif)
TC20|Panorama Template Virtual System Inventory|/config/devices/entry/template/entry[@name='CertificatesTemplate']/config/devices/entry/vsys/entry[@name='vsys2']|N/A|Certificates are inventoried from this template vsys location|True|![](images/TC20.gif)
TC21|Panorama Template Virtual System Enroll Certificate|/config/devices/entry/template/entry[@name='CertificatesTemplate']/config/devices/entry/vsys/entry[@name='vsys2']|**Alias**:<br>www.vsys2enroll.com|Certificate is enrolled to vsys2 location for template|True|![](images/TC21.gif)
TC21a|Panorama Level Inventory No Trusted Certs|/config/panorama|N/A|Certificates are inventoried from this location No Trusted Certs|True|![](images/TC21a.gif)
TC22|Panorama Template Virtual System Replace unbound Certificate|/config/devices/entry/template/entry[@name='CertificatesTemplate']/config/devices/entry/vsys/entry[@name='vsys2']|**Alias**:<br>www.vsys2enroll.com|Certificate is replaced in vsys2 location for template|True|![](images/TC22.gif)
TC23|Panorama Template Virtual System Remove unbound Certificate|/config/devices/entry/template/entry[@name='CertificatesTemplate']/config/devices/entry/vsys/entry[@name='vsys2']|**Alias**:<br>www.vsys2enroll.com|Certificate is removed in vsys2 location for template|True|![](images/TC23.gif)
TC24|Panorama Template Virtual System Renew bound Certificate|/config/devices/entry/template/entry[@name='CertificatesTemplate']/config/devices/entry/vsys/entry[@name='vsys2']|**Alias**:<br>www.vsys2enroll.com|Certificate is renewed, binding updated in vsys2 location for template|True|![](images/TC24.gif)
TC25|Panorama Level Inventory|/config/panorama|N/A|Certificates are inventoried from this location|True|![](images/TC25.gif)
TC26|Panorama Level Enroll Cert and Chain|/config/panorama|**Alias**:<br>www.panlevelcertandchain.com|Panorama Level Install Cert and Chain|True|![](images/TC26.gif)
TC27|Panorama Level Enroll Cert overwrite warning|/config/panorama|**Alias**:<br>www.panlevelcertandchain.com<br>**Overwrite**:<br>false|Cert is not installed warned Overwrite is needed|True|![](images/TC27.gif)
TC28|Panorama Level Replace Cert|/config/panorama|**Alias**:<br>www.panlevelcertandchain.com<br>**Overwrite**:<br>true|Cert is replaced because Overwrite was used|True|![](images/TC28.gif)
TC29|Panorama Level Remove  unbound Cert|/config/panorama|N/A|Cert is removed because not bound|True|![](images/TC28.gif)
TC30|Panorama Level Replace bound Cert|/config/panorama|**Alias**:<br>PanoramaNoPK<br>**Overwrite**:<br>true|Cert is replaced, binding updated|True|![](images/TC30.gif)
TC31|Firewall previous version cert store settings|/config/shared|**Alias**:<br>www.extraparams.com<br>**Overwrite**:<br>false|Cert is still installed because it ignores extra params|True|![](images/TC31.gif)
</details>

## License

Apache License 2.0, see [LICENSE](LICENSE).

## Related Integrations

See all [Keyfactor Universal Orchestrator extensions](https://github.com/orgs/Keyfactor/repositories?q=orchestrator).
