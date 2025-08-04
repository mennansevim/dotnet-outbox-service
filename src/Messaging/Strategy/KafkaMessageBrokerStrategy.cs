using System;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using OutboxService.Exceptions;
using OutboxService.Utils.Enums;

namespace OutboxService.Messaging.Strategy
{
    public class KafkaMessageBrokerStrategy : IMessageBrokerStrategy
    {
        private readonly IProducer<string, string> _producer;

        public KafkaMessageBrokerStrategy(MessagingConfiguration configuration)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = configuration.GetConfluentBrokers(),
                Acks = Acks.Leader,
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        public async Task PublishAsync(IMessage message)
        {
            try
            {
                var kafkaMessage = KafkaMessageFactory.Create(message);
                var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(60));
                var cancellationToken = cancellationTokenSource.Token;
                await _producer.ProduceAsync(message.Exchange, kafkaMessage, cancellationToken);
            }
            catch (ProduceException<string, string> e)
            {
                throw new MessageBrokerUnavailableException(
                    $"Message produce failed. Error Message: {e.Message} --> Topic: {message.Exchange}", e);
            }
            catch (Exception e)
            {
                throw new MessageBrokerDeliveryFailedException(
                    $"Message delivery failed. Error Message: {e.Message} --> Topic: {message.Exchange}", e);
            }
        }

        public BrokerType BrokerType { get; set; } = BrokerType.Kafka;

        public void Dispose()
        {
            _producer?.Dispose();
        }
    }
}