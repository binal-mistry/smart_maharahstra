using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    public class RoleModel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [Display(Name = "Name")]
        [JsonProperty("name")]
        public string name { get; set; }

        [Display(Name = "Description")]
        [JsonProperty("description")]
        public string description { get; set; }

        [JsonProperty("composite")]
        public bool? composite { get; set; }

        [JsonProperty("clientRole")]
        public bool? clientRole { get; set; }

        [JsonProperty("clientId")]
        public string clientId { get; set; }
    }

    public class UserRoleMapping
    {
        public string name { get; set; }
        public string id { get; set; }
    }
}
