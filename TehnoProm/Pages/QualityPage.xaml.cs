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
    public partial class QualityPage : Page
    {
        private readonly AppDbContext db = new();

        private ObservableCollection<QualityControl> qualityList;

        private QualityControl? selectedQuality;

        private Employee employee;


        public QualityPage(Employee user)
        {
            InitializeComponent();

            employee = user;

            LoadData();

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;

            SetPermissions();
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



            qualityList =
                new ObservableCollection<QualityControl>(

                db.QualityControls
                .Include(x => x.Order)
                .ThenInclude(x => x.Client)
                .Include(x => x.Order)
                .ThenInclude(x => x.Equipment)
                .ToList()

                );


            dgQuality.ItemsSource = null;
            dgQuality.ItemsSource = qualityList;
        }




        private void SetPermissions()
        {
            // Добавление и редактирование — только технолог и админ
            if (!PermissionHelper.CanEditQuality(employee))
            {
                btnAdd.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
            }

            // Удаление скрывается через DataGrid-строки при загрузке
        }





        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {

            if (cbOrder.SelectedValue == null)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }



            QualityControl qc = new()
            {

                OrderId =
                (int)cbOrder.SelectedValue,


                ControlDate =
                dpDate.SelectedDate ?? DateTime.Now,


                ControlType =
                (cbType.SelectedItem as ComboBoxItem)?
                .Content.ToString() ?? "",



                Result =
                (cbResult.SelectedItem as ComboBoxItem)?
                .Content.ToString() ?? "",



                Signature =
                tbSignature.Text

            };



            db.QualityControls.Add(qc);

            db.SaveChanges();



            MessageBox.Show(
                "Проверка добавлена");



            LoadData();

            ClearFields();

        }





        private void dgQuality_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {

            selectedQuality =
                dgQuality.SelectedItem as QualityControl;



            if (selectedQuality == null)
                return;



            cbOrder.SelectedValue =
                selectedQuality.OrderId;


            dpDate.SelectedDate =
                selectedQuality.ControlDate;



            foreach (ComboBoxItem item in cbType.Items)
            {
                if (item.Content.ToString() ==
                   selectedQuality.ControlType)
                {
                    cbType.SelectedItem = item;
                    break;
                }
            }




            foreach (ComboBoxItem item in cbResult.Items)
            {
                if (item.Content.ToString() ==
                   selectedQuality.Result)
                {
                    cbResult.SelectedItem = item;
                    break;
                }
            }



            tbSignature.Text =
                selectedQuality.Signature;

        }






        private void BtnEdit_Click(
            object sender,
            RoutedEventArgs e)
        {

            if (selectedQuality == null)
            {
                MessageBox.Show(
                    "Выберите запись");

                return;
            }



            selectedQuality.OrderId =
                (int)cbOrder.SelectedValue;



            selectedQuality.ControlDate =
                dpDate.SelectedDate ?? DateTime.Now;



            selectedQuality.ControlType =
                (cbType.SelectedItem as ComboBoxItem)?
                .Content.ToString() ?? "";



            selectedQuality.Result =
                (cbResult.SelectedItem as ComboBoxItem)?
                .Content.ToString() ?? "";



            selectedQuality.Signature =
                tbSignature.Text;



            db.SaveChanges();



            MessageBox.Show(
                "Изменения сохранены");



            LoadData();

            ClearFields();

            selectedQuality = null;

        }





        private void Delete_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (!PermissionHelper.CanDeleteQuality(employee))
            {
                MessageBox.Show(
                    "У вас нет прав на удаление");

                return;
            }



            if (((Button)sender).DataContext
                is QualityControl qc)
            {


                if (MessageBox.Show(
                    "Удалить запись?",
                    "Удаление",
                    MessageBoxButton.YesNo)
                    == MessageBoxResult.Yes)
                {


                    db.QualityControls.Remove(qc);

                    db.SaveChanges();



                    MessageBox.Show(
                        "Запись удалена");



                    LoadData();

                }

            }

        }





        private void Search_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {

            if (qualityList == null)
                return;



            string text =
                tbSearch.Text.ToLower();



            dgQuality.ItemsSource =
                qualityList.Where(x =>


                x.ControlType.ToLower()
                .Contains(text)


                ||

                x.Result.ToLower()
                .Contains(text)


                ||

                x.Signature.ToLower()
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

            cbType.SelectedItem = null;

            cbResult.SelectedItem = null;

            tbSignature.Clear();

        }

    }
}