using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Models
{
    public class ContactUs
    {
        public int Id { get; set; }

        public string Name { get; set; } = "Not Define";
        public RequestType Request { get; set; }

        [ValidateNever]

        public string UserRequestingString { get; set; }

        [DataType(DataType.PhoneNumber, ErrorMessage ="Phone Number not valid.")]
        public string? PhoneNumber { get; set; }

        public string? UserImage { get; set; }
        public bool IsRead { get; set; }
        public string? UserId { get; set; }
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        [ValidateNever]
        public ApplicationUser User { get; set; }

        public string? AdminRespone { get; set; }
        public DateTime? ResponseTime { get; set; }
        public bool IsResponded { get; set; }

        public enum RequestType
        {
            Complaint,
            Suggestion
        }

    }
    
}
