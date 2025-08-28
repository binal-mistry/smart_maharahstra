using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class MenuMasterModel
    {
        public Int64 menuId { get; set; }
        public Int64? parentMenuId { get; set; }
        public string menuname { get; set; }
        public string menunameLocal { get; set; }
        public string menuUrl { get; set; }
        public string menuUrllocal { get; set; }
        public string tooltipName { get; set; }
        public string tooltipNameLocal { get; set; }
        public Int32 sequenceNumber { get; set; }
        public Int32 parentSequenceNumber { get; set; }
        public bool isParent { get; set; }
        public bool? isEnable { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public string description { get; set; }
        public string descriptionlocal { get; set; }
        public bool issitemapmenu { get; set; }
    }
}
