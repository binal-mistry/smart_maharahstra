using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class CrisisManagementPlanModel
    {
        public int? Id { get; set; }
        public string UserId { get; set; }
        public string documentname { get; set; }
        public string documentnamelocal { get; set; }
        public string status { get; set; }
        public string plandocument { get; set; }
        public string plandocumentlocal { get; set; }
        public bool isactive { get; set; }
        public bool? isenable { get; set; }
    }
}
