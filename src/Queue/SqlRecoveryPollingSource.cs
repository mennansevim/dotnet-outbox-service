using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using NewRelic.Api.Agent;
using OutboxService.Database;
using OutboxService.Helper;

namespace OutboxService.Queue
{
    [ExcludeFromCodeCoverage]
    public class SqlRecoveryPollingSource : ISqlRecoveryPollingSource
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        private readonly IOutboxSqlHelper _outboxSqlHelper;
        
        public SqlRecoveryPollingSource(IDbConnectionFactory dbConnectionFactory, IOutboxSqlHelper outboxSqlHelper)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _outboxSqlHelper = outboxSqlHelper;
        }

        [Trace]
        public async Task<OutboxItem[]> GetNextAsync(int batchCount, int recoverAfterMilliseconds)
        {
            using var connection = _dbConnectionFactory.GetConnection();
            var query = _outboxSqlHelper.GetOutBoxSqlRecoveryPollingQuery(batchCount, recoverAfterMilliseconds);
            var result = await connection.QueryAsync<OutboxItem>(query);
            return result.ToArray();
        }
    }
}