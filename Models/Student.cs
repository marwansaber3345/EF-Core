using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFCore_start.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Can't make a Student without a name")]
        [MaxLength(50,ErrorMessage ="Max length is 50 characters")]
        public string Name { get; set; } = string.Empty;
      
        public int Age { get; set; }

        public int grade { get; set; }
        public DateTime? DOfbirth { get; set; }
        public Grade grades { get; set; }
       
        [ForeignKey("Departmant")] 
        public int DepartmentID { get; set; }
        public Department department { get; set; }
         public ICollection<StudentBook> StudentBooks { get; set; }

        public ICollection<clsAttendances> ClsAttendances { get; set; }

    }

}
