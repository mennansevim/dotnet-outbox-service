using System.Threading;
using System.Threading.Tasks;

namespace OutboxService.Queue
{
    public interface IPollingQueue
    {
        Task<OutboxItem[]> DequeueAsync(CancellationToken cancellationToken);
    }
}