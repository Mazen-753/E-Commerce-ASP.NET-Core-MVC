using System;
using System.Collections.Generic;
using System.Text;

namespace Models.ViewModel
{
    public class UserRoleVm
    {
        public string UserId { get; set; }

        public string UserName { get; set; }

        public List<RoleVM> Roles { get; set; }
    }

}
