using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class InfomativeMasterModel
    {
        public int infoId { get; set; }
        public string infotitle { get; set; }
        public string infotitlelocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public bool? isenable { get; set; }
    }
}
