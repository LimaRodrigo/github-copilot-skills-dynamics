# Dynamics 365 Plugin Best Practices

## Security

### 1. Always Validate Input
```csharp
// ✅ GOOD
if (!context.InputParameters.Contains("Target") || !(context.InputParameters["Target"] is Entity target))
    throw new InvalidPluginExecutionException("Target is required");

// ❌ BAD
var target = (Entity)context.InputParameters["Target"]; // Can throw null reference
```

### 2. Depth Check to Prevent Infinite Loops
```csharp
// ✅ GOOD - Stop at depth 2 (adjust threshold as needed)
if (context.Depth > 2)
{
    tracingService.Trace("Infinite loop prevention: Depth {0}", context.Depth);
    return;
}

// ❌ BAD - No depth check allows recursion
```

### 3. Validate Attributes Before Access
```csharp
// ✅ GOOD
if (target.Contains("name") && target["name"] != null)
    string name = target["name"].ToString();

// ✅ GOOD - With early-bound types
if (target.Name != null)
    string name = target.Name;

// ❌ BAD - Throws NullReferenceException if attribute missing
string name = target["name"].ToString();
```

### 4. Use Early-Bound Types When Available
```csharp
// ✅ GOOD - Type-safe and intellisense support
var account = target.ToEntity<Account>();
account.Name = "New Account";

// ⚠️ ACCEPTABLE - Late-bound, no intellisense
var account = (Entity)target;
account["name"] = "New Account";
```

## Performance

### 1. Minimize Synchronous Plugin Work
- Pre-operation: Light validation only
- Post-operation: Keep quick or use asynchronous mode for heavy operations

```csharp
// ✅ GOOD - Async for heavy work
if (context.Stage == 40) // Post-operation
{
    context.Mode = 1; // Asynchronous
    // Long-running operations here
}
```

### 2. Avoid Database Queries in Synchronous Plugins
```csharp
// ❌ BAD - Heavy query in sync plugin blocks transaction
var records = service.RetrieveMultiple(new QueryExpression(...));

// ✅ BETTER - Use asynchronous for queries
if (context.Stage == 40) // Post-operation
    var records = service.RetrieveMultiple(new QueryExpression(...));
```

### 3. Use QueryExpression Efficiently
```csharp
// ✅ GOOD - Select only needed columns
var query = new QueryExpression("account")
{
    ColumnSet = new ColumnSet("accountid", "name"), // Specific columns
    TopCount = 10 // Limit results
};

// ❌ BAD - Retrieve all columns for all records
var query = new QueryExpression("account")
{
    ColumnSet = new ColumnSet(true) // All columns
};
```

## Reliability

### 1. Proper Exception Handling
```csharp
// ✅ GOOD
try
{
    // Plugin logic
}
catch (FaultException<OrganizationServiceFault> ex)
{
    tracingService.Trace("Service error: {0}", ex.Message);
    throw new InvalidPluginExecutionException("Operation failed: " + ex.Message, ex);
}
catch (Exception ex)
{
    tracingService.Trace("Unexpected error: {0}", ex.ToString());
    throw;
}

// ❌ BAD - Silent failures
try
{
    // Plugin logic
}
catch
{
    // Swallowing exceptions
}
```

### 2. Comprehensive Tracing
```csharp
// ✅ GOOD - Log entry, exit, and key decisions
tracingService.Trace("Plugin started");
tracingService.Trace("Processing account: {0}", target.Id);
tracingService.Trace("Plugin completed successfully");

// ❌ BAD - No logging
// No way to debug issues
```

### 3. Null Reference Guards
```csharp
// ✅ GOOD
var serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

var tracingService = serviceProvider.GetService(typeof(ITracingService)) as ITracingService;
// tracingService can be null, so check before use:
tracingService?.Trace("Message");

// ❌ BAD
var tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
tracingService.Trace("Message"); // Throws NullReferenceException if service not available
```

## Configuration Best Practices

### 1. Plugin Registration
- **Message**: Match exact Dataverse message name (Create, Update, Delete, etc.)
- **Stage**: 
  - Pre-operation (20): Fires before database write — use for validation
  - Post-operation (40): Fires after database write — use for cascading updates
- **Mode**:
  - Synchronous: Blocks transaction; limit to validations
  - Asynchronous: Non-blocking; use for integrations and long operations
- **Entity**: Use logical name (lowercase with underscores)
- **Filtering Attributes**: Leave empty to respond to all attributes, or specify triggers

### 2. Execution Order
- When multiple plugins on same event, set execution order (0, 1, 2, etc.)
- Lower numbers execute first

### 3. Plugin Isolation
- Dynamics 365 Online: Sandbox (isolated)
- Dynamics 365 On-Premises: Full/Partial/None

## Common Patterns

### Pattern 1: Create Related Record
```csharp
if (context.MessageName == "Create" && context.Stage == 40) // Post-operation
{
    var relatedEntity = new Entity("related_entity_name")
    {
        ["name"] = "Auto-created record",
        ["parentid"] = new EntityReference(target.LogicalName, target.Id)
    };
    service.Create(relatedEntity);
}
```

### Pattern 2: Update Parent Record
```csharp
if (context.MessageName == "Update" && context.Stage == 40)
{
    var parentRef = target.GetAttributeValue<EntityReference>("parentid");
    if (parentRef != null)
    {
        var parentUpdate = new Entity(parentRef.LogicalName, parentRef.Id)
        {
            ["lastupdated"] = DateTime.UtcNow
        };
        service.Update(parentUpdate);
    }
}
```

### Pattern 3: Pre-Operation Validation
```csharp
if (context.MessageName == "Create" && context.Stage == 20) // Pre-operation
{
    if (string.IsNullOrEmpty(target.GetAttributeValue<string>("name")))
        throw new InvalidPluginExecutionException("Name is required");
}
```

## Testing

- **Unit Tests**: Mock `IServiceProvider`, `IPluginExecutionContext`, `IOrganizationService`
- **Integration Tests**: Register in dev environment and test against real Dataverse
- **Manual Testing**: Verify via Plugin Trace Logs
- **Test Coverage**: Validations, normal flow, edge cases (null, missing attributes)

## Troubleshooting

| Issue | Cause | Solution |
|-------|-------|----------|
| Plugin not firing | Disabled step or wrong message | Check Plugin Registration Tool; enable step |
| Infinite loop | No depth check or recursive logic | Add depth validation; review for recursion |
| NullReferenceException | Accessing null attributes | Add null checks and `.Contains()` validations |
| Slow transaction | Heavy queries in sync plugin | Move to async or pre-filter queries |
| Assembly not found | Plugin assembly not registered | Register in correct stage; check version |

---

For more info: [Microsoft Dataverse Plugin Documentation](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/write-plug-in)
