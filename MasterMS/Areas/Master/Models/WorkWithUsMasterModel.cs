using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class WorkWithUsMasterModel
    {

        public int id { get; set; }
        public string datetime { get; set; }
        public string datetimelocal { get; set; }
        public string perticular { get; set; }
        public string perticularLocal { get; set; }

        public string docupload { get; set; }
        public string docuploadlocal { get; set; }

        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }
        public int categoryId { get; set; }
        public string categoryname { get; set; }

        public bool? isenable { get; set; }

    }
}
