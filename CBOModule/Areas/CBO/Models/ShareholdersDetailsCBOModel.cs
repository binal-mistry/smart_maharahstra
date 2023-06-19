using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class ShareholdersDetailsCBOModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public List<shareholdersdetailscbomaster> shareholdersdetailscbomasters { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
    }

    public class shareholdersdetailscbomaster
    {

        public int shareholdersdetailscbomasterid { get; set; }
        public int totalnoshareholders { get; set; }
        public bool male { get; set; }
        public bool female { get; set; }
        public string scheduledcastes { get; set; }
        public string scheduledtribes { get; set; }
        public string marginalfarmers { get; set; }
        public string smallfarmers { get; set; }
        public string mediumfarmer { get; set; }
        public string bigfarmers { get; set; }
        public string tenants { get; set; }
        public string landless { get; set; }
        public bool isactive { get; set; }
        public int totalmale { get; set; }
        public int totalfemale { get; set; }
        public string cbonumber { get; set; }
    }
}
