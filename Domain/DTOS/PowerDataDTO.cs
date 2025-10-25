using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarConsumer.Domain.DTOS
{
    public class PowerDataDTO
    {
        public PowerDataDTO() { }

        public double Voltage { get; set; }
        public double Current { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
