using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Login.Model
{
    public class otpModel
    {
        public string email { get; set; }
        public string mobileno { get; set; }
        public string userid { get; set; }
        public int otpcode { get; set; }
        public bool isvarified { get; set; }
        public string createdon { get; set; }
        public string modifiedon { get; set; }
        public string newpassword { get; set; }
        public string confirmpassword { get; set; }

    }
}
