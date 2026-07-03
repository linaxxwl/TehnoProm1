using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TehnoProm.Models
{
    public class Shipment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public Order Order { get; set; }

        public DateTime ShipmentDate { get; set; }

        public string InvoiceNumber { get; set; } = "";

        public string Responsible { get; set; } = "";
    }
}