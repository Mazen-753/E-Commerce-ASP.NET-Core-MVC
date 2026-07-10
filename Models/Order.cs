using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Models
{
    public class Order
    {
        public int Id { get; set; }

        [ForeignKey("ApplicationUser")]
        public string UserId { get; set; }

        [ValidateNever]
        public ApplicationUser User { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public double TotalAmount { get; set; }

        [ValidateNever]
        public OrderStatus Status { get; set; }

        [StringLength(500)]
        public string? ShippingAddress { get; set; }

        [ValidateNever]
        [ForeignKey("Discount")]
        public int? DiscountId { get; set; }

        [ValidateNever]
        public Discount Discount { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        [ValidateNever]
        public Payment Payment { get; set; }
    }
    public enum OrderStatus
    {
        Pending,
        Approved,
        Delivered,
        Canceled
    }
}
