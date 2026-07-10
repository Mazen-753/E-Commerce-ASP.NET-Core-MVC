using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Models.ViewModel
{
    public class ProfileViewModel
    {
        public string? UserName { get; set; }

        [DisplayName("Full Name")]
        [Required, StringLength(100, MinimumLength = 8)]
        public string FullName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public string Address { get; set; }

        [Required(ErrorMessage = "At least one role must be selected.")]
        public List<RoleVM> Roles { get; set; }
    }
}
