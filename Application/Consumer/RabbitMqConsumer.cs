using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SolarConsumer.Domain.DTOS;
using SolarConsumer.Domain.DTOS.Configuration;
using SolarConsumer.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SolarConsumer.Application.Consumer
{
    public class RabbitMqConsumer : BackgroundService, IMessageConsumer
    {
        private readonly ILogger<RabbitMqConsumer> _logger;
        private readonly IMessageProcessingService _processingService;
        private readonly RabbitOptions _options;
        private IConnection _connection;
        private IChannel _channel;

        public RabbitMqConsumer(
            ILogger<RabbitMqConsumer> logger,
            IMessageProcessingService processingService,
            IOptions<RabbitOptions> options)
        {
            _logger = logger;
            _processingService = processingService;
            _options = options.Value;
        }

        private async Task InitializeRabbitMqAsync()
        {
            var factory = new ConnectionFactory
            {
                HostName = _options.Host,
                UserName = _options.User,
                Password = _options.Password
            };

            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();

            await _channel.QueueDeclareAsync(
                queue: _options.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            _logger.LogInformation($"Conectado no RabbitMQ. Fila: {_options.QueueName}");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await InitializeRabbitMqAsync();
            _logger.LogInformation("Consumer iniciado e aguardando mensagens...");

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                try
                {
                    var body = eventArgs.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);

                    _logger.LogInformation($"Mensagem recebida: {json}");

                    var message = new MessageModel(json);

                    if (message != null)
                        await _processingService.ProcessAsync(message);
                    else
                        _logger.LogWarning("Mensagem recebida inválida!");

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem!");
                }
            };

            await _channel.BasicConsumeAsync(
                queue: _options.QueueName,
                autoAck: true,
                consumer: consumer);
        }

        public override void Dispose()
        {
            _channel?.CloseAsync();
            _connection?.CloseAsync();
            base.Dispose();
        }
    }
}
