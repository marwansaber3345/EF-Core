using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFCore_start.Models
{
    public class Book
    {
        [Key]
        public int id { get; set; }

        public string name { get; set; }
        public string author { get; set; }

        public ICollection<StudentBook> StudentBooks { get; set; }
    }
}
