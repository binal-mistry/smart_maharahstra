using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.ClientConfiguration.Model
{
    public class CreateClientRequestModel
    {
        public string realmName { get; set; }
        public string displayName { get; set; }
        public bool enabled { get; set; }
        public bool userManagedAccessAllowed { get; set; }
        public int accessTokenLifespan { get; set; }
        public bool loginWithEmailAllowed { get; set; }
    }
}
