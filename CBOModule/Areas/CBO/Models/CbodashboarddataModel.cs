using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CbodashboarddataModel
    {
        public int checkid { get; set; }
        public string userid { get; set; }
        public int? year { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string registrationid { get; set; }
        public string district { get; set; }
        public int? taluka { get; set; }
        public int? village { get; set; }
        public bool? isactive { get; set; }
        public int? agencyid { get; set; }
        public int? formid { get; set; }
        public int? fromformid { get; set; }
        public string riuid { get; set; }
        public string cbonumber { get; set; }
        public int? districtid { get; set; }
        public string statusid { get; set; }
        public string implementingagencyid { get; set; }
        public string form { get; set; }
        public string piuname { get; set; }
        public string fromyear { get; set; }
        public string frommonth { get; set; }
        public string toyear { get; set; }
        public string tomonth { get; set; }
        public string projecttype { get; set; }
    }
    public class ProcurementDistrictWiseCBOReport
    {
        public int chk { get; set; }
        public int districtid { get; set; }
        public string userid { get; set; }
        public string riu { get; set; }
        public string diu { get; set; }
        public string piu { get; set; }
    }
    public class CbodashboarddataMobileModel
    {
        public int checkid { get; set; }
        public int? talukaid { get; set; }
        public int? villageid { get; set; }
        public string districtid { get; set; }
        public string cboname { get; set; }
        public string userid { get; set; }
        public int? pagenumber { get; set; }
        public int? piuid { get; set; }
        public int? riuid { get; set; }
        public int? diuid { get; set; }
    }
    public class cbodetailsmobile
    {
        public string registrationid { get; set; }
        public string district { get; set; }
        public string talukaname { get; set; }
        public string villagename { get; set; }
        public string farmerdetail { get; set; }
        public string responsiblemanager { get; set; }
        public string responsiblemanagermobile { get; set; }
        public string cboname { get; set; }
        public string cbocode { get; set; }
        public int agencyid { get; set; }
        public string userid { get; set; }
        public string actiontakendatetime { get; set; }
        public string villagelatitude { get; set; }
        public string villagelongitude { get; set; }
    }
    public class cbodetailsmobileListModel
    {
        public List<cbodetailsmobile> cbodetailsmobile { get; set; }
    }
}
