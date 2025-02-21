using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOWiseProgressModel
    {
        public string diu { get; set; }
        public string userid { get; set; }
        public CBOWiseProgressDetail CBOWiseProgressDetail { get; set; }
    }

    public class CBOWiseProgressDetail
    {
        public int? id { get; set; }
        public string approvedcbo { get; set; }
        public string date { get; set; }
        public string worktype { get; set; }
        public string remark { get; set; }
        public string file { get; set; }
        public int workcompletionid { get; set; }
        public string userid { get; set; }
        
    }
}
