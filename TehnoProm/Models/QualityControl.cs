using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TehnoProm.Models
{
    public class QualityControl
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public Order Order { get; set; }

        public DateTime ControlDate { get; set; }

        public string ControlType { get; set; } = "";

        public string Result { get; set; } = "";

        public string Signature { get; set; } = "";
    }
}