using System;
using System.Activities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Crm.Sdk;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Workflow;


namespace MyCustomWorkflow
{
    public class ModifyFirstName : CodeActivity
    {
        [Input("firstName")]
       
        public InArgument<string> firstname { get; set; }
        [Output("modifiedName")]
        public OutArgument<string> modifiedName { get; set; }
        protected override void Execute(CodeActivityContext context)
        {
            ITracingService tracingService=context.GetExtension<ITracingService>();
            IWorkflowContext workflowContext = context.GetExtension<IWorkflowContext>();
            IOrganizationServiceFactory serviceFactory = context.GetExtension<IOrganizationServiceFactory>();
            IOrganizationService service = serviceFactory.CreateOrganizationService(workflowContext.UserId);
            tracingService.Trace("the plugin has started");
            try
            {
                tracingService.Trace("you are inside the try block");
                string name = firstname.Get(context);
                tracingService.Trace("input name:" + name);
                string modified = name + "Raja";
                tracingService.Trace($"{modified} {modifiedName}");
                modifiedName.Set(context, modified);

            }
            catch (Exception ex)
            {
                tracingService.Trace("there is problem in modifiing the name of the contact entity");
                throw;
            }
        }
    }
}
