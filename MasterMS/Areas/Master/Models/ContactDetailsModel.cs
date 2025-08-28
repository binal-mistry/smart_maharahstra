using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class ContactDetailsModel
    {
        public int id { get; set; }
        public string icon { get; set; }
        public string fieldname { get; set; }
        public string fieldnamelocal { get; set; }
        public string fielddetails { get; set; }
        public string fielddetailslocal { get; set; }
        public bool? isenable { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }
    }

}
