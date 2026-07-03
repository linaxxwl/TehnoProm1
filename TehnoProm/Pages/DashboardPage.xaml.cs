using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TehnoProm.Data;
using TehnoProm.Helpers;
using TehnoProm.Models;

namespace TehnoProm.Pages
{

    public partial class DashboardPage : Page
    {

        private readonly AppDbContext db = new();

        private Employee employee;


        public DashboardPage(Employee user)
        {
            InitializeComponent();

            employee = user;

            LoadData();

        }



        private void LoadData()
        {


            tbOrders.Text =
            db.Orders.Count().ToString();



            tbNewOrders.Text =
            db.Orders
            .Count(x => x.Status == "Новый")
            .ToString();



            tbWorkOrders.Text =
            db.Orders
            .Count(x => x.Status == "В работе")
            .ToString();



            tbClients.Text =
            db.Clients.Count()
            .ToString();



            tbEquipment.Text =
            db.Equipment.Count()
            .ToString();



            // ===== Срочность заказов =====
            // Считаем заказы, которые просрочены или близки к сроку (<=3 дня)
            var activeOrdersForUrgency =
            db.Orders
            .Where(o => o.Status != "Отгружен" && o.Status != "Отменен")
            .ToList();

            int urgentCount =
            activeOrdersForUrgency
            .Count(o =>
            {
                var level = UrgencyHelper.Calculate(o).Level;
                return level == UrgencyLevel.Overdue ||
                       level == UrgencyLevel.Urgent;
            });

            tbUrgentOrders.Text = urgentCount.ToString();



            // ===== Загрузка оборудования =====
            // Считаем оборудование с высокой загрузкой (4+ активных заказа)
            var equipmentWithOrders =
            db.Equipment
            .Include(x => x.Orders)
            .ToList();

            int highWorkloadCount =
            equipmentWithOrders
            .Count(e =>
                WorkloadHelper
                .Calculate(e.ActiveOrdersCount)
                .Level == WorkloadLevel.High);

            tbHighWorkloadEquipment.Text = highWorkloadCount.ToString();





            dgOrders.ItemsSource =
            db.Orders
            .Include(x => x.Client)
            .Include(x => x.Equipment)
            .OrderByDescending(x => x.Id)
            .Take(10)
            .ToList();



        }


    }

}