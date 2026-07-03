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
using System.Windows.Shapes;
using System.Linq;
using TehnoProm.Data;
using TehnoProm.Models;

namespace TehnoProm.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AppDbContext db = new();

        public LoginWindow()
        {
            InitializeComponent();

            btnLogin.Click += BtnLogin_Click;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            Employee? employee = db.Employees.FirstOrDefault(x =>
                x.Login == tbLogin.Text &&
                x.Password == pbPassword.Password);

            if (employee == null)
            {
                MessageBox.Show("Неверный логин или пароль.");

                return;
            }

            MainWindow window = new(employee);

            window.Show();

            Close();
        }
    }
}