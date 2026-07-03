using TehnoProm.Models;

namespace TehnoProm.Helpers
{
    // Обертка для отображения заказа в таблице вместе с рассчитанной срочностью.
    // Не сохраняется в БД, используется только для UI.
    public class OrderDisplayRow
    {
        public Order Order { get; set; } = null!;

        public UrgencyInfo Urgency { get; set; } = null!;

        public int Id => Order.Id;

        public string ClientName => Order.Client?.OrganizationName ?? "";

        public string EquipmentName => Order.Equipment?.Name ?? "";

        public System.DateTime OrderDate => Order.OrderDate;

        public System.DateTime Deadline => Order.Deadline;

        public string Status => Order.Status;

        public string Description => Order.Description;

        public string UrgencyText => Urgency.Text;
    }



    // Обертка для отображения оборудования в таблице вместе с загрузкой.
    public class EquipmentDisplayRow
    {
        public Equipment Equipment { get; set; } = null!;

        public WorkloadInfo Workload { get; set; } = null!;

        public int Id => Equipment.Id;

        public string Name => Equipment.Name;

        public string Type => Equipment.Type;

        public string Specifications => Equipment.Specifications;

        public string WorkloadText => Workload.Text;

        public int ActiveOrders => Workload.ActiveOrders;
    }
}
