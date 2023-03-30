using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class OngoingFarmersBusinessCBODetailsModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public int businessactivityid { get; set; }
        public string memberofcbo { get; set; }
        public string nonmember { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
    }
}
