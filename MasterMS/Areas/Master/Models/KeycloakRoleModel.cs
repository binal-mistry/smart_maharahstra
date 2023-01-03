using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class KeycloakRoleModel
    {
        public string roleId { get; set; }
        public string parentroleId { get; set; }
        public string name { get; set; }
        public bool isParent { get; set; }
        public bool status { get; set; }
        public string createdon { get; set; }
        public string createdBy { get; set; }
        public string modifiedon { get; set; }
        public string modifiedby { get; set; }
    }
}
