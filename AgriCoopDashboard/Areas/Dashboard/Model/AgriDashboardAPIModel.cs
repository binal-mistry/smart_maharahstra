using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Model
{
    public class AgriDashboardAPIModel
    {
        public int id { get; set; }
        public int chk { get; set; }
        public string year { get; set; }
        public string season { get; set; }
        public string district { get; set; }
    }
    public class ClsTokeninfo
    {

        public string refresh_Token { get; set; }
        public string access_Token { get; set; }
        public string realm_id { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string grant_type { get; set; }
    }
    public class SoilHealthCardAPIModel
    {
        public string aadharnumber { get; set; }
        public string districtCode { get; set; }
        public string email { get; set; }
        public string farmerName { get; set; }
        public string phone { get; set; }
        public string stateCode { get; set; }
        public string villageCode { get; set; }
        public int blockCode { get; set; }
        public string farmerId { get; set; }
        public int subDistrictCode { get; set; }

    }
    public class SHCFarmerAPIModel
    {
        public int blockCode { get; set; }
        public int districtCode { get; set; }
        public string farmerId { get; set; }
        public string stateCode { get; set; }
        public int subDistrictCode { get; set; }
        public int villageCode { get; set; }

    }

    public class PDMCAPIModel
    {
        public int SurveyUserCode { get; set; }
        public int blockCode { get; set; }
        public int districtCode { get; set; }
        public int orgTypeCode { get; set; }
        public int schemeCode { get; set; }
        public string stateCode { get; set; }
        public int subDistrictValue { get; set; }
        public int villageCode { get; set; }

    }
    public class HTTPRequestModel
    {
        public string URL { get; set; }
        public string MethodType { get; set; }
        public List<KeyValuePair<string, string>> Header { get; set; }
    }
    public class TestLabData
    {
        public int stLid { get; set; }
        public string farmerName { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string farmerAddress { get; set; }
        public string labType { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string stateName { get; set; }
        public string createdate { get; set; }
        public string testCenterName { get; set; }
        public string districtName { get; set; }
        public string schemeName { get; set; }
        public string surveyNo { get; set; }
        public string subDistrictName { get; set; }
        public string activityType { get; set; }
        public string blockName { get; set; }
        public string farmerID { get; set; }
        public string finYear { get; set; }
        public string cropName { get; set; }
        public string cropVarietyName { get; set; }
        public string seasonName { get; set; }
        public string attPath { get; set; }
        public string villageName { get; set; }
        public string createdOn { get; set; }
        public List<farmerCropDetailsExtsList> farmerCropDetailsExtsList { get; set; }
        public List<farmerCropSurveyImageList> farmerCropSurveyImageList { get; set; }
    }
    public class farmerCropDetailsExtsList
    {
        public string finYear { get; set; }
        public string cropName { get; set; }
        public string cropVarietyName { get; set; }
        public string seasonName { get; set; }
    }
    public class farmerCropSurveyImageList
    {
        public string attPath { get; set; }
        public string surveyorLat { get; set; }
        public string surveyorLong { get; set; }
    }
    public class SoilTestLabData
    {
        public List<TestLabData> dataContent { get; set; }
    }

    public class SHCFarmerDetail
    {
        public string farmerId { get; set; }
        public string coordinatesLatitude { get; set; }
        public string coordinateslogitude { get; set; }
    }

    public class SoilSHCFarmerData
    {
        public List<SHCFarmerDetail> data { get; set; }
    }
    public class Farmer
    {
        public string farmerId { get; set; }
    }

    public class SoilSHCDetail
    {
        public List<SHCDDataByFarmerId> data { get; set; }
    }
    public class SHCDDataByFarmerId
    {
        public string schemeName { get; set; }
        public string surveyNo { get; set; }
        public string stateName { get; set; }
        public string districtName { get; set; }
        public string villageName { get; set; }
        public string farmerName { get; set; }
        public string farmerAddress { get; set; }
        public string soilColor { get; set; }
        public string soilTexture { get; set; }
        public string soilStatus { get; set; }
        public string resultsPH { get; set; }
        public string coordinatesLatitude { get; set; }
        public string coordinatesLongitude { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string fertilizerName { get; set; }
        public string farmerID { get; set; }
        public List<fertilizerRecommendation> fertilizerRecommendation { get; set; }

    }

    public class fertilizerRecommendation
    {
        public string fertilizerName { get; set; }
    }

    public class soilDashboardData
    {
        public int chk { get; set; }
        public string schemename { get; set; }
        public string district { get; set; }
        public string taluka { get; set; }
        public string village { get; set; }

    }
    public class soilDashboardFilterData
    {
        public int? stateCode { get; set; }
        public int? districtcode { get; set; }
        public int? subdistrictcode { get; set; }
        public int? blockcode { get; set; }

    }
    public class filterData
    {
        public int? stateCode { get; set; }
        public List<ditrictData> dataContent { get; set; }
    }
    public class ditrictData
    {
        public int districtCode { get; set; }
        public string districtName { get; set; }
    }
    public class SubDistrictLstData
    {
        public int? districtcode { get; set; }
        public List<subDitrictData> dataContent { get; set; }
    }
    public class subDitrictData
    {
        public int subDistrictCode { get; set; }
        public string subDistrictName { get; set; }
    }
    public class talukatLstData
    {
        public int? districtcode { get; set; }
        public int? subdistrictcode { get; set; }
        public List<talukaData> dataContent { get; set; }
    }
    public class talukaData
    {
        public int blockCode { get; set; }
        public string blockName { get; set; }
    }
    public class villageLstData
    {
        public int? blockcode { get; set; }
        public List<villageData> dataContent { get; set; }
    }
    public class villageData
    {
        public int villageCode { get; set; }
        public string villageName { get; set; }
    } 

    public class TallyDashboardData
    {
        public int chk { get; set; }
        public int accountcenterid { get; set; }
        public int component { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
    }

    public class ERMSDashboardModel
    {
        public string stateCode{ get; set; }
        public string districtCode { get; set; }
        public int? pageNumber { get; set; }
        public int? pageSize { get; set; }
        public string fy { get; set; }
        public string month{ get; set; }
        public string mprType { get; set; }
    }
    public class ManPowerPaymentModel
    {
        public string stateCode { get; set; }
        public string districtCode { get; set; }
        public int? pageNumber { get; set; }
        public int? pageSize { get; set; }
        public string inputType { get; set; }
    }
    public class AuthorizationData
    {
        public string username { get; set; }
        public string password { get; set; }
    }
    public class AuthToken
    {
        public string token { get; set; }
    }
    public class MaharainModel
    {
        public int chk { get; set; }
        public string district { get; set; }
        public string date { get; set; }
        public string month_year { get; set; }
    }
    public class NHMModel
    {
        public int chk { get; set; }
        public string scheme { get; set; }
        public string component { get; set; }
        public string subcomponent { get; set; }
        public string type { get; set; }
        public string caste { get; set; }
    }
}
