using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarConsumer.Domain.DTOS
{
    public class MessageModel
    {
        public MessageModel() { }
        public MessageModel(string content)
        {
            Content = content;
        }

        public int Id { get; set; }
        public string Content { get; set; }
    }
}
