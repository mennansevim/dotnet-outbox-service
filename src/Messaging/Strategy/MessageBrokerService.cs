using System.Threading.Tasks;

namespace OutboxService.Messaging.Strategy
{
    public class MessageBrokerService
    {
        private readonly IMessageBrokerStrategy _messageBrokerStrategy;

        public MessageBrokerService(IMessageBrokerStrategy messageBrokerStrategy)
        {
            _messageBrokerStrategy = messageBrokerStrategy;
        }

        public async Task PublishAsync(IMessage message)
        {
            await _messageBrokerStrategy.PublishAsync(message);
        }
    }
}