using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class GeneralPublicationMasterModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public string namelocal { get; set; }
        public int number { get; set; }
        public int numberlocal { get; set; }
        public string discription { get; set; }
        public string discriptionlocal { get; set; }
        public string classification { get; set; }
        public string classificationlocal { get; set; }
        public string month { get; set; }
        public string monthlocal { get; set; }
        public string year { get; set; }
        public string yearlocal { get; set; }
        public string biddocument { get; set; }
        public string biddocumentlocal { get; set; }
        public string userId { get; set; }
        public bool isactive { get; set; }
        public bool? isenable { get; set; }

    }
}
