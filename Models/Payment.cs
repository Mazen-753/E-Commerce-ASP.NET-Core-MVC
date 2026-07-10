using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Models
{
    public class Payment
    {
        public int Id { get; set; }

        public string PaymentMetod { get; set; }

        public double Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public paymentStaues Staues { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [ValidateNever]
        public Order Order { get; set; }
    }
    public enum paymentStaues
    {
        Success,
        Cancelled,
        Pedning
    }
}
