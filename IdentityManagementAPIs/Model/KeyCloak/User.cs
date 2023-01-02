using Newtonsoft.Json;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    public class User
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("createdTimestamp")]
        public long? CreatedTimestamp { get; set; }
        [JsonProperty("enabled")]
        public bool? Enabled { get; set; }
        [JsonProperty("totp")]
        public bool? Totp { get; set; }
        [JsonProperty("emailVerified")]
        public bool? EmailVerified { get; set; }
        [JsonProperty("firstName")]
        public string FirstName { get; set; }
        [JsonProperty("lastName")]
        public string LastName { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("disableableCredentialTypes")]
        public ReadOnlyCollection<string> DisableableCredentialTypes { get; set; }
        [JsonProperty("requiredActions")]
        public ReadOnlyCollection<string> RequiredActions { get; set; }
        [JsonProperty("notBefore")]
        public int? NotBefore { get; set; }
        [JsonProperty("access")]
        public UserAccess Access { get; set; }
        [JsonProperty("attributes")]
        public Dictionary<string, IEnumerable<string>> Attributes { get; set; }
        [JsonProperty("credentials")]
        public Credentials[] cs { get; set; }
        [JsonProperty("realmRoles")]
        public List<string> RealmRoles { get; set; }
        [JsonProperty("clientRoles")]
        public Dictionary<string, List<string>> ClientRoles { get; set; }
        [JsonProperty("mobileno")]
        public string MobileNo { get; set; }
        [JsonProperty("phoneno")]
        public string PhoneNo { get; set; }

        [JsonProperty("designation")]
        public string Designation { get; set; }

        [JsonProperty("employeeid")]
        public string EmployeeID { get; set; }

        //[Required(ErrorMessage = "Password required")]
        [Display(Name = "Password")]
        [JsonIgnore]
        public string password { get; set; }

        [JsonProperty("username")]
        public string UserName { get; set; }
    }

    public class CreateUser : User
    {
        [JsonProperty("username")]
        public string UserName { get; set; }

        [JsonProperty("mobileno")]
        public string MobileNo { get; set; }

        [JsonProperty("phoneno")]
        public string PhoneNo { get; set; }

        [JsonProperty("designation")]
        public string Designation { get; set; }

        [JsonProperty("employeeid")]
        public string EmployeeID { get; set; }
    }

    public class UserFetch
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("createdTimestamp")]
        public long? CreatedTimestamp { get; set; }
        [JsonProperty("username")]
        public string UserName { get; set; }
        [JsonProperty("enabled")]
        public bool? Enabled { get; set; }
        //[JsonProperty("totp")]
        //public bool? Totp { get; set; }
        //[JsonProperty("emailVerified")]
        //public bool? EmailVerified { get; set; }
        [JsonProperty("firstName")]
        public string FirstName { get; set; }
        [JsonProperty("lastName")]
        public string LastName { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("mobileno")]
        public string MobileNo { get; set; }
        //[JsonProperty("access")]
        //public UserAccess Access { get; set; }
        [JsonProperty("attributes")]
        public string Attributes { get; set; }

        //[Required(ErrorMessage = "Password required")]
        //[Display(Name = "Password")]
        //[JsonIgnore]
        //public string password { get; set; }

        //[JsonProperty("credentials")]
        //public Credentials[] cs { get; set; }

        //[JsonProperty("realmRoles")]
        //public List<string> RealmRoles { get; set; }
        [JsonProperty("phoneno")]
        public string PhoneNo { get; set; }

        [JsonProperty("designation")]
        public string Designation { get; set; }

        [JsonProperty("employeeid")]
        public string EmployeeID { get; set; }
        public string ClientRoles { get; set; }
        public string userroles { get; set; }

        public string Roleid { get; set; }
    }

}
