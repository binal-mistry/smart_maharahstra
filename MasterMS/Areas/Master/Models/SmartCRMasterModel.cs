using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class SmartCRMasterModel
    {
        public int id { get; set; }
        public string crname { get; set; }
        public string crdate  {get;set;}
        public string departmentname { get; set; }
        public string crrequestedmail { get; set; }
        public string crsigneddoc { get; set; }
        public string userid { get; set; }
    }
}
