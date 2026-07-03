using System.Windows;
using TehnoProm.Helpers;
using TehnoProm.Models;
using TehnoProm.Pages;

namespace TehnoProm.Views
{
    public partial class MainWindow : Window
    {
        private Employee employee;

        public MainWindow(Employee user)
        {
            InitializeComponent();

            employee = user;

            tbUserRole.Text = GetRoleDisplayName(user.Role);


            btnEquipment.Click += btnEquipment_Click;
            btnClients.Click += btnClients_Click;
            btnOrders.Click += btnOrders_Click;
            btnQuality.Click += btnQuality_Click;
            btnShipment.Click += BtnShipment_Click;
            btnUsers.Click += BtnUsers_Click;
            btnDashboard.Click += BtnDashboard_Click;
            btnLogout.Click += BtnLogout_Click;


            SetPermissions();


            MainFrame.Navigate(new DashboardPage(employee));
        }



        private static string GetRoleDisplayName(UserRole role)
        {
            return role switch
            {
                UserRole.Administrator => "Администратор",
                UserRole.Technologist => "Технолог",
                UserRole.Manager => "Менеджер",
                _ => role.ToString()
            };
        }



        private void btnEquipment_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EquipmentPage(employee));
        }


        private void btnClients_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ClientsPage(employee));
        }


        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrdersPage(employee));
        }


        private void btnQuality_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new QualityPage(employee));
        }


        private void BtnShipment_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ShipmentPage(employee));
        }


        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EmployeesPage(employee));
        }


        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DashboardPage(employee));
        }



        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Выйти из аккаунта и вернуться к окну входа?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            LoginWindow login = new();
            login.Show();

            Close();
        }



        private void SetPermissions()
        {
            // Сотрудники — только админ
            if (!PermissionHelper.CanManageEmployees(employee))
            {
                btnUsers.Visibility = Visibility.Collapsed;
            }

            // Клиенты — менеджер + админ
            if (!PermissionHelper.CanViewClients(employee))
            {
                btnClients.Visibility = Visibility.Collapsed;
            }

            // Оборудование — технолог + админ
            if (!PermissionHelper.CanViewEquipment(employee))
            {
                btnEquipment.Visibility = Visibility.Collapsed;
            }

            // Контроль качества — технолог + админ
            if (!PermissionHelper.CanViewQuality(employee))
            {
                btnQuality.Visibility = Visibility.Collapsed;
            }

            // Отгрузки — менеджер + админ
            if (!PermissionHelper.CanViewShipment(employee))
            {
                btnShipment.Visibility = Visibility.Collapsed;
            }

            // Заказы — все роли видят (CanViewOrders = true для всех)
            // кнопка btnOrders всегда видима
        }
    }
}
