using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriDataConnectModuleAPI
{
    public class SchemeDesignModel
    {
        public int id { get; set; }
        public string schemename { get; set; }
        public string schemedate { get; set; }
        public string userid { get; set; }
        public List<SchemeTemplate> schemeatemplate { get; set; }
        public List<SchemeTemplate> schemebtemplate { get; set; }
        public List<SchemeTemplate> schemectemplate { get; set; }
    }

    public class SchemeTemplate
    {
        public int id { get; set; }
        public string labelname { get; set; }
        public bool isparent { get; set; }
        public string type { get; set; }
        public bool status { get; set; }
        public List<ChildTemplate> childcolumnlist { get; set; }
    }
    public class ChildTemplate
    {
        public int id { get; set; }
        public int parentid { get; set; }
        public string labelname { get; set; }
        public bool isparent { get; set; }
        public string type { get; set; }
        public bool status { get; set; }

    }
}
