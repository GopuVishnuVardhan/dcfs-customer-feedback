using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Crm.Sdk.Messages;

namespace DCFS.CustomerFeedback
{
    public class CustomerFeedbackPlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            var orgService = serviceFactory.CreateOrganizationService(context.UserId);

            if (!context.InputParameters.Contains("Target") || !(context.InputParameters["Target"] is Entity target)) return;

            if (target.Contains("statecode") && target.GetAttributeValue<OptionSetValue>("statecode").Value == 1) // Resolved
            {
                if (context.PreEntityImages.Contains("PreImage"))
                {
                    var preImage = context.PreEntityImages["PreImage"];
                    if (preImage.Contains("statecode") && preImage.GetAttributeValue<OptionSetValue>("statecode").Value == 1) return;
                }

                Entity email = new Entity("email");
                email["subject"] = $"DCFS Case Survey: Please share your feedback - Case #{target.Id}";
                email["description"] = $"Please complete this survey: https://forms.office.com/dcfs-survey?caseId={target.Id}";
                email["regardingobjectid"] = new EntityReference("incident", target.Id);
                Guid emailId = orgService.Create(email);

                orgService.Execute(new SendEmailRequest { EmailId = emailId, TrackingToken = "", IssueSend = true });

                Entity feedbackReq = new Entity("dcfs_feedbackrequest");
                feedbackReq["dcfs_incidentid"] = new EntityReference("incident", target.Id);
                feedbackReq["dcfs_surveyurl"] = $"https://forms.office.com/dcfs-survey?caseId={target.Id}";
                orgService.Create(feedbackReq);
            }
        }
    }
}
