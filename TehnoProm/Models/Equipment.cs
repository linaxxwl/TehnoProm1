using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TehnoProm.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Type { get; set; } = "";

        public string Specifications { get; set; } = "";

        public ICollection<Order> Orders { get; set; } = new List<Order>();



        // ===== Загрузка оборудования (вычисляется на лету, в БД не хранится) =====
        // Требует, чтобы коллекция Orders была подгружена (db.Equipment.Include(x => x.Orders))

        [NotMapped]
        public int ActiveOrdersCount =>
            Orders.Count(Helpers.OrderStatuses.IsActive);

        [NotMapped]
        public string WorkloadText =>
            Helpers.WorkloadHelper.Calculate(ActiveOrdersCount).Text;

        [NotMapped]
        public string WorkloadColor =>
            Helpers.WorkloadHelper.Calculate(ActiveOrdersCount).ColorHex;
    }
}