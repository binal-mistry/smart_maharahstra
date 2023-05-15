using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CbodashboarddataModel
    {
        public int checkid { get; set; }
        public string userid { get; set; }
        public int? year { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public string registrationid { get; set; }
        public int? district { get; set; }
        public int? taluka { get; set; }
        public int? village { get; set; }
        public bool? isactive { get; set; }
        public int? agencyid { get; set; }
        public int? formid { get; set; }
    }
}
