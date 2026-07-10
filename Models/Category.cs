using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Models
{
    public class Category
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        // product m - category 1 
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
