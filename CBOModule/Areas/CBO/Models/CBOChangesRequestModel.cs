using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOChangesRequestModel
    {
        public int chk { get; set; }
        public int? id { get; set; }
        public string cbocode { get; set; }
        public string userid {get;set;}
        public CBOChangesRequestDetail CBOChangesRequestDetail { get; set; }
    }
    public class CBOChangesRequestDetail
    {
        public int? id { get; set; }
        public string cbocode { get; set; }
        public string changesrequestedon { get; set; }
        public string changesrequestedvia { get; set; }
        public string changesrequestedfor { get; set; }
        public string misremark { get; set; }
        public string attachment { get; set; }
        public string changescompletedon { get; set; }
        public string remark { get; set; }
    }
}
