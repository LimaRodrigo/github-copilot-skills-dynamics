# Account.Extend Plugin Project — Setup Complete ✓

## 📋 Summary

Successfully created **Account.Extend** — a Dynamics 365 / Dataverse plugin project with the **ValidarCNPJ** plugin that validates Brazilian CNPJ tax IDs on account creation.

---

## 📁 Project Structure

```
Account.Extend/
│
├── Plugins/
│   └── ValidarCNPJPlugin.cs                 ← Main plugin (IPlugin implementation)
│
├── Utilities/
│   └── CNPJValidator.cs                     ← CNPJ validation logic
│
├── Entities/                                 ← Placeholder for early-bound classes
│
├── Tests/
│   └── CNPJValidatorTests.cs                ← Unit tests (MSTest framework)
│
├── Properties/
│   └── AssemblyInfo.cs                      ← Assembly metadata
│
├── Account.Extend.csproj                    ← Project file (NuGet packages)
│
├── README.md                                ← Project overview
├── DEVELOPMENT.md                           ← Developer guide
├── REGISTRATION.md                          ← Deployment checklist
└── SETUP_COMPLETE.md                        ← This file
```

---

## 🎯 Plugin Details: ValidarCNPJ

### Purpose
Validates Brazilian CNPJ (Cadastro Nacional da Pessoa Jurídica) on account creation, blocking invalid CNPJs.

### Registration
| Setting | Value |
|---------|-------|
| **Message** | Create |
| **Stage** | Pre-operation (20) |
| **Mode** | Synchronous |
| **Entity** | account |
| **Attribute** | rcl_cnpj |
| **Execution Order** | 1 |

### Features
✅ Validates CNPJ format (14 digits)  
✅ Checks verification digits (Brazilian algorithm)  
✅ Prevents all-identical-digit patterns (11111111111111)  
✅ Accepts formatted (`XX.XXX.XXX/XXXX-XX`) and unformatted input  
✅ Prevents creation with invalid CNPJ  
✅ Skips validation if CNPJ field is empty  
✅ Includes depth check to prevent infinite loops  
✅ Full tracing for debugging  

### Security Validations
- ✅ Depth > 2 check (infinite loop prevention)
- ✅ Target entity validation
- ✅ Attribute existence verification
- ✅ Null reference guards
- ✅ Comprehensive exception handling

---

## 🚀 Quick Start

### 1. Build the Project
```bash
cd Account.Extend
dotnet build
```
**Output**: `bin/Debug/Account.Extend.dll`

### 2. Run Unit Tests
```bash
dotnet test
```
**Includes**: CNPJ validation, formatting, edge cases

### 3. Deploy to Dataverse
See [REGISTRATION.md](./REGISTRATION.md) for:
- Assembly registration steps
- Plugin step configuration
- Pre/post-deployment checklists
- Testing procedures

---

## 📚 Documentation Files

| File | Purpose |
|------|---------|
| **README.md** | Project overview, business rules, plugin details |
| **DEVELOPMENT.md** | Developer guide, build instructions, testing |
| **REGISTRATION.md** | Deployment checklist, configuration, sign-off |
| **Account.Extend.csproj** | Project file with NuGet dependencies |

---

## 🔍 Code Files

### Plugin Implementation
**[ValidarCNPJPlugin.cs](./Plugins/ValidarCNPJPlugin.cs)**
- Implements `IPlugin` interface
- Pre-operation validation on account creation
- Calls CNPJValidator for business logic
- Includes all security checks and tracing

### Validation Utility
**[CNPJValidator.cs](./Utilities/CNPJValidator.cs)**
- CNPJ format validation (14 digits)
- Check digit verification
- Formatting utility
- Reusable for other plugins

### Unit Tests
**[CNPJValidatorTests.cs](./Tests/CNPJValidatorTests.cs)**
- Valid CNPJ tests (formatted & unformatted)
- Invalid CNPJ tests (wrong digits, insufficient length)
- Edge cases (null, empty, identical digits)
- Formatting tests

### Project Configuration
**[Account.Extend.csproj](./Account.Extend.csproj)**
- Target Framework: .NET 4.6.2
- NuGet Packages:
  - Microsoft.CrmSdk.CoreAssemblies (9.0.2.45)
  - Microsoft.CrmSdk.Data (9.0.2.45)
  - Microsoft.IdentityModel.Clients.ActiveDirectory (3.19.8)

**[AssemblyInfo.cs](./Properties/AssemblyInfo.cs)**
- Assembly metadata
- Version: 1.0.0.0
- Company: YourCompany

---

## ✨ Features & Best Practices

### Security ✓
- Input validation (CNPJ format, length, digits)
- Depth check to prevent infinite loops
- Null reference guards throughout
- Proper exception handling
- No hardcoded values

### Performance ✓
- Synchronous (lightweight pre-operation validation)
- No database queries
- CNPJ validation algorithm optimized
- Skips processing if CNPJ empty

### Maintainability ✓
- Clean code structure (Plugins, Utilities, Tests)
- XML documentation comments
- Unit tests for validation logic
- Developer guide included

### Deployment Ready ✓
- Release build ready
- Registration checklist included
- Pre/post-deployment validation steps
- Troubleshooting guide

---

## 📝 Next Steps

### Immediate Actions
1. [ ] Review [README.md](./README.md) for project overview
2. [ ] Read [DEVELOPMENT.md](./DEVELOPMENT.md) for build instructions
3. [ ] Build project: `dotnet build`
4. [ ] Run tests: `dotnet test`

### Before Deployment
1. [ ] Update `YourCompany` namespace to your company name
2. [ ] Update Assembly GUID in AssemblyInfo.cs
3. [ ] Verify CNPJ validation rules match your business requirements
4. [ ] Add additional entities/attributes if needed
5. [ ] Complete pre-deployment checklist in [REGISTRATION.md](./REGISTRATION.md)

### Deployment
1. [ ] Create Release build: `dotnet build -c Release`
2. [ ] Use Plugin Registration Tool to register assembly
3. [ ] Register plugin step (see [REGISTRATION.md](./REGISTRATION.md))
4. [ ] Enable plugin in Dynamics 365
5. [ ] Test with sample accounts
6. [ ] Complete post-deployment checklist

### Future Enhancements
- [ ] Add CPF (individual tax ID) validation
- [ ] Extend to Contact entity
- [ ] Add async plugin for related operations
- [ ] Create plugin for Update message (CNPJ change validation)
- [ ] Add multi-language error messages

---

## 🛠️ Technology Stack

- **Language**: C# (.NET 4.6.2)
- **Framework**: Dynamics 365 / Dataverse SDK (Microsoft.Xrm.Sdk)
- **Testing**: MSTest (adjust if using xUnit/NUnit)
- **Build**: .NET CLI / Visual Studio 2019+

---

## 📞 Support & Resources

### Documentation
- [Project README](./README.md) — Overview & business rules
- [Development Guide](./DEVELOPMENT.md) — Build & testing
- [Deployment Checklist](./REGISTRATION.md) — Registration steps
- [Best Practices](../.github/skills/d365-plugin-generator/references/best-practices.md) — Security & performance

### External References
- [Microsoft: Write Plug-ins](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/write-plug-in)
- [CNPJ Format](https://en.wikipedia.org/wiki/CNPJ)
- [Plugin Registration Tool](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/download-tools-nuget)

---

## ✓ Completion Checklist

- [x] Project structure created
- [x] ValidarCNPJ plugin implemented
- [x] CNPJ validation utility created
- [x] Unit tests written
- [x] Project file configured with dependencies
- [x] Documentation completed
- [x] Deployment checklist provided
- [x] Developer guide included

---

**Project Created**: 2026-06-09  
**Status**: ✅ Ready for Development & Deployment  
**Version**: 1.0.0.0

For questions, refer to the documentation files or the skill: **d365-plugin-generator**
