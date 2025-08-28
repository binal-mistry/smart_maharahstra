using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class ProjectDocumentModel
    {
        public int id { get; set; }
        public string documenttype { get; set; }
        public string documenttypelocal { get; set; }
        public string title { get; set; }
        public string titlelocal { get; set; }
        public string name { get; set; }
        public string namelocal { get; set; }
        public string number { get; set; }
        public string numberlocal { get; set; }
        public string date { get; set; }
        public string datelocal { get; set; }
        public string keyword { get; set; }
        public string keywordlocal { get; set; }
        public string biddocument { get; set; }
        public string biddocumentlocal { get; set; }
        public string userId { get; set; }
        public bool isactive { get; set; }

        public bool? isenable { get; set; }
    }
}
