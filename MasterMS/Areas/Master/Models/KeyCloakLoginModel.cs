using Npgsql;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class KeyCloakLoginModel
    {
        public string username { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string realm_id { get; set; }
        public string realm_name { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string grant_type { get; set; }
        private readonly IBaseRepository baseRepository = new BaseRepository();


        public string GetClientSecret(string realmid, string clientid)
        {
            string res = "";
            var param = new List<NpgsqlParameter>();

            try
            {
                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "refcursor"));
                param.Add(baseRepository.PrepareCommand("@p_idam_realmid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, realmid));
                param.Add(baseRepository.PrepareCommand("@p_idam_clientid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, clientid));

                var result = baseRepository.ExecuteDataTableResult("fngetclientdetailsforlogin", param);
                if (result.Data != null && result.Data.Rows.Count > 0)
                {
                    res = Convert.ToString(result.Data.Rows[0]["idamclientsecret"]);
                }
                return res;
            }
            catch (Exception ex)
            {
                return res;
            }

        }
    }
    public class KeyCloakLoginResponseModel
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public int accessTokenExpiryTime { get; set; }
        public int refreshTokenExpiryTime { get; set; }
        public string sessionState { get; set; }
        public int statusCode { get; set; }
        public string message { get; set; }

    }

    public class KeyCloakLogoutModel
    {
        public string access_token { get; set; }
        public string refresh_token { get; set; }
        public string realm_id { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }

    }
     public class TokenParameters
    {
        // Uncomment Parameter when required.

        public string realm_name { get; set; }
        public string client_id { get; set; }
        public string email { get; set; }
        public string azp { get; set; }
        ////public TokenTypeInfo token_info { get; set; }
        //public int exp { get; set; }
        //public int iat { get; set; }
        //public string jti { get; set; }
        //public string iss { get; set; }
        //public object aud { get; set; }
        public string sub { get; set; }
        //public string typ { get; set; }

        //public string session_state { get; set; }
        //public string name { get; set; }
        //public string given_name { get; set; }
        //public string family_name { get; set; }
        //public string preferred_username { get; set; }
        //public bool email_verified { get; set; }
        //public string acr { get; set; }
        //public JObject resource_access { get; set; }
        //public string scope { get; set; }

        //public string username { get; set; }
        //public bool active { get; set; }

        //public string user_id { get; set; }
    }
}
