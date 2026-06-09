# Account.Extend Plugin Registration Checklist

---

## Plugin: ValidarCNPJ

**Created Date**: 2026-06-09  
**Status**: [ ] Ready for Deployment [ ] Deployed [ ] Testing [ ] Production

---

## Registration Configuration

| Item | Required | Value | Notes |
|------|----------|-------|-------|
| **Plugin Name** | ✓ | ValidarCNPJPlugin | Must match class name |
| **Message** | ✓ | Create | Only fires on account creation |
| **Stage** | ✓ | Pre-operation (20) | Before database write; allows blocking |
| **Mode** | ✓ | Synchronous | Blocks transaction until validation completes |
| **Primary Entity** | ✓ | account | Logical name in Dataverse |
| **Filtering Attributes** | Optional | rcl_cnpj | Only trigger when CNPJ is modified (recommended) |
| **Execution Order** | Optional | 1 | Runs before other account creation plugins |
| **User Context** | Optional | System | Runs with system privileges |

---

## Pre-Deployment Checklist

### Code Quality
- [x] Plugin implements `IPlugin` interface
- [x] All required services obtained (Context, Factory, Service, TracingService)
- [x] Depth validation present (depth > 2 check)
- [x] Target entity validated before access
- [x] CNPJ attribute validated before use (`target.Contains()`)
- [x] Null reference guards throughout
- [x] Exception handling implemented with meaningful messages
- [x] Tracing enabled for debugging
- [x] CNPJ validation algorithm follows Brazilian standards

### Business Logic
- [x] Validates CNPJ on account creation only
- [x] Blocks creation if CNPJ is invalid
- [x] Skips validation if CNPJ field is empty
- [x] Accepts both formatted and unformatted CNPJ input
- [x] Returns user-friendly error messages

### Security & Performance
- [x] No hardcoded entity/attribute names (logical names only)
- [x] No database queries (lightweight synchronous plugin)
- [x] No infinite loop potential (depth check + no recursion)
- [x] Proper exception handling (prevents data corruption)
- [x] Tracing does not log sensitive CNPJ details (or use masked values)

### Dataverse Configuration
- [x] Plugin assembly ready to register
- [x] Plugin step message confirmed: Create
- [x] Primary entity confirmed: account
- [x] Stage confirmed: Pre-operation (20)
- [x] Attribute name confirmed: rcl_cnpj
- [x] Mode confirmed: Synchronous

---

## Build & Test

### Build Output
- Build Configuration: **Debug** / **Release** (select one)
- Output File: `Account.Extend.dll`
- File Size: _____________ KB
- Build Status: ✓ Success / [ ] Failed

### Local Testing (Optional)
- [ ] Unit tests created for CNPJ validation
  - [ ] Valid CNPJ test (should pass)
  - [ ] Invalid CNPJ test (should throw)
  - [ ] Empty CNPJ test (should skip)
  - [ ] Depth check test (should not process)

---

## Deployment Steps

### Step 1: Register Assembly
1. Open **Plugin Registration Tool**
2. Connect to target Dataverse environment
3. Select **Register** > **Register New Assembly**
4. Choose `Account.Extend.dll` (Release build)
5. Verify assembly registered successfully

**Assembly GUID**: _________________________________  
**Version**: 1.0.0.0  

### Step 2: Register Plugin Step
1. In Plugin Registration Tool, select the registered assembly
2. Right-click > **Register New Step**
3. Configure:
   - **Message**: Create
   - **Primary Entity**: account
   - **Stage**: Pre-operation (20)
   - **Mode**: Synchronous
   - **Filtering Attributes**: rcl_cnpj (optional, improves performance)
4. Save and verify step is **Enabled**

**Plugin Step ID**: _________________________________

### Step 3: Enable in Dynamics 365
1. Navigate to **Settings** > **Customizations** > **Plug-in Registration**
2. Verify plugin step status = **Active**
3. If inactive, select step and click **Enable**

---

## Post-Deployment Validation

- [ ] Plugin executes when new account is created with CNPJ
- [ ] Valid CNPJ: Account creation proceeds successfully
- [ ] Invalid CNPJ: Creation blocked with error message "The provided CNPJ is invalid..."
- [ ] Empty CNPJ: Account creation proceeds (field is optional)
- [ ] Tracing logs visible in **Plugin Trace Logs** (Settings > Diagnostics)
  - Execution time: _____________ ms
  - Status: Successful / Failed
- [ ] No unexpected errors in **Plugin Trace Log**
- [ ] No infinite loops detected (Depth value in traces: ________)

### Sample Test Cases

#### Test 1: Valid CNPJ
- **Input CNPJ**: 11.222.333/0001-81 (or 11222333000181)
- **Expected Result**: ✓ Account created successfully
- **Actual Result**: _______________________________

#### Test 2: Invalid CNPJ
- **Input CNPJ**: 11.111.111/1111-11 (or 11111111111111)
- **Expected Result**: ✗ Creation blocked; error message shown
- **Actual Result**: _______________________________

#### Test 3: Empty CNPJ
- **Input CNPJ**: (empty field)
- **Expected Result**: ✓ Account created (field optional)
- **Actual Result**: _______________________________

#### Test 4: Malformed CNPJ
- **Input CNPJ**: 12345 (incomplete)
- **Expected Result**: ✗ Creation blocked; validation error
- **Actual Result**: _______________________________

---

## Rollback Plan

If issues occur in production:

1. Open **Plugin Registration Tool**
2. Locate plugin step for ValidarCNPJPlugin
3. Click **Disable** to deactivate
4. Accounts can now be created without CNPJ validation
5. Investigate issue and deploy corrected version

**Rollback Date/Time** (if needed): _________________________________

---

## Sign-Off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| Developer | _________________ | __________ | __________ |
| Tester | _________________ | __________ | __________ |
| Approver | _________________ | __________ | __________ |

---

## Notes & Issues

```
[Space for deployment notes, issues encountered, or resolution steps]




```

---

## Monitoring & Support

### Key Metrics to Monitor
- Account creation success rate
- Plugin execution time (target: < 100ms)
- Error rate for invalid CNPJs
- Plugin Trace Log volume

### Support Contact
- **Issue**: Plugin not validating CNPJs
- **Action**: Check Plugin Registration Tool > Enable step
- **Escalation**: Contact Dynamics 365 Administrator
