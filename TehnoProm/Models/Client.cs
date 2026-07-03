using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TehnoProm.Models
{
    public class Client
    {
        public int Id { get; set; }

        public string OrganizationName { get; set; } = "";

        public string ContactPerson { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Email { get; set; } = "";

        public string INN { get; set; } = "";

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
