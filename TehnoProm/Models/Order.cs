using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TehnoProm.Models
{
    public class Order
    {
        public int Id { get; set; }


        public int ClientId { get; set; }

        public Client? Client { get; set; }



        public int EquipmentId { get; set; }

        public Equipment? Equipment { get; set; }



        public DateTime OrderDate { get; set; }


        public DateTime Deadline { get; set; }



        public string Status { get; set; } = "Новый";



        public string Description { get; set; } = "";



        // ===== Срочность заказа (вычисляется на лету, в БД не хранится) =====

        [NotMapped]
        public string UrgencyText =>
            Helpers.UrgencyHelper.Calculate(this).Text;

        [NotMapped]
        public string UrgencyColor =>
            Helpers.UrgencyHelper.Calculate(this).ColorHex;
    }
}