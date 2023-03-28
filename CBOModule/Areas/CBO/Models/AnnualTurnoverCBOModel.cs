using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class AnnualTurnoverCBOModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public long annualturnover { get; set; }
        public string year { get; set; }       
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
    }
}
