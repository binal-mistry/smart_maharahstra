using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOFirDetailModel
    {
        public int? chk { get; set; }
        public int? id { get; set; }
        public string cbocode { get; set; }       
        public int piu { get; set; }
        public int riu { get; set; }
        public int diu { get; set; }
        public string directorname { get; set; }
        public string contactno { get; set; }
        public string proposedcost { get; set; }
        public string approvedcost { get; set; }
        public string isfirregistered { get; set; }
        public string firfile { get; set; }
        public string fircomplain { get; set; }
        public int proposedaction { get; set; }
        public string recoveryrelatedaction { get; set; }
        public string userid { get; set; }

        public bool ishold { get; set; }

    }
    public class DIUWiseCBOFirDetailModel
    {
        public int? chk { get; set; }
        public int? id { get; set; }
        public int? diu { get; set; }
        public string userid { get; set; }
        public string usertype { get; set; }
        public CBOFirDetailModel CBOFirDetailModel { get; set; }
    }
}
