using FinanceModule.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Interface
{
    public interface IAuditModule
    {
        Result<string> GetAuditOfficeMasterData(AuditOfficeMaster obj);
        Result<DataTable> AddAuditOfficeMasterData(AuditOfficeMaster obj);
        Result<DataTable> UpdateAuditOfficeMasterData(AuditOfficeMaster obj);
        Result<DataTable> DeleteAuditOfficeMasterData(AuditOfficeMaster obj);
        Result<string> GetOfficeMasterData(OfficeMaster obj);
        Result<DataTable> AddOfficeMasterData(OfficeMaster obj);
        Result<DataTable> UpdateOfficeMasterData(OfficeMaster obj);
        Result<DataTable> DeleteOfficeMasterData(OfficeMaster obj);
        Result<string> GetAccountCenterMasterData(AccountCenterMaster obj);
        Result<DataTable> AddAccountCenterMasterData(AccountCenterMaster obj);
        Result<DataTable> UpdateAccountCenterMasterData(AccountCenterMaster obj);
        Result<DataTable> DeleteAccountCenterMasterData(AccountCenterMaster obj);
        Result<string> GetOfficeSectionMasterData(OfficeSectionMaster obj);
        Result<DataTable> AddOfficeSectionMasterData(OfficeSectionMaster obj);
        Result<DataTable> UpdateOfficeSectionMasterData(OfficeSectionMaster obj);
        Result<DataTable> DeleteOfficeSectionMasterData(OfficeSectionMaster obj);
        Result<string> GetAuditScheduleData(AuditSchedule obj);
        Result<DataTable> InsertAuditScheduleData(AuditSchedule obj);
        Result<DataTable> UpdateAuditScheduleData(AuditSchedule obj);
        Result<string> GetAuditParaData(AuditSchedule obj);
        Result<string> GetAuditParaTempData(AuditParaTemp obj);
        Result<DataTable> ProcessAuditParaData(AuditParaTemp obj);
        Result<string> GetUploadFailedData(AuditParaTemp obj);
        Result<DataTable> AddReassignData(AuditParaReassign obj);
        Result<string> GetClarificationDetailsData(AuditParaClarificationData obj);
        Result<string> GetAuditorAuthorizationData(AuditAuthorization obj);
        Result<DataTable> UpdateAuditorAuthorization(AuditAuthorization obj);
        Result<string> GetComplianceCertificateData(ComplianceCertificate obj);
        Result<DataTable> DeleteComplianceCertificateData(ComplianceCertificate obj);
        Result<DataTable> UpdateAuditParaLock(AuditPara obj);
        Result<string> GetViewAuditCount(CommonAuditModel obj);
        Result<DataTable> GetAuditSectionList();
        Result<string> GetNodClarificationData(AuditParaClarificationNODData obj);
        Result<string> GetViewComplianceData(AuditParaCompliance obj);
        Result<string> GetAuditActivityRoadmapData(AuditActivityRoadmap obj);
        Result<string> GetComplianceWiseAuditReport(AuditReport obj);
        Result<string> GetSectionWiseAuditReportData(AuditReport obj);
        Result<string> GetCommonDashboardData(AuditCommonDashboard obj);
        Result<string> GetAuditParaDetailCenterWise(AuditReport obj);
        Result<DataTable> GetPIUsList();
        Result<string> GetAuditeeSectionCount(AuditCommonDashboard obj);
        Result<string> GetAuditCategoryCount(AuditCommonDashboard obj);
        Result<string> GetMaxAuditParaCount(AuditCommonDashboard obj);
        Result<string> GetAuditAmtVSCompliedAmt(AuditCommonDashboard obj);
        Result<string> GetAuditParavsCompliance(AuditCommonDashboard obj);
        Result<string> GetAuditParaCount(AuditCommonDashboard obj);
        Result<string> GetBoxDetails(AuditCommonDashboard obj);
        Result<string> GetAuditAccountCenterListForPIU(CommonAuditModel obj);
        Result<string> GetNodComplianceData(AuditParaClarificationNODData obj);
        Result<string> GetAuditParaDetailSectionWise(AuditReport obj);
        Result<string> DeleteAuditPara(AuditPara obj);
        Result<string> GetAuditQuaterList(AuditPara obj);
        Result<string> TrashAuditPara(AuditPara obj);
        Result<string> GetAuditorUserDetail();
        Result<string> GetDistrictWiseAuditParaCount(AuditCommonDashboard obj);
    }
}
