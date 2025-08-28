using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class CommonProjectComponentModel
    {
        public int id { get; set; }
        public int projectcomponentpageid { get; set; }
        public string documentcontent { get; set; }
        public string documentcontentlocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        public string lang { get; set; }
        public bool? isenable { get; set; }
    }
}
