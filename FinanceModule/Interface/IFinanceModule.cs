using FinanceModule.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GrievanceMS.Areas.Classes.CommonModels;

namespace FinanceModule.Interface
{
    public interface IFinanceModule
    {
        Result<DataTable> GetPFAchievementsDetails(FinanceModuleModel obj);
        //Result<DataTable> UpdatePFAchievementsDetails(FinanceModuleModel obj);
        Result<DataTable> UpdatePFAchievementsDetails(FinanceModuleModelUpdate obj);
        Result<DataTable> ViewPFAchievementData(ViewPFAchievementModel obj);
        Result<DataTable> PFAchievementDataYearlyReport(ViewPFAchievementModel obj);
        Result<DataTable> GetOrganizationStructureList(DropdownModel obj, string authToken, string refreshTokens);
        Result<DataTable> GetRoleList(DropdownModel obj);
        Result<DataTable> GetRIURoleList(DropdownModel obj);
        Result<DataTable> GetPIURoleList(DropdownModel obj);
        Result<string> GetActiveUsersRIU(DropdownModel obj, string authToken, string refreshTokens);
        Result<DataTable> GetCostActivityTrailCount(FinanceModuleModel obj, string authToken);
        Result<DataTable> GetCostActivityTrailDetail(ActivityTrailDetailReportModel obj, string authToken);
        Result<DataTable> GetActivityTrailDetail(ActivityTrailReportModel obj);
        Result<DataTable> GetAccountCenterList();
        Result<DataTable> GetOfficeList();
        Result<DataTable> GetOfficeSectionList();

        #region Reports APIs
        Result<DataTable> GetCommulativeReportData(ViewPFAchievementModel obj);
        Result<DataTable> GetFinancialDataof31And33(ViewPFAchievementModel obj);
        Result<DataTable> GetCumulativeProgressReport(ViewPFAchievementModel obj);
        Result<DataTable> GetHeaderDetails(ViewPFAchievementModel obj);
        Result<DataTable> GetComponentWiseReport(ViewPFAchievementModel obj);
        Result<DataTable> GetUnitWiseReport(ViewPFAchievementModel obj);
        Result<DataTable> GetCategoryWiseReport(ViewPFAchievementModel obj);
        Result<DataTable> GetActivityWiseExpenditureReport(ViewPFAchievementModel obj);
        #endregion

        #region Telly Models
        Result<DataTable> GetSubActivityList(FinanceModuleModel_Telly obj);
        Result<DataTable> InsertUpdatePFAchievementsDetails(FinanceModuleModelUpdate_Telly obj);
        Result<DataTable> InsertUpdateWebformAchievementsDetails(FinanceModuleModelUpdateTelly obj);
        Result<DataTable> GetTallyWebFormData(FinanceModuleModelUpdateTelly obj);
        Result<DataTable> GetViewExpenditureTallyDetails(ViewExpenditureTallyModel obj);
        Result<DataTable> GetAccountCenterListWebFormTally(AccountCenterListWebFormTallyModel obj);
        #endregion
        Result<DataTable> GetUnitWiseReportTally(ViewPFAchievementModel obj);
        Result<DataTable> GetComponentWiseReportTally(ViewPFAchievementModelTally obj);
        Result<DataTable> GetCumulativeProgressReportTally(AccountCenterListWebFormTallyModel obj);
        Result<DataTable> GetCumulativeReportTally(ViewPFAchievementModelTally obj);
        Result<DataTable> GetActivityUnitWiseReportTally(ViewActivityUnitWiseReportTally obj);
        Result<string> GetActivityProgressReport(ViewPFAchievementModelTally obj);
        Result<DataTable> SaveActivityProgressReport(ActivityPregressReportData obj);
        Result<DataTable> GetActivityUnitWiseCombineReportTally(ViewActivityUnitWiseReportTally obj);
        Result<string> GetTallyAccountCenterUpdatedStatusReport(TallyAccountCenterStatusData obj);
        Result<string> GetFinanceReport(FinanceReportData obj);
        Result<DataTable> GetActivityUnitWiseCurrentYearTargetReportTally(ViewActivityUnitWiseReportTally obj);
        Result<string> GetActivityWiseProjectCostVSAchievementReportTally(ViewActivityUnitWiseReportTally obj);
    }
}
