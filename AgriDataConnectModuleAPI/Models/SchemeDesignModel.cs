using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriDataConnectModuleAPI
{
    public class SchemeDesignModel
    {
        public int id { get; set; }
        public int chk { get; set; }
        public string schemename { get; set; }
        public string schemedate { get; set; }
        public string userid { get; set; }
        public string schemetemplatetype { get; set; }
        public int schemeatemplateid { get; set; }
        public int schemebtemplateid { get; set; }
        public int schemectemplateid { get; set; }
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
        public int? parentid { get; set; }
        public string labelname { get; set; }
        public bool isparent { get; set; }
        public string type { get; set; }
        public bool status { get; set; }

    }
    public class SchemeTemplatedataModel
    {
        public int chk { get; set; }
        public List<schemetempdata> schemeatempdatalist { get; set; }
        public List<schemetempdata> schemebtempdatalist { get; set; }
        public List<schemetempdata> schemectempdatalist { get; set; }
        public string userid { get; set; }
    }

    public class schemetempdata
    {
        public int id { get; set; }
        public int schemedesignmasterid { get; set; }
        public int schemeatemplatemasterid { get; set; }
        public string fielddata { get; set; }
        //public bool status { get; set; }
        public int sequence { get; set; }
    }
    public class SchemeModel
    {
        public int id { get; set; }
        public int chk { get; set; }
        public int schemedesignmasterid { get; set; }
        public string assigntousers { get; set; }
        public string startdate { get; set; }
        public string enddate { get; set; }
        public string userid { get; set; }
        public bool isactive { get; set; }
    }
}
