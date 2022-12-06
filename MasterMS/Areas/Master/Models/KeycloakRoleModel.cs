using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class KeycloakRoleModel
    {
        public int keycloak_role_master_id { get; set; }
        public string keycloak_role_id { get; set; }
        public string client_realm_constraint { get; set; }
        public bool client_role { get; set; }
        public string description { get; set; }
        public string name { get; set; }
        public string realm_id { get; set; }
        public string client { get; set; }
        public string realm { get; set; }
        public bool isparent { get; set; }
        public int? parent_role_id { get; set; }
    }
}
