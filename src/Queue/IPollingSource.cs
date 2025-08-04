using System.Threading.Tasks;

namespace OutboxService.Queue
{
    public interface IPollingSource
    {
        Task<OutboxItem[]> GetNextAsync(int batchCount, int recoverAfterMilliseconds);
    }
}