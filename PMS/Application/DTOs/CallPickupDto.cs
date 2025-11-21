using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CallPickupDto
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string ClientAccountCode { get; set; }
        public string PickupCityName { get; set; }
        public string PickupType { get; set; }
        public string CourierName { get; set; } // Mapped from CourierName + CourierId
        public string Address { get; set; }
        public string ShipmentType { get; set; } // "Heavy" or "Document"
        public string VehicleType { get; set; }
        public string StartTime { get; set; } // Formatted HH:mm
        public string EndTime { get; set; }   // Formatted HH:mm
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public string Reason { get; set; }
    }
}
