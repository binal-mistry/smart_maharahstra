using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class TrancheReportModel
    {
        public int? chk { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public string projecttype { get; set; }
        public string year { get; set; }
        public string tranche { get; set; }
        public string dayrange { get; set; }
        public int? month { get; set; }
    }
}
