using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Models.ViewModel
{
    public class AddUserViewModel
    {
        public string UserName { get; set; }

        [DisplayName("Full Name")]
        [Required, StringLength(100, MinimumLength =8)]
        public string FullName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage ="The {0} must be at least {2} and at max {1} character long.", MinimumLength =6)]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage ="The password and confirm password must be the same")]
        public string ConfirmPassword { get; set; }

        public string  Address { get; set; }

        [Required(ErrorMessage ="At least one role must be selected.")]
        public List<RoleVM>  Roles { get; set; }

    }
}
