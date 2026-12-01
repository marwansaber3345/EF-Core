using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFCore_start.Models
{
    public class StudentBook
    {
        public int id { get; set; }
        [ForeignKey("student")]
        public int StudentId { get; set; }
        public Student student { get; set; }
       
        [ForeignKey("Book")]
        public int BookId { get; set; }
        public Book book { get; set; }

        public DateTime Enroll { get; set; }
    }
}
