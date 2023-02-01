using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class MouMasterModel
    {
        public int moutypeid { get; set; }
        public string corporatepartnername { get; set; }
        public string department { get; set; }
        public string briefdetais { get; set; }
        public string docupload { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
    }
}
