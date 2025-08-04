using System.Linq;
using Dapper;
using OutboxService.Database;
using OutboxService.Utils;

namespace OutboxService.Helper
{
    public class OutboxSqlHelper : IOutboxSqlHelper
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        private readonly string _tableName;

        public OutboxSqlHelper(IDbConnectionFactory dbConnectionFactory, IRepositoryConfiguration repositoryConfiguration)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _tableName = repositoryConfiguration.GetTableName();
        }

        public string GetOutBoxSqlPollingQuery(int batchCount)
        {
            var query =  @"
                DECLARE @Ids TABLE (Id bigint)
                        
                UPDATE TOP({0}) {1} SET
                    StatusId = 2, 
                    PickedDate = SYSUTCDATETIME()
                OUTPUT Inserted.Id INTO @Ids
                WHERE StatusId = 1" 
                         + GetOutBoxSelectQuery();

            return string.Format(query, batchCount, _tableName);
        }
        
        public string GetOutBoxSqlRecoveryPollingQuery(int batchCount, int recoverAfterMilliseconds)
        {
            var query =  @"
                DECLARE @Ids TABLE (Id bigint)
                        
                UPDATE TOP({0}) {1} SET
                    StatusId = 2, 
                    PickedDate = SYSUTCDATETIME()
                OUTPUT Inserted.Id INTO @Ids
                WHERE StatusId = 2 AND PickedDate < DATEADD(MS, -{2}, SYSUTCDATETIME())" 
                         + GetOutBoxSelectQuery();

            return string.Format(query, batchCount, _tableName , recoverAfterMilliseconds);
        }

        private string GetOutBoxSelectQuery()
        {
            return  @"
                        SELECT 
                            Id,
                            EventId,
                            Body, 
                            Exchange,
                            DeliveryCount" 
                    + GetIfBrokerTypeIdExist() + 
                      GetIfHeaderColumnExist() +
                    @"
                        FROM {1}
                        WHERE Id IN (SELECT Id FROM @Ids)";
        }

        private string GetIfBrokerTypeIdExist()
        {
            var brokerTypeIdColumnName = "BrokerTypeId";
            if (OutboxColumnInfo.IsBrokerTypeIdColumnExist == null)
            {
                lock (OutboxColumnInfo.BrokerTypeIdLock)
                {
                    if (OutboxColumnInfo.IsBrokerTypeIdColumnExist == null)
                    {
                        OutboxColumnInfo.IsBrokerTypeIdColumnExist = IsColumnExist(brokerTypeIdColumnName);
                    }
                }
            }
            return OutboxColumnInfo.IsBrokerTypeIdColumnExist.Value ? "," + brokerTypeIdColumnName : string.Empty;
        }
        
        private string GetIfHeaderColumnExist()
        {
            var headerColumnName = "Header";
            if (OutboxColumnInfo.IsHeaderColumnExist == null)
            {
                lock (OutboxColumnInfo.HeaderLock)
                {
                    if (OutboxColumnInfo.IsHeaderColumnExist == null)
                    {
                        OutboxColumnInfo.IsHeaderColumnExist = IsColumnExist(headerColumnName);
                    }
                }
            }
            return OutboxColumnInfo.IsHeaderColumnExist.Value ? $",{headerColumnName}" : string.Empty;
        }
        
        private bool IsColumnExist(string columnName)
        {
            var query = GetQueryOfColumnIfExist(columnName);
            using var connection = _dbConnectionFactory.GetConnection();
            var result = connection.Query(query);
            return result != null && result.Any();
        }

        private string GetQueryOfColumnIfExist(string columnName)
        {
            return $@"select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS 
                        where TABLE_SCHEMA + '.' + TABLE_NAME = '{_tableName.CleanSquareBrackets()}' 
                        and COLUMN_NAME = '{columnName}' ";
        }
    }       
}