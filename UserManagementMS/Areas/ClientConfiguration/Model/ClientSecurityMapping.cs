using MasterMS.Areas.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Master.Models
{
    public class ClientSecurityMapping : CommonModel
    {
        public long? clientsecuritymappingid { get; set; }
        public string idam_realmid { get; set; }
        public string clientname { get; set; }

        public bool? isclear_cookie_catch { get; set; }
        public bool? issecond_level_authentication { get; set; }
        public string realmName { get; set; }
        public long? accessTokenLifespan { get; set; }
        public long? failureFactor { get; set; }
        public long? maxDeltaTimeSeconds { get; set; }
        public long? actionLifespanInSeconds { get; set; }
        public bool? bruteForceProtected { get; set; }
    }
    public class ClientSecurityMappingLinq
    {
        public string realmName { get; set; }
        public string accessTokenLifespan { get; set; }
        public string failureFactor { get; set; }
        public string maxDeltaTimeSeconds { get; set; }
        public string actionLifespanInSeconds { get; set; }
        public bool? bruteForceProtected { get; set; }
    }
}
