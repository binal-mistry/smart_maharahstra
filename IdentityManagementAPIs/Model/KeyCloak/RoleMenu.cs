using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    public class RoleMenu
    {
        [JsonProperty("role_id")]
        public string RoleId { get; set; }
        [JsonProperty("menu_id")]
        public string MenuID { get; set; }
        [JsonProperty("active")]
        public bool Active { get; set; }
    }
}
