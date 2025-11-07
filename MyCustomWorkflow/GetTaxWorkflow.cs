using System;
using System.Activities;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Sdk.Workflow;

namespace MyCustomWorkflow
{
    public class CalculateDiscount : CodeActivity
    {
        // Input parameter: Contact record
        [Input("Contact")]
        [ReferenceTarget("contact")]
        public InArgument<EntityReference> Contact { get; set; }

        // Output parameter: Calculated discount
        [Output("Discount Percentage")]
        public OutArgument<decimal> Discount { get; set; }

        protected override void Execute(CodeActivityContext context)
        {
            // Get CRM services
            ITracingService tracingService = context.GetExtension<ITracingService>();
            IWorkflowContext workflowContext = context.GetExtension<IWorkflowContext>();
            IOrganizationServiceFactory serviceFactory = context.GetExtension<IOrganizationServiceFactory>();
            IOrganizationService service = serviceFactory.CreateOrganizationService(workflowContext.UserId);

            try
            {
                tracingService.Trace("Workflow: CalculateDiscount started.");

                // Get the Contact record
                EntityReference contactRef = Contact.Get(context);
                tracingService.Trace($"workflow: entity refrence{contactRef.Name} and  {contactRef.Id}");
                if (contactRef == null)
                    throw new InvalidPluginExecutionException("Contact reference is missing.");

                // Retrieve the Contact with creditlimit field
                Entity contact = service.Retrieve("contact", contactRef.Id, new ColumnSet("creditlimit"));

                // Get creditlimit value (if null, default to 0)
                decimal creditLimit = contact.GetAttributeValue<Money>("creditlimit")?.Value ?? 0;
                tracingService.Trace($"Credit Limit: {creditLimit}");

                // Simple discount logic
                decimal discount;
                if (creditLimit < 10000)
                    discount = 5;
                else if (creditLimit < 50000)
                    discount = 10;
                else
                    discount = 15;

                // Return the discount as output
                Discount.Set(context, discount);

                tracingService.Trace($"Calculated Discount: {discount}%");
            }
            catch (Exception ex)
            {
                tracingService.Trace("Error in CalculateDiscount: " + ex.Message);
                throw;
            }
        }
    }
}
