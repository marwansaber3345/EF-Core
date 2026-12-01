using EFCore_start.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_start
{
    public class AppdbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Connections.Constr);
        }
        public DbSet<Student>Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Grade> grades { get; set; }

        DbSet<Book> Books { get; set; }
        DbSet<StudentBook> StudentBooks { get; set; }


    }
}
