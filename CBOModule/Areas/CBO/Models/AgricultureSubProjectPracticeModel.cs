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

    public class EnvironmentalComplianceMasterDetail
    {
        public string userid { get; set; }
        public string sectionname { get; set; }
        public string name { get; set; }
        public List<EnvironmentalComplianceDetail> EnvironmentalComplianceDetail { get; set; }
    }
    public class EnvironmentalComplianceDetail
    {
        public int environmentalcomplianceid { get; set; }
        public bool? isavailable { get; set; }
        public string remark { get; set; }
        public int complianceactivitiesid { get; set; }
    }
    public class EnvironmentalSafeguardMasterDetail
    {
        public string userid { get; set; }
        public string target { get; set; }
        public List<EnvironmentalSafeguardDetail> EnvironmentalSafeguardDetail { get; set; }
    }
    public class EnvironmentalSafeguardDetail
    {
        public int environmentalsafeguardid { get; set; }
        public string subprojectcondition { get; set; }
        public string targetachieved { get; set; }
        public int safeguardactivitiesid { get; set; }
    }
}
