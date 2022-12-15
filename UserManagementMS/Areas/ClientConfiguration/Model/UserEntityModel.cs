using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.ClientConfiguration.Model
{
    public class UserEntityModel
    {
        public int user_entity_Master_id { get; set; }
        public string user_entity_id { get; set; }
        public string role_id { get; set; }
        public string email { get; set; }
        public string email_constraint { get; set; }
        public bool email_verified { get; set; }
        public bool enabled { get; set; }
        public string federation_link { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string realm_id { get; set; }
        public string username { get; set; }
        public bool isclientadmin { get; set; }
        public long? clientid { get; set; }
    }
}

