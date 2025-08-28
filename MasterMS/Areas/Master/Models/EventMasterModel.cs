using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class EventMasterModel
    {
        public int id { get; set; }
        public string StartDateTimeEng { get; set; }
        public string EndDateTimeEng { get; set; }
        public string StartDateTimeLocal { get; set; }
        public string EndDateTimeLocal { get; set; }
        public string TitleEng { get; set; }
        public string TitleLocal { get; set; }
        public string DescriptionEng { get; set; }
        public string DescriptionLocal { get; set; }
        public string ImageEng { get; set; }
        public string ImageLocal { get; set; }
        public string DocumentEng { get; set; }
        public string DocumentLocal { get; set; }
        public string VenueEng { get; set; }
        public string VenueLocal { get; set; }
        
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }
        public int pcheck { get; set; }

        public bool? isenable { get; set; }
    }
}
