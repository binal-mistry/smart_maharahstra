using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class GuideLineModel
    {
        public int id { get; set; }
        public string coverphoto { get; set; }
        public string coverphotolocal { get; set; }
        public string title { get; set; }
        public string titlelocal { get; set; }
        public string publicationcode { get; set; }
        public string publicationcodelocal { get; set; }
        public string publicationdate { get; set; }
        public string publicationdatelocal { get; set; }
        public string biddoc { get; set; }
        public string biddoclocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        public string lang { get; set; }
        public int? sequence { get; set; }
        public bool? isenable { get; set; }
    }
}
