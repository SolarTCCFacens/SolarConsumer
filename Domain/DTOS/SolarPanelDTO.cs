using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarConsumer.Domain.DTOS
{
    public class SolarPanelDTO
    {
        public SolarPanelDTO() { }

        public string SerialNumber { get; set; }
        public string PanelName { get; set; }
        public PowerDataDTO PowerData { get; set; } = new PowerDataDTO();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
