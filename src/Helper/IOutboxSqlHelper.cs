namespace OutboxService.Helper
{
    public interface IOutboxSqlHelper
    {
        string GetOutBoxSqlPollingQuery(int batchCount);
        string GetOutBoxSqlRecoveryPollingQuery(int batchCount, int recoverAfterMilliseconds);
    }
}