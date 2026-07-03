using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using TehnoProm.Data;
using TehnoProm.Models;
using TehnoProm.Helpers;

namespace TehnoProm.Pages
{
    public partial class ClientsPage : Page
    {
        private readonly AppDbContext db = new();

        private ObservableCollection<Client> clients;

        private Client? selectedClient;

        private Employee user;


        public ClientsPage(Employee employee)
        {
            InitializeComponent();

            user = employee;

            LoadClients();


            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;



            if (!PermissionHelper.CanEditClients(user))
            {
                btnAdd.Visibility =
                    Visibility.Collapsed;


                btnEdit.Visibility =
                    Visibility.Collapsed;
            }


        }



        private void LoadClients()
        {

            clients =
                new ObservableCollection<Client>(
                    db.Clients.ToList()
                );


            dgClients.ItemsSource = null;

            dgClients.ItemsSource = clients;



            if (!PermissionHelper.CanDeleteClients(user))
            {

                if (dgClients.Columns.Count > 0)
                {
                    dgClients.Columns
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

            if (!PermissionHelper.CanEditClients(user))
            {
                MessageBox.Show(
                "Нет прав на добавление");

                return;
            }



            if (!ValidateClientForm())
            {
                return;
            }



            Client client = new()
            {

                OrganizationName =
                tbOrganization.Text,


                ContactPerson =
                tbContact.Text,


                Phone =
                tbPhone.Text,


                Email =
                tbEmail.Text,


                INN =
                tbINN.Text

            };



            db.Clients.Add(client);

            db.SaveChanges();



            MessageBox.Show(
            "Клиент успешно добавлен");



            LoadClients();

            ClearFields();

        }





        private void dgClients_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {

            selectedClient =
            dgClients.SelectedItem as Client;



            if (selectedClient != null)
            {

                tbOrganization.Text =
                selectedClient.OrganizationName;


                tbContact.Text =
                selectedClient.ContactPerson;


                tbPhone.Text =
                selectedClient.Phone;


                tbEmail.Text =
                selectedClient.Email;


                tbINN.Text =
                selectedClient.INN;

            }

        }





        private void BtnEdit_Click(
            object sender,
            RoutedEventArgs e)
        {

            if (!PermissionHelper.CanEditClients(user))
            {
                MessageBox.Show(
                "Нет прав на изменение");

                return;
            }



            if (selectedClient == null)
            {
                MessageBox.Show(
                "Выберите клиента");

                return;
            }



            if (!ValidateClientForm())
            {
                return;
            }



            selectedClient.OrganizationName =
            tbOrganization.Text;


            selectedClient.ContactPerson =
            tbContact.Text;


            selectedClient.Phone =
            tbPhone.Text;


            selectedClient.Email =
            tbEmail.Text;


            selectedClient.INN =
            tbINN.Text;



            db.SaveChanges();



            MessageBox.Show(
            "Данные клиента изменены");



            LoadClients();

            ClearFields();


            selectedClient = null;

        }





        private void Delete_Click(
            object sender,
            RoutedEventArgs e)
        {


            if (!PermissionHelper.CanDeleteClients(user))
            {
                MessageBox.Show(
                "Нет прав на удаление");

                return;
            }



            if (((Button)sender).DataContext
                is Client client)
            {


                if (MessageBox.Show(
                "Удалить клиента?",
                "Удаление",
                MessageBoxButton.YesNo)
                == MessageBoxResult.Yes)
                {


                    db.Clients.Remove(client);


                    db.SaveChanges();



                    MessageBox.Show(
                    "Клиент удален");



                    LoadClients();

                }

            }

        }





        private void Search_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {

            if (clients == null)
                return;



            string text =
            tbSearch.Text.ToLower();



            dgClients.ItemsSource =
            clients.Where(x =>

            x.OrganizationName
            .ToLower()
            .Contains(text)


            ||

            x.INN
            .ToLower()
            .Contains(text)


            ).ToList();

        }





        private void ClearFields()
        {

            tbOrganization.Clear();

            tbContact.Clear();

            tbPhone.Clear();

            tbEmail.Clear();

            tbINN.Clear();

        }




        // Общая проверка полей формы клиента.
        // Возвращает true, если все данные корректны,
        // иначе показывает сообщение об ошибке и возвращает false.
        private bool ValidateClientForm()
        {

            // Проверка 1: название организации не может быть пустым
            if (string.IsNullOrWhiteSpace(tbOrganization.Text))
            {
                MessageBox.Show(
                "Введите название организации");

                return false;
            }



            // Проверка 2: email, если указан, должен быть в корректном формате
            if (!string.IsNullOrWhiteSpace(tbEmail.Text) &&
                !Regex.IsMatch(
                    tbEmail.Text.Trim(),
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show(
                "Некорректный формат email");

                return false;
            }



            // Проверка 3: ИНН, если указан, должен состоять только из цифр
            // и иметь длину 10 (юр. лицо) или 12 (ИП) символов
            if (!string.IsNullOrWhiteSpace(tbINN.Text))
            {
                string inn = tbINN.Text.Trim();

                bool isDigitsOnly = Regex.IsMatch(inn, @"^\d+$");

                if (!isDigitsOnly ||
                    (inn.Length != 10 && inn.Length != 12))
                {
                    MessageBox.Show(
                    "ИНН должен содержать только цифры (10 или 12 символов)");

                    return false;
                }



                // Проверка на дублирование ИНН у другого клиента
                bool innExists = db.Clients.Any(c =>
                    c.INN == inn &&
                    (selectedClient == null || c.Id != selectedClient.Id));

                if (innExists)
                {
                    MessageBox.Show(
                    "Клиент с таким ИНН уже существует");

                    return false;
                }
            }



            return true;

        }

    }
}