using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ProcurementReportModel
    {

        public int chk { get; set; }
        public string riu { get; set; } 
        public string diu { get; set; } 
        public string piu { get; set; } 
        public int typeofworkid { get; set; }
        public string cbonumber { get; set; }
        public string status { get; set; }
        public int? tenderrange { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string projecttype { get; set; }
    }
}
