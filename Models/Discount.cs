using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Models
{
    public class Discount
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [Range(0,100, ErrorMessage ="Discount Rate Must between 0 to 100.")]
        public double DiscountRate { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int CouponCounter { get; set; }

        [ValidateNever]
        public ICollection<Order> Order { get; set; }

        public DiscountStatus Status { get; set; }
    }

    public enum DiscountStatus
    {
        expires = 0,
        valid = 1,
        pending = 2
    }
}
