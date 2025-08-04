using FluentAssertions;
using NUnit.Framework;
using OutboxService.Messaging;
using OutboxService.Tests.Utils;

namespace OutboxService.Tests.Messaging
{
    public class MessagingConfigurationTests
    {
        private FakeConfiguration _fakeConfiguration;
        private MessagingConfiguration _messagingConfiguration;

        [SetUp]
        public void Setup()
        {
            _fakeConfiguration = new FakeConfiguration();
            _messagingConfiguration = new MessagingConfiguration(_fakeConfiguration);
        }

        [Test]
        public void Ctor_TrueStory()
        {
            //Arrange & Act
            var connectionUri = _messagingConfiguration.GetRabbitConnectionUri();

            //Assert
            connectionUri.Should().Be("amqp://user:password@localhost:5672/");
        }
    }
}