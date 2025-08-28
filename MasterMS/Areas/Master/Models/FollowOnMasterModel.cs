using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class FollowOnMasterModel
    {
        public int id { get; set; }
        public string socialmedianame { get; set; }
        public string socialmedianamelocal { get; set; }
        public string icon { get; set; }
        public string url { get; set; }
        public string tooltipname { get; set; }
        public string tooltipnamelocal { get; set; }
        public bool? isenable { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }
    }
}
