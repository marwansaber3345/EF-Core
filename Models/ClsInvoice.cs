using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFCore_start.Models
{
    public class ClsInvoice
    {
        [Key]
        public int InvoiceId { get; set; }
        [Required]
        [MaxLength(50)]
        public string CustomerName { get; set; }

        public DateTime InvoiceDate { get; set; }
        public int qty { get; set; } 
        public decimal UnitPrice { get; set; } 
        public decimal TotalAmount { get; set; }
    }
}
