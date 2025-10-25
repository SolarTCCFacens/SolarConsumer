using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SolarConsumer.Application.Consumer;
using SolarConsumer.Domain.Interfaces;
using SolarConsumer.Infrastructure.Persistence;
using SolarConsumer.Domain;
using SolarConsumer.Application.Service;
using SolarConsumer.Domain.DTOS.Configuration;
namespace SolarConsumer;
class Program
{
    static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("Configuration/appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                // Configurações do Rabbit
                var rabbitConfig = context.Configuration.GetSection("RabbitMQ");
                services.Configure<RabbitOptions>(rabbitConfig);

                // Domain
                services.AddScoped<IMessageProcessingService, MessageProcessingService>();

                // Application
                services.AddHostedService<RabbitMqConsumer>(); // Inicia automaticamente

                // Logging
                services.AddLogging(logging =>
                {
                    logging.AddConsole();
                });
            })
            .Build();

        await host.RunAsync();
    }
}