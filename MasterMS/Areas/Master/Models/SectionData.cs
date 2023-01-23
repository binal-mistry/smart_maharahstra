using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class SectionDataModel
    {
        public int Id { get; set; }
        public string sectionName { get; set; }
        public string sectionNameLocal { get; set; }
        public bool isActive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
    }
}
