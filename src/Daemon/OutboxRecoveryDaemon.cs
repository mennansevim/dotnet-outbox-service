using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using OutboxService.Queue;
using OutboxService.Utils;

namespace OutboxService.Daemon
{
    [ExcludeFromCodeCoverage]
    public class OutboxRecoveryDaemon : BaseOutboxDaemon
    {
        private readonly ILogger<OutboxRecoveryDaemon> _logger;

        public OutboxRecoveryDaemon(ILogger<OutboxRecoveryDaemon> logger, IOutboxDispatcher outboxDispatcher, ISqlRecoveryPollingSource pollingSource) 
            : base(logger, outboxDispatcher, new PollingQueue(pollingSource, OutboxConstants.RecoveryQueueWaitDuration))
        {
            _logger = logger;
        }
        
        protected override void OnStart()
        {
            _logger.LogDebug("Starting outbox recovery daemon");
        }
        
        protected override void OnStop()
        {
            _logger.LogDebug("Stopping outbox recovery daemon");
        }
    }
}