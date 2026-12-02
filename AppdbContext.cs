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

        public DbSet<Book> Books { get; set; }
        public DbSet<StudentBook> StudentBooks { get; set; }
        public DbSet<clsAttendances> Attendances { get; set; }
        public DbSet<ClsInvoice> Invoices { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
             modelBuilder.Entity<StudentBook>()
                .HasKey(sb => new { sb.StudentId, sb.BookId });

            modelBuilder.Entity<Student>()
                .HasOne(s => s.grades)
                .WithOne(g => g.student)
                .HasForeignKey<Grade>(g => g.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure the relationship between Student and clsAttendances
            modelBuilder.Entity<ClsInvoice>()
                .Property(e => e.qty)
                .HasDefaultValue(1);

            modelBuilder.Entity<ClsInvoice>()
                .Property(e => e.UnitPrice)
                .HasDefaultValue(0.0m);

            modelBuilder.Entity<ClsInvoice>()
                .Property(x => x.InvoiceDate)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<ClsInvoice>()
                .Property(e => e.TotalAmount)
                .HasComputedColumnSql("[qty] * [UnitPrice]");




            // Changeing the default delete behavior for all relationships to Restrict
            foreach (var rel in modelBuilder.Model.GetEntityTypes().SelectMany(e=>e.GetForeignKeys()))
            {
                rel.DeleteBehavior = DeleteBehavior.Restrict;
            }

        }

    }
}
