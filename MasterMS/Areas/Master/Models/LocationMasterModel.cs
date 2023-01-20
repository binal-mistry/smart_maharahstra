using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class LocationMasterModel
    {
        public int id { get; set; }
        public string locationame { get; set; }
        public string locationnamelocal { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }
    }
}
