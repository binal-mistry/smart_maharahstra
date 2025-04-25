using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class PilotLandEntitleWomenDetailModel
    {
        public int? pilotdetailid { get; set; }
        public int? pilotlandmasterid { get; set; }
        public string phyachievment { get; set; }
        public string finachievement { get; set; }
        public string actualactivitycompletiondate { get; set; }
        public string description { get; set; }
    }
    public class PilotLandEntitleWomenModel
    {
        public int? id { get; set; }
        public string userid { get; set; }
        public int chk { get; set; }
        public List<PilotLandEntitleWomenDetailModel> PilotLandEntitleWomenDetailModel { get; set; }
    }
}
