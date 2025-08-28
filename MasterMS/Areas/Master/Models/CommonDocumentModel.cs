using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class CommonDocumentModel
    {
        public int id { get; set; }
        public int menudetailspageid { get; set; }
        public string documentname { get; set; }
        public string documentnamelocal { get; set; }
        public string filename { get; set; }
        public string filenamelocal { get; set; }
        public bool isallowedmultipalattachment { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        public string lang { get; set; }
        public int? sequence { get; set; }
        public bool? isenable { get; set; }
    }

    public class CBOCornerDataModel
    {
        public int id { get; set; }
        public string documentname { get; set; }
        public string filename { get; set; }
    }
}
