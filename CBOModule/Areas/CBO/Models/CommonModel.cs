using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CommonModel
    {
        
    }
    public class AppSettings
    {
        public const string Setting = "AppSettings";
        public string UserManagementAPIUrl { get; set; }
    }

    public class EmailSchedulerModel
    {
        public string grievancecode { get; set; }
        public string grievanceassigneduser { get; set; }
        public string createdon { get; set; }
        public string finalemail { get; set; }
    }
}
