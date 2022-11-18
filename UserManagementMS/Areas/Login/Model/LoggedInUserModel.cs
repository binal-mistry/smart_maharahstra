using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Login.Models
{
    public class LoggedInUserModel
    {
        public int userId { get; set; }
        public bool isClientAdmin { get; set; }
        public int clientId { get; set; } //

        public string loginusername { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string employeecode { get; set; }
        public int orgid { get; set; }
        public string orgids { get; set; }
        public string logindatetime { get; set; }
        public int? staffid { get; set; }
    }
}
