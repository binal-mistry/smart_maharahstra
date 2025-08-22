using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class IntelligenceMasterModel
    {
        public Int64 id { get; set; }
        public string sectionTitle { get; set; }
        public string sectionTitleLocal { get; set; }
        public string imageIcon { get; set; }
        public string title { get; set; }
        public string titleLocal { get; set; }
        public string description { get; set; }
        public string descriptionLocal { get; set; }
        public string document { get; set; }
        public string documentLocal { get; set; }
        public string linkText { get; set; }
        public string linkTextLocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public bool? isenable { get; set; }
    }
}
