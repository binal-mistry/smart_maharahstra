using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class ExternalLinkMasterModel
    {
        public Int64 externalLinkId { get; set; }
        public string externalLinkLogo { get; set; }
        public string externalLinkUrl { get; set; }
        public bool isActive { get; set; }
        public Int64 userId { get; set; }
    }
}
