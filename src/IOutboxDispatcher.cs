using System.Threading.Tasks;

namespace OutboxService
{
    public interface IOutboxDispatcher
    {
        Task DispatchAsync(OutboxItem outboxItem);
    }
}