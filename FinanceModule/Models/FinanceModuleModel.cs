using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Models
{
    public class FinanceModuleModel
    {
        public int? check { get; set; }
        public string UserId { get; set; }
        public int? componentid { get; set; }
        public string componentname { get; set; }
        public int? subcomponentid { get; set; }
        public string subcomponentname { get; set; }
        public int? activityid { get; set; }
        public string activityname { get; set; }
        public int? subactivityid { get; set; }
        public string subactivityname { get; set; }
        public string costtableactivity { get; set; }
        public int? objectcode { get; set; }
        public int? categoryid { get; set; }
        public int? physicaltarget { get; set; }
        public int? financialtarget { get; set; }
        public int? physicalachievements { get; set; }
        public int? financialachievements { get; set; }
        public bool isHeader { get; set; }
        public string financeyear { get; set; }
        public int? month { get; set; }
        public int? CostDataId { get; set; }
        public string RoleId { get; set; }
        public int? OrgId { get; set; }
    }

    public class FinanceModuleModelUpdate
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public List<CostDataUpdateModel> financeModuleModels { get; set; }
        public List<FinanceModuleModel> financeModuleModelsNew { get; set; }
        public string SelectedFinancialYear { get; set; }
        public int SelectedMonth { get; set; }
        public int OrgId { get; set; }
        public string AchDataDate { get; set; }
    }

    public class CostDataUpdateModel
    {
        public int? componentid { get; set; }
        public int? subactivityid { get; set; }
        public string costtableactivity { get; set; }
        public decimal physicalachievements { get; set; }
        public decimal financialachievements { get; set; }
        public int? CostDataId { get; set; }
    }

    public class ViewPFAchievementModel
    {
        public int Check { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public int OrgId { get; set; }
        public string OrgId_New { get; set; }
        public string FinancialYear { get; set; }
        public int? Month { get; set; }
        public int? Achievement { get; set; }
        public int FromYear { get; set; }
        public int FromMonth { get; set; }
        public int ToYear { get; set; }
        public int ToMonth { get; set; }
        public string SelectedMonth { get; set; }
        public string TotalMonths { get; set; }
        public string TotalFinancialYear { get; set; }
    }

    public class ActivityTrailReportModel{
        public int? check { get; set; }
        public int accountCenter { get; set; }
        public string componentName { get; set; }
        public string financialYear { get; set; }

    }

    public class ActivityTrailDetailReportModel
    {
        public int? check { get; set; }
        public int? accountcenter { get; set; }
        public string componentname { get; set; }
        public string financeyear { get; set; }
        public int? month { get; set; }
        public string type { get; set; }
        public string roleId { get; set; }
        public string level { get; set; }
    }

    public class CostActivityTrailModel
    {
        public int physical { get; set; }
        public int finance { get; set; }
        public int both { get; set; }
        public string level { get; set; }
        public int sequence { get; set; }
    }

    #region Models For Telly Integration
    public class FinanceModuleModel_Telly
    {
        public int? check { get; set; }
        public string UserId { get; set; }
        public int? componentid { get; set; }
        public string componentname { get; set; }
        public int? subcomponentid { get; set; }
        public string subcomponentname { get; set; }
        public int? activityid { get; set; }
        public string activityname { get; set; }
        public int? subactivityid { get; set; }
        public string subactivityname { get; set; }
        public string costtableactivity { get; set; }
        public int? objectcode { get; set; }
        public int? categoryid { get; set; }
        public int? physicaltarget { get; set; }
        public int? financialtarget { get; set; }
        
        [RegularExpression(@"[0-9]$", ErrorMessage = "Enter only Numbers")]
        public int? physicalachievements { get; set; }

        [RegularExpression(@"[0-9]$", ErrorMessage = "Enter only Numbers")]
        public int? financialachievements { get; set; }
        public bool isHeader { get; set; }
        public string financeyear { get; set; }
        public int? month { get; set; }
        public int? CostDataId { get; set; }
        public string RoleId { get; set; }
        public int? OrgId { get; set; }
    }

    public class FinanceModuleModelUpdate_Telly
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public List<CostDataUpdateModel_Telly> financeModuleModels { get; set; }
        public List<FinanceModuleModel_Telly> financeModuleModelsNew { get; set; }
        public string SelectedFinancialYear { get; set; }
        public int SelectedMonth { get; set; }
        public int OrgId { get; set; }
        public string AchDataDate { get; set; }
    }

    public class CostDataUpdateModel_Telly
    {
        public int? componentid { get; set; }
        public int? subactivityid { get; set; }
        public string costtableactivity { get; set; }
        public decimal physicalachievements { get; set; }
        public decimal financialachievements { get; set; }
        public int? CostDataId { get; set; }
    }
    public class FinanceModuleModelUpdateTelly
    {
        public int? check { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public List<CostDataUpdateModelTelly> financeModuleModels { get; set; }
        //public List<FinanceModuleModel_Telly> financeModuleModelsNew { get; set; }
        //public string SelectedFinancialYear { get; set; }
        //public int SelectedMonth { get; set; }
        //public int OrgId { get; set; }
        //public string AchDataDate { get; set; }
    }
    public class CostDataUpdateModelTelly
    {
        public string groupcode { get; set; }
        public string achdatadate { get; set; }
        public decimal financialachievements { get; set; }
        public string entryno { get; set; }
        public string entrytype { get; set; }
        public string uniqueid { get; set; }
        public string ledgername { get; set; }
        public string groupname { get; set; }
        public string companycode { get; set; }
    }

    public class TallyResponse
    {
        public List<TallyErrorModel> Success { get;set; }
        public List<TallyErrorModel> Error { get;set; }
    }
    public class TallyErrorModel
    {
        public string groupcode { get; set; }
        public string entryno { get; set; }
        public string uniqueid { get; set; }
        public string ledgername { get; set; }
        public string response { get; set; }
    }
    public class ViewExpenditureTallyModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public int? accountcenterid { get; set; }
        public int? loginuseraccountcenterid { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
    }
    public class AccountCenterListWebFormTallyModel
    {
        public int check { get; set; }
        public string userid { get; set; }
        public string rolename { get; set; }
        public int? loginuseraccountcenterid { get; set; }
    }
    public class ViewPFAchievementModelTally
    {
        public int Check { get; set; }
        public string UserId { get; set; }
        public DateTime fromdate { get; set; }
        public DateTime todate { get; set; }
        public int? accountcenterid { get; set; }
        public string accountcentername { get; set; }
        public string roleid { get; set; }
    }
    public class ViewActivityUnitWiseReportTally
    {
        public int Check { get; set; }
        public string UserId { get; set; }
        public int accountcenterid { get; set; }
        public DateTime fromdate { get; set; }
        public DateTime todate { get; set; }
        public int usertypeids { get; set; }
        public int componenttypeids { get; set; }
    }
    public class ActivityPregressReportData
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public List<ActivityProgressReportLstData> ActivityProgressReportLstData { get; set; }
    }
    public class ActivityProgressReportLstData
    {
        public int? subactivityid { get; set; }
        public string activityname { get; set; }
        public string SubComponentName { get; set; }
        public string subactivityname { get; set; }
        public string financialachievementinlacs { get; set; }
        public int? physicaltargetno { get; set; }
        public int? financialtarget { get; set; }
        public string UserId { get; set; }
        public string roleid { get; set; }
        public int accountcenterid { get; set; }
        public int orgstructureid { get; set; }
        public string remark { get; set; }
        public string actualphyachievement { get; set; }
    }
    public class TallyAccountCenterStatusData
    {
        public int chk { get; set; }
        public int? piu { get; set; }
        public int? riu { get; set; }
        public int? diu { get; set; }
        public int? accountcenterid { get; set; }
    }
    #endregion

    public class FinanceReportData
    {
        public int? accountcenterid { get; set; }
        public int? usertypeid { get; set; }
        public string financialyear { get; set; }
    }
}
