# Plugin Registration Checklist

**Plugin Name**: ___________________  
**Created Date**: ___________________

## Registration Configuration

| Item | Required | Value | Notes |
|------|----------|-------|-------|
| **Message** | ✓ | | e.g., Create, Update, Delete, Retrieve, RetrieveMultiple |
| **Stage** | ✓ | [ ] Pre-operation [ ] Post-operation | Pre = before save, Post = after save |
| **Mode** | ✓ | [ ] Synchronous [ ] Asynchronous | Sync blocks transaction, Async runs separately |
| **Primary Entity** | ✓ | | Logical name in lowercase (e.g., account, contact) |
| **Filtering Attributes** | Optional | | Leave empty = all attributes trigger plugin |
| **Execution Order** | Optional | | Order among multiple plugins on same event |

## Pre-Deployment Checklist

### Code Quality
- [ ] Plugin implements `IPlugin` interface
- [ ] All required services obtained: `IPluginExecutionContext`, `IOrganizationServiceFactory`, `IOrganizationService`, `ITracingService`
- [ ] Depth validation present (depth > 2 check)
- [ ] Target entity validated before access
- [ ] Attributes validated before use: `target.Contains("attributename")`
- [ ] No null reference exceptions (proper null checks)
- [ ] Exception handling implemented (try-catch with meaningful messages)
- [ ] Tracing enabled throughout for debugging
- [ ] Uses early-bound types when available in project

### Security & Performance
- [ ] No hardcoded entity/attribute names (use logical names)
- [ ] No database queries in synchronous plugins (or minimal)
- [ ] No infinite loop potential (depth check + no recursive calls)
- [ ] Long-running operations use asynchronous mode
- [ ] Proper user context (System vs. specific user)
- [ ] No sensitive data logged to tracing service

### Dataverse Configuration
- [ ] Plugin assembly registered in Dataverse
- [ ] Plugin step registered with correct message
- [ ] Plugin step enabled (Status = Active)
- [ ] Primary entity matches Dataverse entity logical name
- [ ] Stage set correctly (Pre vs. Post-operation)
- [ ] Filtering attributes set or intentionally left empty

## Post-Deployment Validation

- [ ] Plugin executes when expected event occurs
- [ ] Tracing logs visible in Plugin Trace Logs
- [ ] No unexpected errors in event logs
- [ ] Related records/updates working as designed
- [ ] Performance acceptable (execution time < threshold)
- [ ] No recursion/infinite loops detected

## Registration in Dataverse

**Steps to register (using Plugin Registration Tool or Power Platform CLI)**:

1. Sign in to Dynamics 365 environment
2. Register Assembly: Select plugin .dll file
3. Register Plugin Step:
   - Message: [_______________]
   - Stage: [Pre-operation / Post-operation]
   - Mode: [Synchronous / Asynchronous]
   - Primary Entity: [_______________]
   - Filtering Attributes: [_______________]
4. Deploy and test

## Notes & Issues

```
[Space for notes, issues encountered, or resolution steps]
```

---

**Registered By**: ___________________ **Date**: ___________  
**Last Modified**: ___________________ **Date**: ___________
