using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class MediaLinkModel
    {
        public int id{ get; set; }
        public string LocationName { get; set; }
        public string LocationNameLocal { get; set; }
        public string SocialMediaName { get; set; }
        public string SocialMediaNameLocal { get; set; }
        public string Url { get; set; }
        public string ToolTipName { get; set; }
        public string ToolTipNameLocal { get; set; }
        public bool? isEnable { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }
    }
}
