using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class SuccessStoryMasterModel
    {
        public int successStoryId { get; set; }
        public string sectionTitle { get; set; }
        public string sectionTitleLocal { get; set; }
        public string storyTitle { get; set; }
        public string storyTitleLocal { get; set; }
        public string storyDesc { get; set; }
        public string storyDescLocal { get; set; }
        public string storyImage { get; set; }
        public string storyImageLocal { get; set; }
        public string storyDoc { get; set; }
        public string storyDocLocal { get; set; }
        public bool isActive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public int? sequence { get; set; }

        public bool? isenable { get; set; }
    }
}
