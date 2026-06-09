---
name: d365-plugin-generator
description: 'Generate, review, and refactor Dynamics 365 / Dataverse plugins. Use when: creating new plugins, reviewing plugin code for compliance, refactoring existing plugins. Generates secure, optimized IPlugin implementations with registration checklists.'
argument-hint: 'Plugin name, operation type (create/review/refactor), or specific requirement'
user-invocable: true
---

# Dynamics 365 Plugin Generator

## When to Use

- **Create**: Generate new Dynamics 365 plugins following project standards
- **Review**: Audit existing plugins for security, performance, and compliance
- **Refactor**: Improve plugin code while maintaining functionality and avoiding infinite loops

## Core Principles

1. **Security First**: Validate depth, target, and entity attributes before access
2. **Project-Aligned**: Respect `.github/copilot-instructions.md` guidelines
3. **Early-Bound Types**: Use generated early-bound classes when available
4. **Registration Ready**: Generate plugin registration checklist alongside code

## Step-by-Step Procedure

### Phase 1: Analyze Project Context

1. Check for `.github/copilot-instructions.md` in the repository
2. Identify project's C# version and Dataverse SDK version
3. Locate early-bound generated classes (typically in `Entities/` or `Models/`)
4. Determine test framework used (xUnit, NUnit, MSTest — do not assume)

**Tool**: Use semantic search or file exploration to gather context

### Phase 2: Generate Plugin Code

When creating or refactoring plugins, follow this structure:

1. **Plugin Class Declaration**
   - Implement `IPlugin`
   - Add XML documentation

2. **Execute Method Implementation**
   ```csharp
   public void Execute(IServiceProvider serviceProvider)
   {
       // 1. Get services
       var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
       var factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
       var service = factory.CreateOrganizationService(context.UserId);
       var tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

       // 2. Validate depth to prevent infinite loops
       if (context.Depth > 2)
       {
           tracingService?.TracingService.Trace("Infinite loop prevention: Depth exceeds threshold");
           return;
       }

       // 3. Validate Target exists
       if (!context.InputParameters.Contains("Target") || !(context.InputParameters["Target"] is Entity target))
       {
           throw new InvalidPluginExecutionException("Target entity is required");
       }

       // 4. Plugin logic here...
   }
   ```

3. **Key Validations**
   - ✅ Depth check to prevent infinite loops
   - ✅ Target entity validation
   - ✅ Attribute existence checks before access
   - ✅ Null reference guards for related records

4. **Use Early-Bound Classes** (if available in project)
   - Replace `Entity target` with typed class: `var account = target.ToEntity<Account>()`
   - Use strongly-typed properties: `target.Name` instead of `target["name"]`

### Phase 3: Review & Audit

When reviewing existing plugins, validate:

- [ ] Implements `IPlugin` interface correctly
- [ ] All required services obtained properly
- [ ] Depth validation present and appropriate threshold
- [ ] Target and attributes validated before access
- [ ] Early-bound types used when available
- [ ] No hard-coded values for messages or entity names
- [ ] Proper exception handling with meaningful messages
- [ ] Tracing enabled for debugging

### Phase 4: Generate Registration Checklist

Create a plugin registration checklist documenting:

- **Plugin Name**: Class name of the plugin
- **Message**: The Dynamics 365 message it responds to (e.g., Create, Update, Delete)
- **Stage**: Pre-operation or Post-operation
- **Mode**: Synchronous or Asynchronous
- **Primary Entity**: Entity logical name (e.g., account, contact)
- **Filtering Attributes**: Which attributes trigger the plugin (leave empty for all)
- **Execution Order**: Recommended order when multiple plugins on same event
- **User Context**: System or specific user

**Template**: [registration-checklist.md](./assets/registration-checklist.md)

## Assets

- **[Plugin Code Template](./assets/plugin-template.cs)** — Boilerplate structure for new plugins
- **[Registration Checklist](./assets/registration-checklist.md)** — Plugin registration requirements
- **[Best Practices Reference](./references/best-practices.md)** — Security and performance guidelines

## Important Notes

1. **Respect Project Guidelines**: If `.github/copilot-instructions.md` exists, its rules override these defaults
2. **Test Framework**: Do not assume a test framework (xUnit, NUnit, MSTest). Identify from the project structure
3. **Entity Names**: Always use logical names (lowercase with underscores, e.g., `new_entity`) for Dataverse
4. **SDK Version**: Confirm Dataverse/CRM SDK version compatibility before generating code
5. **Performance**: Minimize synchronous plugins; prefer asynchronous for long-running operations

## Common Scenarios

### Scenario 1: Create Pre-Operation Plugin
- Validates data before create/update
- Modify entity before save
- Prevent invalid state transitions

### Scenario 2: Create Post-Operation Plugin  
- Create related records
- Update parent records
- Send notifications or integrations

### Scenario 3: Refactor Existing Plugin
- Remove infinite loop risks
- Add comprehensive validation
- Migrate to early-bound types
- Add tracing for debugging

## Troubleshooting

**Issue**: Plugin not firing after registration
- Check message name matches configured message
- Verify primary entity and stage settings
- Ensure plugin assembly is enabled in Dataverse

**Issue**: Infinite loop / recursion
- Verify depth check logic and threshold
- Add infinite loop prevention flags in context
- Consider asynchronous execution

**Issue**: EntityReference errors**
- Use `context.InputParameters["Target"] as Entity` with null check
- Validate attribute exists before accessing: `target.Contains("attributename")`

---

For detailed best practices, see [Best Practices Reference](./references/best-practices.md).
