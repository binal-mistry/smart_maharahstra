using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class ExternalLinkMasterModel
    {
        public int externalLinkId { get; set; }
        public string externalLinkLogo { get; set; }
        public string externalLinkUrl { get; set; }
        public bool isActive { get; set; }
        public string userId { get; set; }

        public bool? isenable { get; set; }
    }
}
