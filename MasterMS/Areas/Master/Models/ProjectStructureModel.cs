using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class ProjectStructureModel
    {
        public int id { get; set; }
        public string category { get; set; }
        public string categorylocal { get; set; }
        public string description { get; set; }
        public string descriptionlocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        public string lang { get; set; }
        public bool? isenable { get; set; }
    }
}
