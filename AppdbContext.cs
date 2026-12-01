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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
             modelBuilder.Entity<StudentBook>()
                .HasKey(sb => new { sb.StudentId, sb.BookId });

            modelBuilder.Entity<Student>()
                .HasOne(s => s.grades)
                .WithOne(g => g.student)
                .HasForeignKey<Grade>(g => g.StudentId)
                .OnDelete(DeleteBehavior.Restrict);


            // Changeing the default delete behavior for all relationships to Restrict
            foreach (var rel in modelBuilder.Model.GetEntityTypes().SelectMany(e=>e.GetForeignKeys()))
            {
                rel.DeleteBehavior = DeleteBehavior.Restrict;
            }

        }

    }
}
