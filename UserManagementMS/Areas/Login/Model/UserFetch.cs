using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Login.Model
{
    public class UserFetch
    {
        public string id { get; set; }
        public long? createdtimestamp { get; set; }

        public string username { get; set; }
        public bool? enabled { get; set; }
        //[JsonProperty("totp")]
        //public bool? Totp { get; set; }
        //[JsonProperty("emailVerified")]
        //public bool? EmailVerified { get; set; }        
        public string firstname { get; set; }

        public string lastname { get; set; }

        public string email { get; set; }
        public string mobileno { get; set; }
        //[JsonProperty("access")]
        //public UserAccess Access { get; set; }        
        public string attributes { get; set; }

        //[Required(ErrorMessage = "Password required")]
        //[Display(Name = "Password")]
        //[JsonIgnore]
        //public string password { get; set; }

        //[JsonProperty("credentials")]
        //public Credentials[] cs { get; set; }

        //[JsonProperty("realmRoles")]
        //public List<string> RealmRoles { get; set; }

        public string phoneno { get; set; }

        public string designation { get; set; }
        public string employeeid { get; set; }
        public string clientroles { get; set; }
        public string userroles { get; set; }

        public string roleid { get; set; }
    }

}
