using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class AgencyMasterModel
    {
        public int agencyId { get; set; }
        public string agencyLogo { get; set; }
        public string agencyUrl { get; set; }
        public bool isActive { get; set; }
        public string userId { get; set; }    
        public bool? isenable { get; set; }

    }
}
