using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.AuditTrail.Model
{
    public class ClientSystem
    {
        public string id { get; set; }
        public string clientID { get; set; }
        public string name { get; set; }
        public bool enabled { get; set; } = true;
        public bool alwaysDisplayInConsole { get; set; } = true;
        //public string clientAuthenticatorType { get; set; }
        public List<string> redirectUrls { get; set; }
        public bool bearerOnly { get; set; } = false;
        public bool standardFlowEnabled { get; set; } = true;
        public bool implicitFlowEnabled { get; set; } = true;
        public bool directAccessGrantsEnabled { get; set; } = true;
        public bool serviceAccountsEnabled { get; set; } = true;
        public bool isPublic { get; set; } = false;
        public bool frontchannelLogout { get; set; } = true;
        public bool fullScopeAllowed { get; set; } = true;
        public string protocol { get; set; } = "openid-connect";
        public string realmName { get; set; }
    }

    public class ClientSystemList
    {
        public List<ClientSystem> ClientSystem { get; set; }
    }


    public class Clientsystemmapping 
    {
        public string datetimeformat { get; set; } = "YYYY/MM/DD HH24:MI:SS";
        public long? clientid { get; set; }
        public string idamrealmid { get; set; }
        public string idamclientid { get; set; }
        public string idamclientsecret { get; set; }
        public bool isdeleted { get; set; } = false;
        public bool isactive { get; set; } = false;
        public int? clientsystemmappingid { get; set; }
        public  string systemids { get; set; }
        public long? systemid { get; set; }
        public string systemnames { get; set; }
        public string clientname { get; set; }
        public string removeclientsystemmappingids { get; set; }
        public string enebleclientsystemmappingids { get; set; }
    }

    public class CreateSystemResponse
    {
        public string id { get; set; }
        public string realm_ID { get; set; }
        public string client_ID { get; set; }
        public string client_Secret { get; set; }
    }

    public class SystemResponse
    {
        public string systemname { get; set; }
        public int clientsystemmappingid { get; set; }
    }

}
