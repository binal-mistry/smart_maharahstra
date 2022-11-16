using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    public class Realm
    {
     

        [JsonProperty("realm")]
        public string RealmName { get; set; }
        
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        
        [JsonProperty("enabled")]
        public bool Enabled { get; set; } 

        [JsonProperty("userManagedAccessAllowed")]
        public bool UserManagedAccessAllowed { get; set; }

        [JsonProperty("accessTokenLifespan")]
        [Description("Lifespan in seconds")]
        public int AccessTokenLifespan { get; set; }

        [JsonProperty("loginWithEmailAllowed")]
        public bool LoginWithEmailAllowed { get; set; }

        [JsonProperty("smtpServer")]
        public Dictionary<string, string> SmtpServerSettings { get; set; }
      
        [JsonProperty("bruteForceProtected")]
        public bool bruteForceProtected { get; set; }
        [JsonProperty("failureFactor")]
        public int failureFactor { get; set; }
        [JsonProperty("maxDeltaTimeSeconds")]
        public int maxDeltaTimeSeconds { get; set; }

        [JsonProperty("actionTokenGeneratedByAdminLifespan")]
        public int ActionLifespanInSeconds { get; set; }

        [JsonProperty("editUsernameAllowed")]
        public bool editUsernameAllowed { get; set; } = true;

       
    }

    public class RealmSecurityParam {
        [JsonProperty("realm")]
        public string RealmName { get; set; }
        [JsonProperty("accessTokenLifespan")]
        public int AccessTokenLifespan { get; set; }

        [JsonProperty("bruteForceProtected")]
        public bool bruteForceProtected { get; set; }
        [JsonProperty("failureFactor")]
        public int failureFactor { get; set; } 
        [JsonProperty("maxDeltaTimeSeconds")]
        public int maxDeltaTimeSeconds { get; set; }
       
        [JsonProperty("actionTokenGeneratedByAdminLifespan")]
        public int ActionLifespanInSeconds { get; set; }

        [JsonProperty("minimumQuickLoginWaitSeconds")]
        public int minimumQuickLoginWaitSeconds { get; set; }
        [JsonProperty("maxFailureWaitSeconds")]
        public int maxFailureWaitSeconds { get; set; }

        [JsonProperty("waitIncrementSeconds")]
        public int waitIncrementSeconds { get; set; }

        


    }

    public class UserSession
    {
        public string id { get; set; }
        public string username { get; set; }
        public string userId { get; set; }
        public string ipAddress { get; set; }
        public object start { get; set; }
        public object lastAccess { get; set; }
        public object clients { get; set; }
    }

    public class PasswordPolicy
    {
        public string realmname { get; set; }
        public string passwordPolicy { get; set; }
    }
    public class PasswordPolicyRequest
    {
        public string passwordPolicy { get; set; }
    }

}
