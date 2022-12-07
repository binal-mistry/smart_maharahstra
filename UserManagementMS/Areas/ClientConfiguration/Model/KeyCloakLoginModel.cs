using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Services.Repository;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Login.Models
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
                param.Add(baseRepository.PrepareCommand("@p_idam_clientid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));

                var result = baseRepository.ExecuteDataTableResult("UserManagement.fngetclientdetailsforlogin", param);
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
        public int? clientid { get; set; }
        public int userid { get; set; } = 0;
        public long login_srno { get; set; }

    }

}
