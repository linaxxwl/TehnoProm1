using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TehnoProm.Models
{
    public enum UserRole
    {
        Administrator,
        Technologist,
        Manager
    }

    public class Employee
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";

        public string Login { get; set; } = "";

        public string Password { get; set; } = "";

        public UserRole Role { get; set; }
    }
}