using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceLodge.Models
{
    public class KeyCloakLoginModel
    {
        public string username { get; set; }
        public string password { get; set; }
        public string realm_id { get; set; }
        public string realm_name { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string grant_type { get; set; }
    }
}
