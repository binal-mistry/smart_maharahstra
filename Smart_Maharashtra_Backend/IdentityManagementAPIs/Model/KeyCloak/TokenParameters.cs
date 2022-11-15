using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    //public class TokenParameters
    //{
    //    public int? exp { get; set; }
    //    public string iat { get; set; }
    //    public string jti { get; set; }
    //    public string iss { get; set; }
    //    public string aud { get; set; }
    //    public string sub { get; set; }
    //    public string typ { get; set; }
    //    public string azp { get; set;}
    //    public string session_state { get; set; }
    //    public string name { get; set; }
    //    public string email { get; set; }
    //    public object resource_access { get; set; }
    //    public string client_id { get; set; }
    //    public string username { get; set; }
    //}

    //public class ITMS
    //{
    //    public List<string> roles { get; set; }
    //}

    //public class SSL
    //{
    //    public List<string> roles { get; set; }
    //}

    public class ResourceAccess
    {
        public JObject ClientRoles { get; set; }
    }

    public class TokenTypeInfo
    {
        public string alg { get; set; }
        public string typ { get; set; }
        public string kid { get; set; }
    }

    public class TokenParameters
    {
        //public TokenTypeInfo token_info { get; set; }
        public int exp { get; set; }
        public int iat { get; set; }
        public string jti { get; set; }
        public string iss { get; set; }
        public object aud { get; set; }
        public string sub { get; set; }
        public string typ { get; set; }
        public string azp { get; set; }
        public string session_state { get; set; }
        public string name { get; set; }
        public string given_name { get; set; }
        public string family_name { get; set; }
        public string preferred_username { get; set; }
        public string email { get; set; }
        public bool email_verified { get; set; }
        public string acr { get; set; }
        public JObject resource_access { get; set; }
        public string scope { get; set; }
        public string client_id { get; set; }
        public string username { get; set; }
        public bool active { get; set; }
        public string realm_name { get; set; }
        public string user_id { get; set; }
    }
}
