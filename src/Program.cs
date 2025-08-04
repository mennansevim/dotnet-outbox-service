using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OutboxService.Daemon;
using OutboxService.Database;
using OutboxService.Helper;
using OutboxService.Messaging;
using OutboxService.Messaging.Strategy;
using OutboxService.Queue;

namespace OutboxService
{
    [ExcludeFromCodeCoverage]
    public static class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        private static IHostBuilder CreateHostBuilder(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                  .ConfigureAppConfiguration(
                        (_, builder) =>
                        {
                            //builder.AddJsonFile("configs/config.json", true, true);
                            //.AddJsonFile("configs/secret.json", false, true);
                        })
                  .ConfigureServices((hostContext, services) =>
                {
                    services.AddHostedService<HealthCheckDaemon>();
                    services.AddHostedService<OutboxDaemon>();
                    services.AddHostedService<OutboxRecoveryDaemon>();
                    
                    services.AddTransient<IDbConnectionFactory, DbConnectionFactory>();
                    services.AddTransient<IOutboxRepository, OutboxRepository>();
                    services.AddTransient<ISqlPollingSource, SqlPollingSource>();
                    services.AddTransient<ISqlRecoveryPollingSource, SqlRecoveryPollingSource>();
                    services.AddTransient<IOutboxDispatcher, OutboxDispatcher>();
                    
                    services.AddSingleton<IMessageBrokerStrategy, MassTransitMessageBrokerStrategy>();
                    services.AddSingleton<IMessageBrokerStrategy, KafkaMessageBrokerStrategy>();
                    services.AddSingleton<IMessageBrokerStrategy, StretchKafkaMessageBrokerStrategy>();
                    services.AddSingleton<MessagingConfiguration>();
                    services.AddSingleton<IRepositoryConfiguration, RepositoryConfiguration>();
                    services.AddSingleton<IOutboxSqlHelper, OutboxSqlHelper>();
                });
        }
    }
}