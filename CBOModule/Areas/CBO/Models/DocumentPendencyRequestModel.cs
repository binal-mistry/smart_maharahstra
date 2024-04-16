using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class DocumentPendencyRequestModel
    {
        public int chk { get; set; }
        public int formId { get; set; }
        public string roleId { get; set; }
        public string roleName { get; set; }
        public int duration { get; set; }
        public string diu { get; set; }
        public string riu { get; set; }
        public string piu { get; set; }
        public string pcmu { get; set; }
    }
}
