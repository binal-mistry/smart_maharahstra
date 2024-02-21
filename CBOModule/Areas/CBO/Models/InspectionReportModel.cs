using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class InspectionReportModel
    {
        public int id { get; set; }
        public string cboid { get; set; }
        public string photoname { get; set; }
        public string photosize { get; set; }
        public string photolatlong { get; set; }
        public string inspectedby { get; set; }
        public string filename { get; set; }
        public string filesize { get; set; }
        public string remarks { get; set; }
        public string userid { get; set; }

    }

    public class InspectedByListModel
    {
        public int id { get; set; }
        public string name { get; set; }
    }
}
