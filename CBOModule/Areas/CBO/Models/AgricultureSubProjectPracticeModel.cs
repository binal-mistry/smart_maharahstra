using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class AgricultureSubProjectPracticeModel
    {
        public string userid { get; set; }
        public string sectionname { get; set; }
        public string name { get;set;}
        public string unit { get;set;}
        public List<AgricultrureSubprojectDetail> AgricultrureSubprojectDetail { get; set; }
    }
    public class AgricultrureSubprojectDetail
    {
        public int subprojectpracticeid { get; set; }
        public string subprojectcondition { get; set; }
        public string achievedtarget { get; set; }
        public int subprojectactivitiesid { get; set; }
    }
}
