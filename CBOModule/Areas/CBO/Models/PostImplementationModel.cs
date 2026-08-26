using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class PostImplementationModel
    {
        public int id { get; set; }
        public string description { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string cbouserid { get; set; }

        public int? yearid { get; set; }
        public string userid { get; set; }
        public string date { get; set; }
        public bool? isfinancedetailavailable { get; set; }
        public List<MarketLinkageMapDetail> MarketLinkageMapDetail { get; set; }
        public List<FinanceDetail> FinanceDetail { get; set; }
        public List<FarmerReachDetail> FarmerReachDetails { get; set; }
        public List<MarketLinkageCMADetail> MarketLinkageCMADetail { get; set; }
        public List<EmploymentGenerationDetail> EmploymentGenerationDetails { get; set; }
        public List<CSATechnologyDetail> CSATechnologyDetail { get; set; }
        public List<GHGGoatRearingDetails> ghgGoatRearingDetails { get; set; }
        public List<CSATechnologyAdoptedModel> csaTechnologyAdoptedDetails { get; set; }
        public List<PPWarehouseDetail> pPWarehouseDetails { get; set; }
        public List<DecentralizedWarehousingDetails> DecentralizedWarehousingDetails { get; set; }
        public List<CIIFormDetail> CIIFormDetails { get; set; }
        public string loginuserid { get; set; }
        public bool? isquarterly { get; set; }
    }
    public class MarketLinkageMapDetail
    {
        public int? marketlinkagemasterid { get; set; }
        public int? masterid { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string date { get; set; }
        public string monthremark { get; set; }
        public int? marketlinkagedetailid { get; set; }
        public string response { get; set; }
        public int? cropid { get; set; }
        public int? mltypeid { get; set; }

    }
    public class FinanceDetail
    {
        public int financemasterid { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string monthremark { get; set; }
        public string monthremark2 { get; set; }
        public string monthremark3 { get; set; }
        public string monthremark4 { get; set; }
        public string monthremark5 { get; set; }
        public int financedetailid { get; set; }
        public string date { get; set; }
    }
    public class FarmerReachDetail
    {
        public int farmerreachmasterid { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string monthremark { get; set; }
        public int farmerreachdetailid { get; set; }
        public string date { get; set; }
    }
    public class MarketLinkageCMADetail
    {
        public int marketlinkagecmamasterid { get; set; }
        public int? month { get; set; }
        public int year { get; set; }
        public string monthremark { get; set; }
        public string date { get; set; }
        public string response { get; set; }
        public int marketlinkagecmadetailid { get; set; }
    }
    public class EmploymentGenerationDetail
    {
        public int empgenerationmasterid { get; set; }
        public int? month { get; set; }
        public int year { get; set; }
        public bool? isparent { get; set; }
        public string monthremark { get; set; }
        public int empgenerationdetailid { get; set; }
        public string date { get; set; }
        public List<List<categoryModel>> categoryData { get; set; }
    }
    public class EmploymentGenerationDetailModel
    {
        public int empgenerationmasterid { get; set; }
        public int? empgenerationdetailid { get; set; }
        public int? year { get; set; }
        public int? month { get; set; }
        public string response { get; set; }
        public string cbouserid { get; set; }
        public string createdby { get; set; }
    }
    public class EmploymentGenerationObjectModel
    {
        public int? check { get; set; }
        public string description { get; set; }
        public int? year { get; set; }
        public int? month { get; set; }
        public string cbouserid { get; set; }
        public string userid { get; set; }
        public List<EmploymentGenerationDetailModel> EmploymentGenerationDetails { get; set; }
    }
    public class categoryModel
    {
        public int empgenerationmasterid { get; set; }
        public int? month { get; set; }
        public int year { get; set; }

        public string monthremark { get; set; }
        public int empgenerationdetailid { get; set; }
        public int categoryid { get; set; }
        public int subcategoryid { get; set; }
        public string date { get; set; }
        public List<categoryDetailModel> categoryDetailModel { get; set; }
    }
    public class categoryDetailModel
    {
        public int empgenerationmasterid { get; set; }
        public int? month { get; set; }
        public int year { get; set; }

        public string monthremark { get; set; }
        public int empgenerationdetailid { get; set; }
        public int categorydetailid { get; set; }
    }

    public class CSATechnologyDetail
    {
        public int csatechnologymasterid { get; set; }
        public string csatechnologyresponse { get; set; }
        public int csatechnologydetailid { get; set; }
        public string date { get; set; }
        public int? month { get; set; }
        public int? year { get; set; }
        public string userid { get; set; }
        public string districtuserids { get; set; }
    }
    public class MarketinkageType
    {
        public string Text { get; set; }
        public int Value { get; set; }
    }
    public class GHGGoatRearingDetails
    {
        public int ghggoatrearingmasterid { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public int? yearid { get; set; }
        public string response { get; set; }
        public int ghggoatrearingdetailsid { get; set; }
        public string date { get; set; }
    }
    public class PostImplementationReport
    {
        public int? month { get; set; }
        public int? year { get; set; }
        public string userid { get; set; }
        public string fromyear { get; set; }
        public string frommonth { get; set; }
        public string toyear { get; set; }
        public string tomonth { get; set; }
        public int? approvedSubProject { get; set; }
        public int? crop { get; set; }

        public int? check { get; set; }

        public string piu { get; set; }
        public string riu { get; set; }
        public string diu { get; set; }
    }
    public class CSAUserDetailModel
    {
        public string registrationid { get; set; }
        public string district { get; set; }
        public string talukaname { get; set; }
        public string villagename { get; set; }
        public string responsiblemanager { get; set; }
        public string responsiblemanagermobile { get; set; }
        public int farmerdetail { get; set; }
        public string cboname { get; set; }
        public string userid { get; set; }
        public string cbocode { get; set; }
    }

    public class GHGvaluechainReport
    {
        public int? month { get; set; }
        public int? year { get; set; }
        public string createdby { get; set; }
    }

    public class CSATechnologyAdoptedModel
    {
        public int csatechnologyid { get; set; }
        public string cbomember { get; set; }
        public string csaarea { get; set; }
        public int month { get; set; }
        public int year { get; set; }
    }

    public class PPWarehouseDetail
    {
        public int ppwarehousemasterid { get; set; }
        public int? month { get; set; }
        public int year { get; set; }
        public string monthremark { get; set; }
        public int ppwarehousedetailid { get; set; }
    }
    
    public class DecentralizedWarehousingDetails
    {
        public int DecentralizedWarehousingmasterid { get; set; }
        public int? month { get; set; }
        public int year { get; set; }
        public string monthremark { get; set; }
        public int DecentralizedWarehousingdetailid { get; set; }
    }


    public class CIIFormDetail
    {
        public int ciiformmasterid { get; set; }
        public string response { get; set; }
        public int ciiformdetailid { get; set; }
        public string date { get; set; }
        public int? month { get; set; }
        public int? year { get; set; }
        public string userid { get; set; }
        
    }

    #region new MnE changes mobile

    public class FinanceModel
    {
        public int id { get; set; }
        public string srno { get; set; }
        public  string description { get; set; }
        public string monthremark { get; set; }
        
    }

    public class FarmerReachModel
    {
        public int id { get; set; }
        public string srno { get; set; }
        public string description { get; set; }
        public string monthremark { get; set; }
        public int? parentid { get; set; }
        public bool isvalue { get; set; }

    }

    public class MneModel
    {
        public int yearid { get; set; }
        public int monthid { get; set; }
        public string userid { get; set; }
    }

    public class CSATechnologiesDetails
    {
        public int id { get; set; }
        public string description { get; set; }
        public string response { get; set; }

    }

    public class TechnologyAdoptedDetail
    {
        public int id { get; set; }
        public string description { get; set; }
        public string response { get; set; }
        public string response1 { get; set; }

    }

    public class CSATechnologyModel
    {
        public List<CSATechnologiesDetails> cSATechnologiesDetails { get; set; }
        public List<TechnologyAdoptedDetail> technologyAdoptedDetails { get; set; }
    }

    public class PPWarehouseModel
    {
        public int id { get; set; }
        public string srno { get; set; }
        public string description { get; set; }
        public string monthremark { get; set; }
    }

    public class CIIFormModel
    {
        public int id { get; set; }
        public string description { get; set; }
        public string response { get; set; }

    }
    public class SubProject
    {
        public int Id { get; set; }
        public string Value { get; set; }
    }

    public class DatsModel
    {
        public int id { get; set; }
        public string nameofdats { get; set; }
        public string contactname { get; set; }
        public string email { get; set; }
        public string mobilenumber { get; set; }

    }

    public class MarketLinkageCMAModel
    {
        public int id { get; set; }
        public string srno { get; set; }
        public string description { get; set; }
        public string monthremark { get; set; }
    }

    public class RenewableEnergyModel
    {
        public int id { get; set; }
        public string description { get; set; }
        public string monthremark { get; set; }
    }

    public class EmploymentGenerationModel
    {
        public int id { get; set; }
        public string srno { get; set; }
        public string description { get; set; }
        public bool isparent { get; set; }
        public int? parentid { get; set; }

        public string response { get; set; }
        public bool isvalue { get; set; }
    }

    public class MarketLinkagePPMapModel
    {
        public int masterid { get; set; }
        public int sequence { get; set; }
        public int sectionid { get; set; }
        public string srno { get; set; }
        public string description { get; set; }
        public bool isparent { get; set; }
        public bool isvalue { get; set; }
        public bool iscropfield { get; set; }
        public bool isbuyerexportermarketfield { get; set; }
        public string response { get; set; }
        public int? cropid { get; set; }
        public int? mltypeid { get; set; }

    }

    #endregion
}
