using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp22
{
    
public static class DataSeeder
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Khaled Mostafa", Email = "khaled@nationalbank.com", PhoneNumber = "01011111111", HireDate = new DateTime(2015, 3, 1) },
                new Manager { Id = 2, FullName = "Hany Salah", Email = "hany@nationalbank.com", PhoneNumber = "01022222222", HireDate = new DateTime(2018, 9, 15) }
            );

            modelBuilder.Entity<Branch>().HasData(
                new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "10 Tahrir Square, Cairo", PhoneNumber = "0225550001", ManagerId = 1 },
                new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "25 Corniche Road, Alexandria", PhoneNumber = "0345550002", ManagerId = 2 }
            );
        }
    }
}
