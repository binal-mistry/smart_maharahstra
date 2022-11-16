using IdentityManagementAPIs.Model.KeyCloak;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model
{
    public class ClientAdminRequestParam
    {
       public string ClientID { get; set; }
       public  string RealmID { get; set; }
       public  List<ClientMenus> MenuName { get; set; }
    }
}
