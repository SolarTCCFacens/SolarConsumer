using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarConsumer.Domain.DTOS.Configuration
{
    public class RabbitOptions
    {
        public RabbitOptions() { }
        public string Host {  get; set; }
        public string QueueName { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
    }
}
