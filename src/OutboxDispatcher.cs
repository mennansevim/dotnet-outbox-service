using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using OutboxService.Database;
using OutboxService.Exceptions;
using OutboxService.Messaging;
using OutboxService.Utils;
using OutboxService.Utils.Enums;

namespace OutboxService
{
    public class OutboxDispatcher : IOutboxDispatcher
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        private readonly IOutboxRepository _outboxRepository;
        private readonly IEnumerable<IMessageBrokerStrategy> _brokerStrategies;
        private readonly ILogger<OutboxDispatcher> _logger;

        public OutboxDispatcher(IDbConnectionFactory dbConnectionFactory, IOutboxRepository outboxRepository,
            IServiceProvider serviceProvider, ILogger<OutboxDispatcher> logger)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _outboxRepository = outboxRepository;
            _logger = logger;
            _brokerStrategies = serviceProvider.GetServices<IMessageBrokerStrategy>();
        }

        [Transaction]
        public async Task DispatchAsync(OutboxItem outboxItem)
        {
            using var dbConnection = _dbConnectionFactory.GetConnection();
            try
            {
                var messageBrokerStrategy =
                    _brokerStrategies.FirstOrDefault(x => x.BrokerType == (BrokerType) outboxItem.BrokerTypeId);

                if (messageBrokerStrategy == null)
                    throw new NotImplementedException($"Strategy not found BrokerTypeId : {outboxItem.BrokerTypeId}");

                await messageBrokerStrategy.PublishAsync(outboxItem);

                await _outboxRepository.UpdateAsDeliveredAsync(dbConnection, outboxItem);
            }
            catch (Exception ex)
            {
                if (ex is MessageBrokerDeliveryFailedException || ex is MessageBrokerUnavailableException)
                {
                    await HandleDeliveryException(dbConnection, outboxItem);
                    _logger.LogError($"MessageBrokerDeliveryFailedException or MessageBrokerUnavailableException occured, id: {outboxItem.Id}");
                    throw;
                }
 
                await HandleGenericException(dbConnection, outboxItem);
                throw;
            }
        }

        private async Task HandleDeliveryException(IDbConnection dbConnection, OutboxItem outboxItem)
        {
            if (outboxItem.IsDeliveryCountLessThan(OutboxConstants.RedeliveryMaxThresholdForBrokerErrors))
            {
                await _outboxRepository.ResetStatusAndIncrementCounterAsync(dbConnection, outboxItem);
                await Task.Delay(OutboxConstants.RedeliveryDelay);
            }
            else
            {
                await _outboxRepository.Cancel(dbConnection, outboxItem);
                _logger.LogError($"Cancel outbox item, id: {outboxItem.Id}");
            }
        }

        private async Task HandleGenericException(IDbConnection dbConnection, OutboxItem outboxItem)
        {
            if (outboxItem.IsDeliveryCountLessThan(OutboxConstants.RedeliveryMaxThreshold))
            {
                await _outboxRepository.ResetStatusAndIncrementCounterAsync(dbConnection, outboxItem);
            }
            else
            {
                await _outboxRepository.Cancel(dbConnection, outboxItem);
                _logger.LogError($"Cancel outbox item, id: {outboxItem.Id}");
            }
        }
    }
}