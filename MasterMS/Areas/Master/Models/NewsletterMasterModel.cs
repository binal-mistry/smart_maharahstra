using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class NewsletterMasterModel
    {
        public int id { get; set; }
        public string sectiontitle { get; set; }
        public string sectiontitlelocal { get; set; }
        public string img { get; set; }
        public string imglocal { get; set; }
        public string datetime { get; set; }
        public string datetimelocal { get; set; }
        public string title { get; set; }
        public string titlelocal { get; set; }
        public string description { get; set; }
        public string descriptionlocal { get; set; }
        public string docupload { get; set; }
        public string docuploadlocal { get; set; }
        public string linktext { get; set; }
        public string linktextlocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }
        public int monthName { get; set; }
        public string yearName { get; set; }
        public bool? isenable { get; set; }
    }
}
