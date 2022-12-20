using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceLodge.Models
{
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
}
