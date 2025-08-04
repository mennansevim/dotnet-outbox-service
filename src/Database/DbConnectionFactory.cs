using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using OutboxService.Exceptions;

namespace OutboxService.Database
{
    [ExcludeFromCodeCoverage]
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly IConfiguration _configuration;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        
        public IDbConnection GetConnection()
        {
            var connectionString = _configuration.GetValue<string>("ConnectionString");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new MissingConfigurationException("ConnectionString");
            }
                
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }
    }
}