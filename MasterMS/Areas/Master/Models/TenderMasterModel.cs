using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class TenderMasterModel
    {
        public int id { get; set; }
        public string datetime { get; set; }
        public string datetimelocal { get; set; }
        public string title { get; set; }
        public string titlelocal { get; set; }
        public string description { get; set; }
        public string descriptionlocal { get; set; }
        public string doc { get; set; }
        public string doclocal { get; set; }
        public string estimatedcost { get; set; }
        public string estimatedcostlocal { get; set; }
        public string closedatetime { get; set; }
        public string closedatetimelocal { get; set; }
        public string linktext { get; set; }
        public string linktextlocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }
    }
}
