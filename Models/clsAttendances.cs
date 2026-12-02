using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFCore_start.Models
{
    public class clsAttendances
    {
        [Key]
        public int AttendanceId { get; set; }
        
        public DateTime DateTime { get; set; }
        public string name { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student Student { get; set; }

    }
}
