using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TehnoProm.Data;
using TehnoProm.Models;

namespace TehnoProm.Pages
{
    public partial class EmployeesPage : Page
    {

        private readonly AppDbContext db = new();

        private ObservableCollection<Employee> employees;

        private Employee? selectedEmployee;

        private Employee employee;



        public EmployeesPage(Employee user)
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

            if (employee.Role != UserRole.Administrator)
            {

                btnAdd.Visibility =
                    Visibility.Collapsed;


                btnEdit.Visibility =
                    Visibility.Collapsed;

            }

        }





        private void LoadData()
        {

            employees =
                new ObservableCollection<Employee>(
                    db.Employees.ToList()
                );


            dgEmployees.ItemsSource = null;

            dgEmployees.ItemsSource = employees;

        }





        private UserRole GetRole()
        {

            string role =
                (cbRole.SelectedItem as ComboBoxItem)?
                .Content.ToString();



            return role switch
            {

                "Администратор" =>
                UserRole.Administrator,


                "Технолог" =>
                UserRole.Technologist,


                "Менеджер" =>
                UserRole.Manager,


                _ =>
                UserRole.Manager

            };

        }





        private void BtnAdd_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (string.IsNullOrWhiteSpace(tbName.Text)
                ||
               string.IsNullOrWhiteSpace(tbLogin.Text)
                ||
               string.IsNullOrWhiteSpace(tbPassword.Text))
            {

                MessageBox.Show(
                    "Заполните все поля");

                return;

            }




            Employee emp = new()
            {

                FullName =
                tbName.Text,


                Login =
                tbLogin.Text,


                Password =
                tbPassword.Text,


                Role =
                GetRole()

            };



            db.Employees.Add(emp);

            db.SaveChanges();



            MessageBox.Show(
                "Сотрудник добавлен");



            LoadData();

            Clear();

        }







        private void dgEmployees_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {

            selectedEmployee =
                dgEmployees.SelectedItem as Employee;



            if (selectedEmployee == null)
                return;



            tbName.Text =
                selectedEmployee.FullName;


            tbLogin.Text =
                selectedEmployee.Login;


            tbPassword.Text =
                selectedEmployee.Password;



            foreach (ComboBoxItem item in cbRole.Items)
            {

                if (item.Content.ToString()
                    ==
                   GetRoleName(selectedEmployee.Role))
                {

                    cbRole.SelectedItem = item;

                    break;

                }

            }

        }






        private string GetRoleName(UserRole role)
        {

            return role switch
            {

                UserRole.Administrator =>
                "Администратор",


                UserRole.Technologist =>
                "Технолог",


                UserRole.Manager =>
                "Менеджер",


                _ =>
                ""

            };

        }







        private void BtnEdit_Click(
            object sender,
            RoutedEventArgs e)
        {

            if (selectedEmployee == null)
            {

                MessageBox.Show(
                    "Выберите сотрудника");

                return;

            }




            selectedEmployee.FullName =
                tbName.Text;



            selectedEmployee.Login =
                tbLogin.Text;



            selectedEmployee.Password =
                tbPassword.Text;



            selectedEmployee.Role =
                GetRole();




            db.SaveChanges();



            MessageBox.Show(
                "Данные изменены");



            LoadData();

            Clear();


            selectedEmployee = null;

        }







        private void Delete_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (employee.Role != UserRole.Administrator)
            {

                MessageBox.Show(
                    "Нет прав на удаление");

                return;

            }




            if (((Button)sender).DataContext
                is Employee emp)
            {


                if (MessageBox.Show(
                    "Удалить сотрудника?",
                    "Удаление",
                    MessageBoxButton.YesNo)
                    == MessageBoxResult.Yes)
                {


                    db.Employees.Remove(emp);


                    db.SaveChanges();



                    MessageBox.Show(
                        "Сотрудник удален");



                    LoadData();

                }

            }

        }







        private void Search_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {

            if (employees == null)
                return;



            string text =
                tbSearch.Text.ToLower();



            dgEmployees.ItemsSource =
                employees.Where(x =>


                x.FullName.ToLower()
                .Contains(text)


                ||

                x.Login.ToLower()
                .Contains(text)


                ||

                x.Role.ToString()
                .ToLower()
                .Contains(text)


                )
                .ToList();

        }







        private void Clear()
        {

            tbName.Clear();

            tbLogin.Clear();

            tbPassword.Clear();

            cbRole.SelectedItem = null;

        }

    }
}