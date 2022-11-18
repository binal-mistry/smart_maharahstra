using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Master.Models
{
    public class RoleMasterModel 
    {
        public long? id { get; set; }

        public string name { get; set; }

        public string clientId { get; set; }
        public string description { get; set; }
        public string oldname { get; set; }

    }

    public class RoleMasterResponseModel
    {
        public string roleID { get; set; }

        public string roleName { get; set; }

        public string description { get; set; }
        public string clientName { get; set; }
        public string clientRole { get; set; }

    }




}
