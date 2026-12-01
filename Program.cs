using EFCore_start.Migrations;
using EFCore_start.Models;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace EFCore_start
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            using var db = new AppdbContext();



            var student = new Student
            {
                Name = "Ahmed",
                Age = 20,
                grade = 1,
                DepartmentID = 1,
                grades = new Grade
                {
                    programming = 90,
                    DataStructure = 80,
                    SoftWare = 70
                }
            };
            var validationContext = new ValidationContext(student);
            var Errors = new List<ValidationResult>();


            if (!Validator.TryValidateObject(student, validationContext, Errors,true))
            {
                foreach (var item in Errors)
                {
                    Console.WriteLine(item);
                }
            }
            else
            {
                db.Students.Add(student);
                db.SaveChanges();
            }

        }
    }
}
