using TehnoProm.Models;

namespace TehnoProm.Helpers
{
    public static class PermissionHelper
    {
        public static bool IsAdmin(Employee user)
        {
            return user.Role == UserRole.Administrator;
        }



        // ===== КЛИЕНТЫ =====

        public static bool CanViewClients(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Manager;
        }

        public static bool CanEditClients(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Manager;
        }

        public static bool CanDeleteClients(Employee user)
        {
            return user.Role == UserRole.Administrator;
        }



        // ===== ЗАКАЗЫ =====
        // Технолог: только просмотр. Менеджер: просмотр + добавление/редактирование. Админ: всё.

        public static bool CanViewOrders(Employee user)
        {
            return true; // все роли видят заказы
        }

        public static bool CanEditOrders(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Manager;
            // Технолог НЕ может добавлять/редактировать
        }

        public static bool CanDeleteOrders(Employee user)
        {
            return user.Role == UserRole.Administrator;
            // Только админ удаляет
        }



        // ===== ОБОРУДОВАНИЕ =====
        // Технолог: просмотр + добавление/редактирование. Удаление — только админ.

        public static bool CanViewEquipment(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Technologist;
        }

        public static bool CanEditEquipment(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Technologist;
        }

        public static bool CanDeleteEquipment(Employee user)
        {
            return user.Role == UserRole.Administrator;
            // Технолог НЕ может удалять
        }



        // ===== КОНТРОЛЬ КАЧЕСТВА =====
        // Технолог: просмотр + добавление/редактирование. Удаление — только админ.

        public static bool CanViewQuality(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Technologist;
        }

        public static bool CanEditQuality(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Technologist;
        }

        public static bool CanDeleteQuality(Employee user)
        {
            return user.Role == UserRole.Administrator;
            // Технолог НЕ может удалять
        }



        // ===== ОТГРУЗКИ =====
        // Менеджер: просмотр + добавление/редактирование. Удаление — только админ.

        public static bool CanViewShipment(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Manager;
        }

        public static bool CanEditShipment(Employee user)
        {
            return user.Role == UserRole.Administrator ||
                   user.Role == UserRole.Manager;
        }

        public static bool CanDeleteShipment(Employee user)
        {
            return user.Role == UserRole.Administrator;
            // Менеджер НЕ может удалять
        }



        // ===== СОТРУДНИКИ =====

        public static bool CanManageEmployees(Employee user)
        {
            return user.Role == UserRole.Administrator;
        }
    }
}
