using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TehnoProm.Models;

namespace TehnoProm.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Equipment> Equipment => Set<Equipment>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<QualityControl> QualityControls => Set<QualityControl>();
        public DbSet<Shipment> Shipments => Set<Shipment>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;
                Database=TehnoPromDB;
                Trusted_Connection=True;
                TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>()
    .HasOne(x => x.Client)
    .WithMany(x => x.Orders)
    .HasForeignKey(x => x.ClientId);


            modelBuilder.Entity<Order>()
                .HasOne(x => x.Equipment)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.EquipmentId);

            modelBuilder.Entity<Employee>().HasData(

                new Employee
                {
                    Id = 1,
                    FullName = "Администратор",
                    Login = "admin",
                    Password = "admin",
                    Role = UserRole.Administrator
                },

                new Employee
                {
                    Id = 2,
                    FullName = "Технолог",
                    Login = "tech",
                    Password = "123",
                    Role = UserRole.Technologist
                },

                new Employee
                {
                    Id = 3,
                    FullName = "Менеджер",
                    Login = "manager",
                    Password = "123",
                    Role = UserRole.Manager
                }


            );
        }
    }
}