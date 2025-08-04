using System;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using OutboxService.Exceptions;
using OutboxService.Utils.Enums;

namespace OutboxService.Messaging.Strategy
{
    public class StretchKafkaMessageBrokerStrategy : IMessageBrokerStrategy
    {
        private readonly IProducer<string, string> _producer;

        public StretchKafkaMessageBrokerStrategy(MessagingConfiguration configuration)
        {
            var stretchClusterConfiguration = configuration.GetStretchClusterConfiguration();
            
            
            var config = new ProducerConfig
            {
                BootstrapServers = stretchClusterConfiguration.Servers,
                Acks = Acks.Leader,
                SaslUsername = stretchClusterConfiguration.SaslUsername,
                SaslPassword = stretchClusterConfiguration.SaslPassword,
                SslCaLocation = stretchClusterConfiguration.SslCaLocation,
                SaslMechanism = SaslMechanism.ScramSha512,
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SslKeystorePassword = stretchClusterConfiguration.SslKeystorePassword,
                CompressionLevel = stretchClusterConfiguration.CompressionLevel,
                CompressionType = GetCompressionType(stretchClusterConfiguration.CompressionType),
                MessageMaxBytes = stretchClusterConfiguration.MessageMaxBytes
            };
            
            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        private CompressionType GetCompressionType(string type)
        {
            return (CompressionType)Enum.Parse(typeof(CompressionType), type);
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

        public BrokerType BrokerType { get; set; } = BrokerType.StretchKafka;

        public void Dispose()
        {
            _producer?.Dispose();
        }
    }
}