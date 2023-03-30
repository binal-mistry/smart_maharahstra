using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class ImplementationKeyActivitiesProposedUnderSubprojectModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }        
        public bool isactive { get; set; }
        public string userId { get; set; }

        public List<Yeardetailsmaster> yeardetailsmaster { get; set; }
        public string createdon { get; set; }
    }

    public class Yeardetailsmaster
    {
        public int id { get; set; }
        public int yeardetailsmasterid { get; set; }
        public int particularsactivitiesmasterid { get; set; }
        public int yearmasterid { get; set; }
        public string q1 { get; set; }
        public string q2 { get; set; }
        public string q3 { get; set; }
        public string q4{ get; set; }
        public bool isactive { get; set; }
    }
}
