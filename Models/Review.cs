using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Models
{
    public class Review
    {
        public int Id { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [ForeignKey("ApplicationUser")]
        public string UserId { get; set; }

        [Range(0,5)]
        public double Rating { get; set; }

        [StringLength(1000)]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ValidateNever]
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        [ValidateNever]
        public  ApplicationUser User { get; set; }
    }
}
