using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class DignitaryMasterModel
    {
        public int dignitaryId { get; set; }
        public string dignitaryName { get; set; }
        public string dignitaryNameLocal { get; set; }
        public string designation { get; set; }
        public string designationLocal { get; set; }
        public string dignitaryImage { get; set; }
        public string dignitaryTitle { get; set; }
        public string dignitaryTitleLocal { get; set; }
        public string closedTooltip { get; set; }
        public string closedTooltipLocal { get; set; }
        public bool isActive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public bool? isenable { get; set; }
    }
}
