using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string MessageString { get; set; }

        public string? description { get; set; }
        public DateTime MessageDateTime { get; set; } = DateTime.Now;

        public bool IsReaded { get; set; }

        public string UserId { get; set; }
        [ValidateNever]
        public ApplicationUser User { get; set; }
    }
}
