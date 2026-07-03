using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TehnoProm.Data;
using TehnoProm.Models;
using TehnoProm.Helpers;

namespace TehnoProm.Pages
{
    public partial class OrdersPage : Page
    {
        private readonly AppDbContext db = new();

        private ObservableCollection<Order> orders;

        private Order? selectedOrder;

        private Employee user;



        public OrdersPage(Employee employee)
        {
            InitializeComponent();

            user = employee;


            LoadData();


            btnAddOrder.Click += BtnAddOrder_Click;
            btnEditOrder.Click += BtnEditOrder_Click;


            if (!PermissionHelper.CanEditOrders(user))
            {
                borderOrderForm.Visibility = Visibility.Collapsed;
            }

        }



        private void LoadData()
        {

            cbClient.ItemsSource =
                db.Clients.ToList();


            cbEquipment.ItemsSource =
                db.Equipment.ToList();



            orders =
                new ObservableCollection<Order>(
                    db.Orders
                    .ToList()
                );



            dgOrders.ItemsSource = null;
            dgOrders.ItemsSource = orders;



            if (!PermissionHelper.CanDeleteOrders(user))
            {
                if (dgOrders.Columns.Count > 0)
                {
                    dgOrders.Columns
                    .Last()
                    .Visibility =
                    Visibility.Collapsed;
                }
            }

        }




        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {

            if (cbClient.SelectedItem == null ||
               cbEquipment.SelectedItem == null)
            {
                MessageBox.Show(
                "Выберите клиента и оборудование");

                return;
            }



            // Проверка: срок сдачи заказа не может быть раньше даты заказа
            DateTime newOrderDate =
                dpOrderDate.SelectedDate ?? DateTime.Now;

            DateTime newDeadline =
                dpDeadline.SelectedDate ?? DateTime.Now.AddDays(30);

            if (newDeadline < newOrderDate)
            {
                MessageBox.Show(
                "Срок сдачи не может быть раньше даты заказа");

                return;
            }



            Order order = new()
            {

                ClientId =
                ((Client)cbClient.SelectedItem).Id,


                EquipmentId =
                ((Equipment)cbEquipment.SelectedItem).Id,


                OrderDate =
                dpOrderDate.SelectedDate ??
                DateTime.Now,


                Deadline =
                dpDeadline.SelectedDate ??
                DateTime.Now.AddDays(30),


                Status =
                (cbStatus.SelectedItem as ComboBoxItem)?
                .Content.ToString() ?? "Новый",


                Description =
                tbDescription.Text

            };



            db.Orders.Add(order);

            db.SaveChanges();



            MessageBox.Show(
            "Заказ успешно создан");



            LoadData();

            ClearFields();

        }





        private void dgOrders_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {

            selectedOrder =
            dgOrders.SelectedItem as Order;


            // Форма редактирования скрыта для пользователей без прав —
            // заполнять ее не нужно
            if (!PermissionHelper.CanEditOrders(user))
                return;



            if (selectedOrder != null)
            {

                cbClient.SelectedValue =
                selectedOrder.ClientId;


                cbEquipment.SelectedValue =
                selectedOrder.EquipmentId;


                dpOrderDate.SelectedDate =
                selectedOrder.OrderDate;


                dpDeadline.SelectedDate =
                selectedOrder.Deadline;


                foreach (ComboBoxItem item in cbStatus.Items)
                {
                    if (item.Content.ToString() == selectedOrder.Status)
                    {
                        cbStatus.SelectedItem = item;
                        break;
                    }
                }


                tbDescription.Text =
                selectedOrder.Description;

            }

        }





        private void BtnEditOrder_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (!PermissionHelper.CanEditOrders(user))
            {
                MessageBox.Show(
                "Нет прав на изменение");

                return;
            }



            if (selectedOrder == null)
            {
                MessageBox.Show(
                "Выберите заказ");

                return;
            }



            DateTime editOrderDate =
            dpOrderDate.SelectedDate ??
            selectedOrder.OrderDate;

            DateTime editDeadline =
            dpDeadline.SelectedDate ??
            DateTime.Now.AddDays(30);

            if (editDeadline < editOrderDate)
            {
                MessageBox.Show(
                "Срок сдачи не может быть раньше даты заказа");

                return;
            }



            selectedOrder.ClientId =
            ((Client)cbClient.SelectedItem).Id;



            selectedOrder.EquipmentId =
            ((Equipment)cbEquipment.SelectedItem).Id;



            selectedOrder.OrderDate =
            editOrderDate;



            selectedOrder.Deadline =
            editDeadline;



            selectedOrder.Status =
            (cbStatus.SelectedItem as ComboBoxItem)?
            .Content.ToString() ?? selectedOrder.Status;



            selectedOrder.Description =
            tbDescription.Text;



            db.SaveChanges();



            MessageBox.Show(
            "Заказ изменен");



            LoadData();

            ClearFields();


            selectedOrder = null;

        }





        private void DeleteOrder_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (!PermissionHelper.CanDeleteOrders(user))
            {
                MessageBox.Show(
                "Нет прав на удаление");

                return;
            }




            if (((Button)sender).DataContext
                is Order order)
            {


                if (MessageBox.Show(
                "Удалить заказ?",
                "Удаление",
                MessageBoxButton.YesNo)
                == MessageBoxResult.Yes)
                {


                    db.Orders.Remove(order);


                    db.SaveChanges();



                    MessageBox.Show(
                    "Заказ удален");



                    LoadData();

                }

            }

        }





        private void Search_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {


            if (orders == null)
                return;



            string text =
            tbSearch.Text.ToLower();



            dgOrders.ItemsSource =
            orders.Where(x =>

            x.Status
            .ToLower()
            .Contains(text)

            ||

            x.Description
            .ToLower()
            .Contains(text)

            ).ToList();

        }





        private void ClearFields()
        {

            cbClient.SelectedItem = null;

            cbEquipment.SelectedItem = null;

            dpOrderDate.SelectedDate = null;

            dpDeadline.SelectedDate = null;

            cbStatus.SelectedItem = null;

            tbDescription.Clear();

        }

    }
}