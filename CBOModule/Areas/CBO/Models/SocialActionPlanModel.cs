using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class SocialActionPlanModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public List<ParticularMaster> particularmasterjson { get; set; }
        public string createdon { get; set; }
        public int? particulartableno { get; set; }
    }

    public class ParticularMaster
    {
        public int socialactionplanmasterid { get; set; }
        public int particularmasterid { get; set; }
        public string cbonumber { get; set; }
        public bool? isavailable { get; set; } = false;
        public string reason { get; set; }
        public bool isactive { get; set; }
        public double? currentstatusofcbo { get; set; }
        public double? proposedtargetsubproject { get; set; }
        public int? isyesno { get; set; } = 3;
    }
}
