using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_start.Models
{
    public class Department
    {
        public int id { get; set; }

        public string name { get; set; }

        ICollection<Student> Students { get; set; }
    }
}
