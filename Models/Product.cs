using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string  Name { get; set; }

        [StringLength(500)]
        public string  Description { get; set; }

        [Range(1, double.MaxValue, ErrorMessage ="Price must be greater than zero.")]
        public double Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage ="Stock can't be negative number.")]
        public int Stock { get; set; }

        public bool IsBestSeller { get; set; }

        [Range(0,5)]
        public double Rating { get; set; }

        [ValidateNever]
        public string? ImageUrl { get; set; }
        public double DiscountPrecentage { get; set; }
        public int SalesCount { get; set; }

        public int CategoryId { get; set; }

        [ValidateNever]
        public Category Category { get; set; }


    }
}
