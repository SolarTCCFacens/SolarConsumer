using SolarConsumer.Domain.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarConsumer.Domain.Interfaces
{
    public interface IMessageProcessingService
    {
        public Task ProcessAsync(MessageModel message);
    }
}
