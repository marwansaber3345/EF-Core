using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFCore_start.Models
{
    public class Grade
    {
        [Key]
        public int id { get; set; }
        public decimal programming { get; set; }
        public decimal DataStructure { get; set; }
        public decimal SoftWare { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student student { get; set; }

    }
}
