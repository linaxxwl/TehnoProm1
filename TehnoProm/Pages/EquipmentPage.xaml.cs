using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TehnoProm.Data;
using TehnoProm.Models;
using TehnoProm.Helpers;

namespace TehnoProm.Pages
{
    public partial class EquipmentPage : Page
    {

        private readonly AppDbContext db = new();

        private ObservableCollection<Equipment> equipmentList;

        private Equipment? selectedEquipment;

        private Employee user;



        public EquipmentPage(Employee employee)
        {
            InitializeComponent();

            user = employee;


            LoadEquipment();


            btnAdd.Click += BtnAdd_Click;

            btnEdit.Click += BtnEdit_Click;



            if (!PermissionHelper.CanEditEquipment(user))
            {

                btnAdd.Visibility =
                Visibility.Collapsed;


                btnEdit.Visibility =
                Visibility.Collapsed;

            }

        }





        private void LoadEquipment()
        {

            equipmentList =
            new ObservableCollection<Equipment>(
                db.Equipment
                .Include(x => x.Orders)
                .ToList()
            );



            dgEquipment.ItemsSource = null;

            dgEquipment.ItemsSource =
            equipmentList;



            if (!PermissionHelper.CanDeleteEquipment(user))
            {

                if (dgEquipment.Columns.Count > 0)
                {

                    dgEquipment.Columns
                    .Last()
                    .Visibility =
                    Visibility.Collapsed;

                }

            }

        }





        private void BtnAdd_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (!PermissionHelper.CanEditEquipment(user))
            {
                MessageBox.Show(
                "Нет прав");

                return;
            }



            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show(
                "Введите название оборудования");

                return;
            }



            if (cbType.SelectedItem == null)
            {
                MessageBox.Show(
                "Выберите тип оборудования");

                return;
            }



            Equipment equipment = new()
            {

                Name = tbName.Text,

                Type = (cbType.SelectedItem as ComboBoxItem)?.Content.ToString(),

                Specifications = tbSpec.Text

            };



            db.Equipment.Add(equipment);

            db.SaveChanges();



            MessageBox.Show(
            "Оборудование добавлено");



            LoadEquipment();

            ClearFields();

        }





        private void dgEquipment_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {


            selectedEquipment =
            dgEquipment.SelectedItem as Equipment;



            if (selectedEquipment != null)
            {

                tbName.Text =
                selectedEquipment.Name;


                cbType.SelectedItem = null;

                foreach (ComboBoxItem item in cbType.Items)
                {

                    if (item.Content.ToString()
                        ==
                        selectedEquipment.Type)
                    {

                        cbType.SelectedItem = item;

                        break;

                    }

                }


                tbSpec.Text =
                selectedEquipment.Specifications;

            }

        }





        private void BtnEdit_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (!PermissionHelper.CanEditEquipment(user))
            {
                MessageBox.Show(
                "Нет прав на изменение");

                return;
            }



            if (selectedEquipment == null)
            {
                MessageBox.Show(
                "Выберите оборудование");

                return;
            }



            if (cbType.SelectedItem == null)
            {
                MessageBox.Show(
                "Выберите тип оборудования");

                return;
            }



            selectedEquipment.Name =
            tbName.Text;


            selectedEquipment.Type =
            (cbType.SelectedItem as ComboBoxItem)?.Content.ToString();


            selectedEquipment.Specifications =
            tbSpec.Text;



            db.SaveChanges();



            MessageBox.Show(
            "Оборудование изменено");



            LoadEquipment();

            ClearFields();


            selectedEquipment = null;

        }





        private void Delete_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (!PermissionHelper.CanDeleteEquipment(user))
            {
                MessageBox.Show(
                "Нет прав на удаление");

                return;
            }



            if (((Button)sender).DataContext
                is Equipment equipment)
            {


                if (MessageBox.Show(
                "Удалить оборудование?",
                "Удаление",
                MessageBoxButton.YesNo)
                == MessageBoxResult.Yes)
                {


                    db.Equipment.Remove(equipment);


                    db.SaveChanges();



                    MessageBox.Show(
                    "Оборудование удалено");



                    LoadEquipment();

                }

            }

        }





        private void Search_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {

            if (equipmentList == null)
                return;



            string text =
            tbSearch.Text.ToLower();



            dgEquipment.ItemsSource =
            equipmentList.Where(x =>

            x.Name.ToLower()
            .Contains(text)

            ||

            x.Type.ToLower()
            .Contains(text)

            ).ToList();

        }





        private void ClearFields()
        {

            tbName.Clear();

            cbType.SelectedIndex = -1;

            tbSpec.Clear();

        }


    }
}