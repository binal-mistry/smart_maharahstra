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
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string registrationid { get; set; }
        public string district { get; set; }
        public int? taluka { get; set; }
        public int? village { get; set; }
        public bool? isactive { get; set; }
        public int? agencyid { get; set; }
        public int? formid { get; set; }
        public int? fromformid { get; set; }
        public int? riuid { get; set; }
        public string cbonumber { get; set; }
        public int? districtid { get; set; }
        public string statusid { get; set; }
        public string implementingagencyid { get; set; }
    }
    public class ProcurementDistrictWiseCBOReport
    {
        public int chk { get; set; }
        public int districtid { get; set; }
        public string userid { get; set; }
    }
}
