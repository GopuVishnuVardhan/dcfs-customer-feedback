using System;
using Microsoft.Xrm.Sdk;
using Moq;
using Xunit;
using DCFS.CustomerFeedback;

namespace DCFS.CustomerFeedback.Tests
{
    public class CustomerFeedbackPluginTests
    {
        [Fact]
        public void Execute_ShouldSendSurvey_WhenResolved()
        {
            var target = new Entity("incident", Guid.NewGuid());
            target["statecode"] = new OptionSetValue(1); // Resolved

            var serviceMock = new Mock<IOrganizationService>();
            var contextMock = new Mock<IPluginExecutionContext>();
            contextMock.Setup(c => c.InputParameters).Returns(new ParameterCollection { { "Target", target } });
            contextMock.Setup(c => c.PreEntityImages).Returns(new EntityImageCollection());

            var factoryMock = new Mock<IOrganizationServiceFactory>();
            factoryMock.Setup(f => f.CreateOrganizationService(It.IsAny<Guid?>())).Returns(serviceMock.Object);

            var serviceProviderMock = new Mock<IServiceProvider>();
            serviceProviderMock.Setup(s => s.GetService(typeof(IPluginExecutionContext))).Returns(contextMock.Object);
            serviceProviderMock.Setup(s => s.GetService(typeof(IOrganizationServiceFactory))).Returns(factoryMock.Object);

            var plugin = new CustomerFeedbackPlugin();
            plugin.Execute(serviceProviderMock.Object);

            serviceMock.Verify(s => s.Create(It.Is<Entity>(e => e.LogicalName == "email")), Times.Once);
            serviceMock.Verify(s => s.Create(It.Is<Entity>(e => e.LogicalName == "dcfs_feedbackrequest")), Times.Once);
        }
    }
}
