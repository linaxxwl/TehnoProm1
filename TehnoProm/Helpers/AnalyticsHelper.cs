using System;
using System.Collections.Generic;
using System.Linq;
using TehnoProm.Models;

namespace TehnoProm.Helpers
{
    // Статусы, которые считаются "закрытыми" и не участвуют в расчете
    // срочности и загрузки оборудования.
    public static class OrderStatuses
    {
        public static readonly string[] ClosedStatuses =
        {
            "Отгружен",
            "Отменен"
        };

        public static bool IsActive(Order order)
        {
            return !ClosedStatuses.Contains(order.Status);
        }
    }



    // ===== СРОЧНОСТЬ ЗАКАЗА =====
    // Аналог "уровня активности" в фитнес-трекере, но для дедлайнов заказов.

    public enum UrgencyLevel
    {
        Closed,     // заказ закрыт (отгружен/отменен) — срочность не считается
        Overdue,    // просрочен
        Urgent,     // осталось 3 дня или меньше
        Soon,       // осталось от 4 до 7 дней
        Normal      // больше 7 дней в запасе
    }

    public class UrgencyInfo
    {
        public UrgencyLevel Level { get; set; }

        public string Text { get; set; } = "";

        public string ColorHex { get; set; } = "#666666";

        public int DaysLeft { get; set; }
    }

    public static class UrgencyHelper
    {
        public static UrgencyInfo Calculate(Order order)
        {
            if (!OrderStatuses.IsActive(order))
            {
                return new UrgencyInfo
                {
                    Level = UrgencyLevel.Closed,
                    Text = "—",
                    ColorHex = "#9AA5B1",
                    DaysLeft = 0
                };
            }

            int daysLeft =
                (int)Math.Ceiling(
                    (order.Deadline.Date - DateTime.Now.Date).TotalDays);

            if (daysLeft < 0)
            {
                return new UrgencyInfo
                {
                    Level = UrgencyLevel.Overdue,
                    Text = $"Просрочен на {Math.Abs(daysLeft)} дн.",
                    ColorHex = "#C62828",
                    DaysLeft = daysLeft
                };
            }

            if (daysLeft <= 3)
            {
                return new UrgencyInfo
                {
                    Level = UrgencyLevel.Urgent,
                    Text = daysLeft == 0
                        ? "Срочно: сегодня"
                        : $"Срочно: {daysLeft} дн.",
                    ColorHex = "#F58A07",
                    DaysLeft = daysLeft
                };
            }

            if (daysLeft <= 7)
            {
                return new UrgencyInfo
                {
                    Level = UrgencyLevel.Soon,
                    Text = $"Скоро: {daysLeft} дн.",
                    ColorHex = "#D4A017",
                    DaysLeft = daysLeft
                };
            }

            return new UrgencyInfo
            {
                Level = UrgencyLevel.Normal,
                Text = $"В норме: {daysLeft} дн.",
                ColorHex = "#2E7D32",
                DaysLeft = daysLeft
            };
        }
    }



    // ===== ЗАГРУЗКА ОБОРУДОВАНИЯ =====
    // Аналог "уровня активности" в фитнес-трекере, но для станков/оборудования:
    // считаем количество активных (незакрытых) заказов на единицу оборудования.

    public enum WorkloadLevel
    {
        Idle,       // нет активных заказов
        Low,        // 1 заказ
        Medium,     // 2-3 заказа
        High        // 4+ заказа
    }

    public class WorkloadInfo
    {
        public WorkloadLevel Level { get; set; }

        public string Text { get; set; } = "";

        public string ColorHex { get; set; } = "#666666";

        public int ActiveOrders { get; set; }
    }

    public static class WorkloadHelper
    {
        public static WorkloadInfo Calculate(int activeOrdersCount)
        {
            if (activeOrdersCount == 0)
            {
                return new WorkloadInfo
                {
                    Level = WorkloadLevel.Idle,
                    Text = "Простаивает",
                    ColorHex = "#9AA5B1",
                    ActiveOrders = activeOrdersCount
                };
            }

            if (activeOrdersCount == 1)
            {
                return new WorkloadInfo
                {
                    Level = WorkloadLevel.Low,
                    Text = "Низкая загрузка",
                    ColorHex = "#2E7D32",
                    ActiveOrders = activeOrdersCount
                };
            }

            if (activeOrdersCount <= 3)
            {
                return new WorkloadInfo
                {
                    Level = WorkloadLevel.Medium,
                    Text = "Средняя загрузка",
                    ColorHex = "#F58A07",
                    ActiveOrders = activeOrdersCount
                };
            }

            return new WorkloadInfo
            {
                Level = WorkloadLevel.High,
                Text = "Высокая загрузка",
                ColorHex = "#C62828",
                ActiveOrders = activeOrdersCount
            };
        }

        // Считает загрузку для каждой единицы оборудования на основе списка заказов
        public static Dictionary<int, WorkloadInfo> CalculateForEquipment(
            List<Equipment> equipment,
            List<Order> orders)
        {
            var result = new Dictionary<int, WorkloadInfo>();

            var activeOrders = orders.Where(OrderStatuses.IsActive).ToList();

            foreach (var eq in equipment)
            {
                int count = activeOrders.Count(o => o.EquipmentId == eq.Id);

                result[eq.Id] = Calculate(count);
            }

            return result;
        }
    }
}
