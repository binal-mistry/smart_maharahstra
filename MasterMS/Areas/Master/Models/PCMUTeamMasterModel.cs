using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class PCMUTeamMasterModel
    {
        public int id { get; set; }
        public int? whoswhopageid { get; set; }
        public string name { get; set; }
        public string namelocal { get; set; }
        public string designation { get; set; }
        public string designationlocal { get; set; }
        public bool? ispcmuteam { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        public string lang { get; set; }
        public int? sequence { get; set; }
        public bool? isenable { get; set; }
    }
}
