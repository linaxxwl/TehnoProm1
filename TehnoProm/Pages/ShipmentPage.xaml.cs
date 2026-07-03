using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TehnoProm.Data;
using TehnoProm.Helpers;
using TehnoProm.Models;

namespace TehnoProm.Pages
{
    public partial class ShipmentPage : Page
    {

        private readonly AppDbContext db = new();

        private ObservableCollection<Shipment> shipments;

        private Shipment? selectedShipment;

        private Employee employee;


        public ShipmentPage(Employee user)
        {
            InitializeComponent();

            employee = user;

            LoadData();

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;

            SetPermissions();
        }



        private void SetPermissions()
        {
            // Добавление/редактирование — менеджер + админ
            if (!PermissionHelper.CanEditShipment(employee))
            {
                btnAdd.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
            }
        }



        private void LoadData()
        {

            cbOrder.ItemsSource =
                db.Orders
                .Include(x => x.Client)
                .Include(x => x.Equipment)
                .Select(x => new
                {
                    Id = x.Id,

                    Name =
                    "Заказ №" + x.Id +
                    " | " +
                    x.Client!.OrganizationName +
                    " | " +
                    x.Equipment!.Name

                })
                .ToList();



            shipments =
                new ObservableCollection<Shipment>(

                db.Shipments
                .Include(x => x.Order)
                .ThenInclude(x => x.Client)
                .Include(x => x.Order)
                .ThenInclude(x => x.Equipment)
                .ToList()

                );



            dgShipment.ItemsSource = null;

            dgShipment.ItemsSource = shipments;

        }




        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {

            if (cbOrder.SelectedValue == null)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }


            Shipment shipment = new()
            {

                OrderId = (int)cbOrder.SelectedValue,


                ShipmentDate =
                dpDate.SelectedDate ?? DateTime.Now,


                Responsible =
                tbResponsible.Text

            };


            db.Shipments.Add(shipment);

            // Сохраняем, чтобы получить сгенерированный базой данных Id,
            // на основе которого формируется гарантированно уникальный номер накладной
            db.SaveChanges();

            shipment.InvoiceNumber =
                $"ТП-{shipment.ShipmentDate:yyyy}-{shipment.Id:D5}";

            db.SaveChanges();


            MessageBox.Show(
                $"Отгрузка добавлена. Номер накладной: {shipment.InvoiceNumber}");


            LoadData();

            ClearFields();

        }





        private void dgShipment_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {

            selectedShipment =
                dgShipment.SelectedItem as Shipment;


            if (selectedShipment != null)
            {

                cbOrder.SelectedValue =
                    selectedShipment.OrderId;


                dpDate.SelectedDate =
                    selectedShipment.ShipmentDate;


                tbInvoice.Text =
                    selectedShipment.InvoiceNumber;


                tbResponsible.Text =
                    selectedShipment.Responsible;

            }

        }





        private void BtnEdit_Click(
            object sender,
            RoutedEventArgs e)
        {

            if (selectedShipment == null)
            {
                MessageBox.Show("Выберите отгрузку");
                return;
            }


            selectedShipment.OrderId =
                (int)cbOrder.SelectedValue;


            selectedShipment.ShipmentDate =
                dpDate.SelectedDate ?? DateTime.Now;


            // Номер накладной не редактируется вручную — он был присвоен
            // автоматически при создании отгрузки и остаётся неизменным


            selectedShipment.Responsible =
                tbResponsible.Text;


            db.SaveChanges();


            MessageBox.Show("Отгрузка изменена");


            LoadData();

            ClearFields();

            selectedShipment = null;

        }





        private void Delete_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!PermissionHelper.CanDeleteShipment(employee))
            {
                MessageBox.Show(
                    "У вас нет прав на удаление");

                return;
            }

            if (((Button)sender).DataContext is Shipment shipment)
            {


                if (MessageBox.Show(
                    "Удалить отгрузку?",
                    "Удаление",
                    MessageBoxButton.YesNo)
                    == MessageBoxResult.Yes)
                {

                    db.Shipments.Remove(shipment);

                    db.SaveChanges();


                    MessageBox.Show("Отгрузка удалена");


                    LoadData();

                }

            }

        }





        private void Search_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {

            if (shipments == null)
                return;


            string text =
                tbSearch.Text.ToLower();



            dgShipment.ItemsSource =
                shipments.Where(x =>

                x.InvoiceNumber
                .ToLower()
                .Contains(text)

                ||

                x.Responsible
                .ToLower()
                .Contains(text)

                ||

                x.OrderId
                .ToString()
                .Contains(text)

                ).ToList();

        }





        private void ClearFields()
        {

            cbOrder.SelectedItem = null;

            dpDate.SelectedDate = null;

            tbInvoice.Text = "Будет присвоен автоматически";

            tbResponsible.Clear();

        }

    }
}