using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class MnEReportModel
    {
        public int? check { get; set; }
        public string UserId { get; set; }
        public string year { get; set; }
        public string halfyearly { get; set; }
        public int? month { get; set; }
    }

    public class MnEMahacotReportModel
    {
        public int? fromyear { get; set; }
        public int? frommonth { get; set; }
        public int? toyear { get; set; }
        public int? tomonth { get; set; }
        public string userid { get; set; }
    }

    public class MnEReportSearchDataModel
    {
        public int? check { get; set; }
        public string UserId { get; set; }
        public string fromyear { get; set; }
        public int? frommonth { get; set; }
        public string toyear { get; set; }
        public int? tomonth { get; set; }      
    }
}
