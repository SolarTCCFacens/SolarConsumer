using Microsoft.Extensions.Logging;
using SolarConsumer.Domain.DTOS;
using SolarConsumer.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarConsumer.Application.Service
{
    public class MessageProcessingService : IMessageProcessingService
    {
        private readonly ILogger<MessageProcessingService> _logger;
        public MessageProcessingService(ILogger<MessageProcessingService> logger)
        {
            _logger = logger;
        }

        public Task ProcessAsync(MessageModel message)
        {
            _logger.LogInformation(
                $"Mensagem processada! ID: {message.Id}, Conteúdo: {message.Content}");

            // Aqui você poderia:
            // - Validar dados
            // - Transformar informações
            // - Acionar repositório ou serviço externo

            return Task.CompletedTask;
        }
    }
}
