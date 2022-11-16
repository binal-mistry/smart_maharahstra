using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    //public class Client
    //{
    //    [JsonProperty("clientId")]
    //    public string ClientID { get; set; }

    //    [JsonProperty("enabled")]
    //    public string Enabled { get; set; }

    //    [JsonProperty("Name")]
    //    public string Name { get; set; }

    //    [JsonProperty("publicClient")]
    //    public bool IsPublic { get; set; }
        
    //    [JsonProperty("redirectUris")]
    //    public List<string> RedirectURLs { get; set; }

    //    [JsonProperty("standardFlowEnabled")]
    //    public bool StandardFlowEnabled { get; set; }

    //    [JsonProperty("implicitFlowEnabled")]
    //    public bool ImplicitFlowEnabled { get; set; }
    //}

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class Attributes
    {
        [JsonProperty("pkce.code.challenge.method")]
        public string PkceCodeChallengeMethod { get; set; }
    }

    public class AuthenticationFlowBindingOverrides
    {
    }

    public class Config
    {
        [JsonProperty("userinfo.token.claim")]
        public string UserinfoTokenClaim { get; set; }
        [JsonProperty("user.attribute")]
        public string UserAttribute { get; set; }
        [JsonProperty("id.token.claim")]
        public string IdTokenClaim { get; set; }
        [JsonProperty("access.token.claim")]
        public string AccessTokenClaim { get; set; }
        [JsonProperty("claim.name")]
        public string ClaimName { get; set; }
        [JsonProperty("jsonType.label")]
        public string JsonTypeLabel { get; set; }
    }

    public class ProtocolMapper
    {
        public string id { get; set; }
        public string name { get; set; }
        public string protocol { get; set; }
        public string protocolMapper { get; set; }
        public bool consentRequired { get; set; }
        public Config config { get; set; }
    }

    public class Access
    {
        public bool view { get; set; }
        public bool configure { get; set; }
        public bool manage { get; set; }
    }

    public class Client
    {
        public string id { get; set; }
        [Required]        
        [JsonProperty("clientId")]
        public string ClientID { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        public string rootUrl { get; set; }
        public string baseUrl { get; set; }
        public bool surrogateAuthRequired { get; set; }

        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        public bool alwaysDisplayInConsole { get; set; }
        public string clientAuthenticatorType { get; set; }

        [Required]        
        [JsonProperty("redirectUris")]
        public List<string> RedirectUrls { get; set; }
        public List<string> webOrigins { get; set; }
        public int notBefore { get; set; }
        public bool bearerOnly { get; set; }
        public bool consentRequired { get; set; }
        
        [JsonProperty("standardFlowEnabled")]
        public bool StandardFlowEnabled { get; set; }
        
        [JsonProperty("implicitFlowEnabled")]
        public bool ImplicitFlowEnabled { get; set; }
        
        [JsonProperty("directAccessGrantsEnabled")]

        public bool DirectAccessGrantsEnabled { get; set; }
        public bool serviceAccountsEnabled { get; set; }

        [JsonProperty("publicClient")]
        public bool IsPublic { get; set; }
        public bool frontchannelLogout { get; set; }
        public string protocol { get; set; }
        public Attributes attributes { get; set; }
        public AuthenticationFlowBindingOverrides authenticationFlowBindingOverrides { get; set; }
        public bool fullScopeAllowed { get; set; }
        public int nodeReRegistrationTimeout { get; set; }
        public List<ProtocolMapper> protocolMappers { get; set; }
        public List<string> defaultClientScopes { get; set; }
        public List<string> optionalClientScopes { get; set; }
        public Access access { get; set; }

        public string RealmName { get; set; }
    }

    public class ClientCredential
    {
        [JsonProperty("createdDate")]
        public long CreatedDate { get; set; }

        [JsonProperty("credentialData")]
        public string Credential { get; set; }

        [JsonProperty("id")]
        public string ID { get; set; }

        [JsonProperty("secretData")]
        public string Secret { get; set; }
    }
}
