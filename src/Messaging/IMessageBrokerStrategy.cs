using System;
using System.Threading.Tasks;
using OutboxService.Utils.Enums;

namespace OutboxService.Messaging
{
    public interface IMessageBrokerStrategy : IDisposable
    {
        Task PublishAsync(IMessage message);
        public BrokerType BrokerType { get; set; }
    }
}