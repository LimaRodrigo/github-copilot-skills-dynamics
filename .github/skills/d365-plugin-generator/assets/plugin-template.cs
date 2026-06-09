using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace YourCompany.Dynamics365.Plugins
{
    /// <summary>
    /// [DESCRIPTION: What this plugin does and when it fires]
    /// 
    /// Message: [MESSAGE_NAME] (e.g., Create, Update, Delete)
    /// Stage: [PRE_OPERATION|POST_OPERATION]
    /// Primary Entity: [ENTITY_LOGICAL_NAME]
    /// Filtering Attributes: [ATTRIBUTES_THAT_TRIGGER_THIS]
    /// </summary>
    public class YourPluginNamePlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            if (serviceProvider == null)
                throw new ArgumentNullException(nameof(serviceProvider));

            try
            {
                // Get required services
                var context = (IPluginExecutionContext)serviceProvider
                    .GetService(typeof(IPluginExecutionContext));
                
                var factory = (IOrganizationServiceFactory)serviceProvider
                    .GetService(typeof(IOrganizationServiceFactory));
                
                var service = factory.CreateOrganizationService(context.UserId);
                
                var tracingService = (ITracingService)serviceProvider
                    .GetService(typeof(ITracingService));

                // VALIDATION 1: Prevent infinite loops
                if (context.Depth > 2)
                {
                    tracingService?.Trace("Plugin execution stopped: Depth {0} exceeds threshold", context.Depth);
                    return;
                }

                // VALIDATION 2: Ensure Target exists
                if (!context.InputParameters.Contains("Target") || 
                    !(context.InputParameters["Target"] is Entity target))
                {
                    throw new InvalidPluginExecutionException("Target entity is required but not found");
                }

                tracingService?.Trace("Plugin triggered for {0} (ID: {1})", target.LogicalName, target.Id);

                // VALIDATION 3: Check required attributes
                if (!target.Contains("name"))
                {
                    throw new InvalidPluginExecutionException("Required attribute 'name' is missing");
                }

                // PLUGIN LOGIC HERE
                // Example: Update related records
                ExecutePluginLogic(service, tracingService, context, target);
            }
            catch (FaultException<OrganizationServiceFault> ex)
            {
                throw new InvalidPluginExecutionException(
                    string.Format("An error occurred in YourPluginNamePlugin: {0}", ex.Message), ex);
            }
            catch (Exception ex)
            {
                tracingService?.Trace("Unexpected error: {0}", ex.ToString());
                throw new InvalidPluginExecutionException(
                    string.Format("An unexpected error occurred in YourPluginNamePlugin: {0}", ex.Message), ex);
            }
        }

        private void ExecutePluginLogic(
            IOrganizationService service,
            ITracingService tracingService,
            IPluginExecutionContext context,
            Entity target)
        {
            // TODO: Implement your plugin logic here
            // 
            // Example operations:
            // - Update entity attributes
            // - Create related records
            // - Call external services
            // - Validate business rules

            tracingService?.Trace("Plugin logic executed successfully");
        }
    }
}
