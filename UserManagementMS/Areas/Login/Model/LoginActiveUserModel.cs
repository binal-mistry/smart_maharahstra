using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Login
{
    public class LoginActiveUserModel
    {
        public string offline { get; set; }
        public string clientId { get; set; }
        public string active { get; set; }
        public string id { get; set; }
    }
}
