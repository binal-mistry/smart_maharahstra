using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class MandependencyReportModel
    {
        public string userid { get; set; }
        public string district { get; set; }
        public int? monthid { get; set; }
        public int? yearid { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public string projecttype { get; set; }
    }
}
