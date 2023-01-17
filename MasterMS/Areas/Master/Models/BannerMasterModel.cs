using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class BannerMasterModel
    {
        public Int64 bannerId { get; set; }
        public string banneimage { get; set; }
        public string bannerimagelocal { get; set; }
        public string imagetitle { get; set; }
        public string imagetitlelocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }

    }
}
