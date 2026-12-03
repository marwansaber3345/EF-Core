using EFCore_start;
using EFCore_start.Migrations;
using EFCore_start.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CRUD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new AppdbContext();

            Create(db);

            Read(db);

            Update(db);

            Delete(db);

            //Reading related data using :
            EagerLoading(db);

            Explicit(db);


        }

        private static void Explicit(AppdbContext db)
        {
            // Explicit Loading: Explicit loading is useful when you want to load related data on-demand, rather than loading it upfront. It allows you to retrieve related entities only when they are needed, which can help reduce memory usage and improve performance, especially when dealing with large datasets. Explicit loading is often used in scenarios where you have a large number of related entities, and you want to avoid loading them all at once.

            var student = db.Students.AsQueryable().FirstOrDefault(s => s.Id == 1);

            if (student != null)
            {
                db.Entry(student).Reference(s => s.grades).Load();
                db.Entry(student).Reference(s => s.department).Load();

                Console.WriteLine($"Student Name: {student.Name}, Programming Grade: {student.grades.programming}, Department: {student.department.name}");
               
                db.Entry(student).Collection(s => s.StudentBooks).Load();
              
                if(student.StudentBooks != null && student.StudentBooks.Any())
                {
                    Console.WriteLine("Student Books:");
                    foreach (var Book in student.StudentBooks)
                    {
                        db.Entry(Book).Reference(sb => sb.book).Load();
                        Console.WriteLine($"==> Book: {Book.book.name}");
                    }
                }
                else
                {
                    Console.WriteLine("No books found for the student.");
                }
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        private static void EagerLoading(AppdbContext db)
        {
            // When to use Eager Loading: Eager loading is beneficial when you know in advance that you will need related data for your entities. It allows you to retrieve all the necessary data in a single query, reducing the number of round trips to the database and improving performance. Eager loading is particularly useful when you have a one-to-many or many-to-many relationship and want to avoid the N+1 query problem. 
            // Many to Many Rela may need to use thenInclude method to load related data for many-to-many relationships. In such cases, you can use the Include method to specify the navigation properties that should be loaded along with the main entity. This allows you to retrieve the related data in a single query, avoiding additional queries for each related entity.
            var Studdents = db.Students
                .Include(s => s.grades)
                .Include(s => s.department)
                .Where(s => s.grades.programming > 80);

            if (Studdents.Any())
            {
                foreach (var student in Studdents)
                {
                    Console.WriteLine($"Student Name: {student.Name}, Programming Grade: {student.grades.programming}, Department: {student.department.name}");
                }
            }
            else
            {
                Console.WriteLine("No students found with programming grade greater than 80.");
            }
        }

        private static void Delete(AppdbContext db)
        {
            // Restric delete will throw an exception cause there are related records in the student table for the department being deleted.
            var department = db.Departments.AsNoTracking().FirstOrDefault(d => d.id == 1);
            if (department != null)
            {
                db.Departments.Remove(department);
                db.SaveChanges();
                Console.WriteLine($"Department with ID {department.id} has been deleted.");
            }
            else
            {
                Console.WriteLine("Department not found.");
            }
        }

        private static void Update(AppdbContext db)
        {
            var Grade = db.grades.Where(x => x.StudentId == 2).FirstOrDefault();

            if (Grade != null)
            {
                Grade.DataStructure = 87;
                db.SaveChanges();   
            }
            else
            {
                Console.WriteLine("No grade found for the student.");
            }
        }

        private static void Read(AppdbContext db)
        {
            // Using AsNoTracking to improve performance when reading data that won't be modified
            var Department = db.Departments.AsNoTracking().FirstOrDefault();

            if (Department != null)
            {
                Console.WriteLine($"Department ID: {Department.id}, Name: {Department.name}");
            }
            else
            {
                Console.WriteLine("No department found.");
            }
        }

        public static void Create(AppdbContext db)
        {
            List<Student>Students=new List<Student>
            {
                new Student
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
                },
                new Student
                {
                    Name = "Ali",
                    Age = 21,
                    grade = 2,
                    DepartmentID = 2,
                    grades = new Grade
                    {
                        programming = 85,
                        DataStructure = 75,
                        SoftWare = 65
                    }
                },
                new Student
                {
                    Name = "Sara",
                    Age = 22,
                    grade = 3,
                    DepartmentID = 3,
                    grades = new Grade
                    {
                        programming = 95,
                        DataStructure = 85,
                        SoftWare = 75
                    }
                }
            };
            List<Department> Departments = new List<Department>
            {
                new Department
                {
                    name = "AI automation"
                },
                new Department
                {
                    name = "Information Technology"
                },
                new Department
                {
                    name = "Software Engineering"
                }
            };
            List<clsAttendances> Attend = new List<clsAttendances>()
            {
                new clsAttendances
                {
                    DateTime = DateTime.Now,
                    name = "Attendance 1",
                    StudentId = 1
                },
                new clsAttendances
                {
                    DateTime = DateTime.Now,
                    name = "Attendance 2",
                    StudentId = 2
                },
                new clsAttendances
                {
                    DateTime = DateTime.Now,
                    name = "Attendance 3",
                    StudentId = 3
                },
                new clsAttendances
                {
                    DateTime = DateTime.Now,
                    name = "Attendance 4",
                    StudentId = 1
                }

            };
            List<ClsInvoice> invoices = new List<ClsInvoice>
            {
                new ClsInvoice
                {
                    CustomerName = "John Doe",
                    qty = 5,
                    UnitPrice = 10.0m
                },
                new ClsInvoice
                {
                    CustomerName = "Jane Smith",
                    qty = 3,
                    UnitPrice = 15.0m
                }
            };
            List<Book> Books = new List<Book>
            {
                new Book
                {
                    name = "Book 1",
                    author = "Author 1"
                },
                new Book
                {
                    name = "Book 2",
                    author = "Author 2"
                }
            };

            List<StudentBook> Stbook=new List<StudentBook>
            {
                new StudentBook
                {
                    StudentId = 1,
                    BookId = 1
                },
                new StudentBook
                {
                    StudentId = 1,
                    BookId = 2
                },
                new StudentBook
                {
                    StudentId = 4,
                    BookId = 1
                },new StudentBook
                {
                    StudentId = 3,
                    BookId = 2
                }
            };


            Addindb(db, Departments);
            Addindb(db, Students);
            Addindb(db, Attend);
            Addindb(db, invoices);
            Addindb(db, Books);
            Addindb(db, Stbook);

        }

        private static void Addindb<T>(AppdbContext db, List<T> entity)where T : class
        {
            // Validate student object before saving to the database
            var validationContext = new ValidationContext(entity);
            var Errors = new List<ValidationResult>();

            if (!Validator.TryValidateObject(entity, validationContext, Errors, true))
            {
                foreach (var item in Errors)
                {
                    Console.WriteLine(item);
                }
            }
            else
            {
                db.Set<T>().AddRange(entity );
                db.SaveChanges();
            }
        }

    }
}
