# Account.Extend Plugin Project

## Overview

**Account.Extend** is a Dynamics 365 / Dataverse plugin project that extends the functionality of the Account entity with business-specific validations and automation.

### Included Plugins

- **ValidarCNPJ**: Validates Brazilian CNPJ (tax ID) on account creation

---

## Plugin: ValidarCNPJ

### Purpose

Validates the CNPJ (Cadastro Nacional da Pessoa Jurídica) of an account before record creation. If the CNPJ is invalid, the plugin prevents the account from being created, ensuring data quality.

### Business Rule

- **Entity**: Account (account)
- **Attribute**: rcl_cnpj (CNPJ field)
- **When**: On account creation (pre-operation)
- **Action**: Block creation if CNPJ is invalid
- **Message**: "The provided CNPJ is invalid. Please verify and try again."

### CNPJ Validation Rules

CNPJ is a 14-digit Brazilian business tax ID with the format: `XX.XXX.XXX/XXXX-XX`

The validator:
- ✅ Accepts formatted (`XX.XXX.XXX/XXXX-XX`) and unformatted (`XXXXXXXXXXXXXX`) input
- ✅ Rejects CNPJs with fewer/more than 14 digits
- ✅ Rejects CNPJs with all identical digits (e.g., 11111111111111)
- ✅ Validates both check digits using the official Brazilian algorithm
- ✅ Returns meaningful error messages on validation failure

### Registration Details

| Field | Value |
|-------|-------|
| **Plugin Name** | ValidarCNPJPlugin |
| **Message** | Create |
| **Stage** | Pre-operation (20) |
| **Mode** | Synchronous |
| **Primary Entity** | account |
| **Filtering Attributes** | rcl_cnpj |
| **Execution Order** | 1 (default) |

### Registration Checklist

See [REGISTRATION.md](./REGISTRATION.md) for complete pre-deployment and post-deployment checklists.

---

## Project Structure

```
Account.Extend/
├── Plugins/
│   └── ValidarCNPJPlugin.cs      # Main plugin class
├── Utilities/
│   └── CNPJValidator.cs          # CNPJ validation logic
├── Entities/                      # (Placeholder for early-bound classes)
├── Tests/                         # Unit tests (when added)
├── Properties/
│   └── AssemblyInfo.cs           # Assembly metadata
├── Account.Extend.csproj         # Project file
├── README.md                      # This file
└── REGISTRATION.md               # Plugin registration checklist
```

### Dependencies

- **Microsoft.CrmSdk.CoreAssemblies** (v9.0.2.45+) - Dataverse core types
- **Microsoft.IdentityModel.Clients.ActiveDirectory** (v3.19.8+) - Authentication
- **.NET Framework 4.6.2+** - Target framework

---

## Development

### Prerequisites

- Visual Studio 2019 or later
- .NET Framework 4.6.2 SDK
- Dataverse SDK NuGet packages (auto-restored from .csproj)
- Plugin Registration Tool (for deployment)

### Build

```bash
dotnet build
```

Output: `bin/Debug/Account.Extend.dll`

### Testing

Add unit tests in the `Tests/` folder to validate plugin behavior:
- ✅ Valid CNPJ (must not throw)
- ✅ Invalid CNPJ (must throw InvalidPluginExecutionException)
- ✅ Empty/null CNPJ (must skip validation)
- ✅ Depth check (must not process if depth > 2)

---

## Deployment

1. Build the project to generate `Account.Extend.dll`
2. Open **Plugin Registration Tool** in your Dataverse environment
3. Register the assembly
4. Register the plugin step (see [REGISTRATION.md](./REGISTRATION.md))
5. Enable the plugin in Dynamics 365
6. Test with sample accounts

---

## Troubleshooting

### Plugin Not Firing

- ✅ Verify plugin step is **enabled** in Plugin Registration Tool
- ✅ Confirm message name is "Create" (not "CreateRequest")
- ✅ Check that stage is "Pre-operation" (20)
- ✅ Ensure primary entity is set to "account"

### Invalid CNPJ Being Rejected

- ✅ Verify CNPJ format (14 digits, all numbers)
- ✅ Check that check digits are correct (use a [CNPJ validator online](https://www.cnpj.dev))
- ✅ Ensure attribute name is `rcl_cnpj` (case-sensitive in code, but logical name in Dataverse)

### Infinite Loop / Recursion

- ✅ Plugin includes depth check (depth > 2) to prevent recursion
- ✅ If still occurring, verify no other plugins on Create message are updating the account

---

## Support

For questions or issues, refer to:
- **Best Practices**: [.github/skills/d365-plugin-generator/references/best-practices.md](.github/skills/d365-plugin-generator/references/best-practices.md)
- **Microsoft Docs**: [Write Plug-ins (Dataverse)](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/write-plug-in)
- **CNPJ Format**: [Wikipedia - CNPJ](https://en.wikipedia.org/wiki/CNPJ)
