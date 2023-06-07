using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class MnEReportModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public string year { get; set; }
        public string halfyearly { get; set; }
    }

    public class MnEMahacotReportModel
    {        
        public string year { get; set; }
        public string month { get; set; }
        public string userid { get; set; }
    }
}
