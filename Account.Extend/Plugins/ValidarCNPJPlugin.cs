using System;
using Microsoft.Xrm.Sdk;
using YourCompany.Dynamics365.Account.Extend.Utilities;

namespace YourCompany.Dynamics365.Account.Extend.Plugins
{
    /// <summary>
    /// Plugin: ValidarCNPJ
    /// 
    /// Validates the CNPJ (Brazilian tax ID) of an account (customer) on creation.
    /// If the CNPJ is invalid, the plugin prevents the record from being created.
    /// 
    /// Message: Create
    /// Stage: Pre-operation (20)
    /// Primary Entity: account
    /// Filtering Attributes: rcl_cnpj
    /// Mode: Synchronous
    /// </summary>
    public class ValidarCNPJPlugin : IPlugin
    {
        // Attribute names (logical names in Dataverse)
        private const string CNPJ_ATTRIBUTE = "rcl_cnpj";
        private const string ACCOUNT_LOGICAL_NAME = "account";

        public void Execute(IServiceProvider serviceProvider)
        {
            if (serviceProvider == null)
                throw new ArgumentNullException(nameof(serviceProvider));

            try
            {
                // Get required services
                var context = (IPluginExecutionContext)serviceProvider
                    .GetService(typeof(IPluginExecutionContext));

                var tracingService = (ITracingService)serviceProvider
                    .GetService(typeof(ITracingService));

                tracingService?.Trace("ValidarCNPJPlugin started");

                // VALIDATION 1: Prevent infinite loops
                if (context.Depth > 2)
                {
                    tracingService?.Trace("Plugin execution stopped: Depth {0} exceeds threshold", context.Depth);
                    return;
                }

                // VALIDATION 2: Only execute on Create message and Pre-operation stage
                if (context.MessageName != "Create" || context.Stage != 20)
                {
                    tracingService?.Trace("Plugin skipped: Message={0}, Stage={1}. Expected Create (20)", 
                        context.MessageName, context.Stage);
                    return;
                }

                // VALIDATION 3: Ensure Target exists and is an Entity
                if (!context.InputParameters.Contains("Target") || 
                    !(context.InputParameters["Target"] is Entity target))
                {
                    throw new InvalidPluginExecutionException("Target entity is required but not found");
                }

                // VALIDATION 4: Verify this is an account entity
                if (target.LogicalName != ACCOUNT_LOGICAL_NAME)
                {
                    tracingService?.Trace("Plugin skipped: Entity {0} is not an account", target.LogicalName);
                    return;
                }

                tracingService?.Trace("Processing account creation - ID: {0}", target.Id);

                // Get CNPJ value if present
                if (!target.Contains(CNPJ_ATTRIBUTE))
                {
                    tracingService?.Trace("CNPJ attribute ({0}) not present in creation. Skipping validation.", 
                        CNPJ_ATTRIBUTE);
                    return;
                }

                string cnpj = target.GetAttributeValue<string>(CNPJ_ATTRIBUTE);

                // If CNPJ is empty/null, skip validation (optional field)
                if (string.IsNullOrWhiteSpace(cnpj))
                {
                    tracingService?.Trace("CNPJ is empty. Skipping validation.");
                    return;
                }

                // Validate CNPJ
                if (!CNPJValidator.IsValid(cnpj))
                {
                    tracingService?.Trace("Invalid CNPJ detected: {0}", cnpj);
                    throw new InvalidPluginExecutionException(
                        $"The provided CNPJ ({cnpj}) is invalid. Please verify and try again.");
                }

                tracingService?.Trace("CNPJ validation successful: {0}", cnpj);
                tracingService?.Trace("ValidarCNPJPlugin completed successfully");
            }
            catch (FaultException<OrganizationServiceFault> ex)
            {
                throw new InvalidPluginExecutionException(
                    string.Format("An error occurred in ValidarCNPJPlugin: {0}", ex.Message), ex);
            }
            catch (InvalidPluginExecutionException)
            {
                // Re-throw InvalidPluginExecutionException to prevent record creation
                throw;
            }
            catch (Exception ex)
            {
                var tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
                tracingService?.Trace("Unexpected error in ValidarCNPJPlugin: {0}", ex.ToString());
                throw new InvalidPluginExecutionException(
                    string.Format("An unexpected error occurred in ValidarCNPJPlugin: {0}", ex.Message), ex);
            }
        }
    }
}
