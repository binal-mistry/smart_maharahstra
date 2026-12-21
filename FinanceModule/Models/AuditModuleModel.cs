using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Models
{
    public class AuditModuleModel
    {
    }

    public class AuditOfficeMaster
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public string AuditOfficeName { get; set; }
        public int AccountCenterId { get; set; }
        public string AccountCenterName { get; set; }
        public string Description { get; set; }
    }

    public class OfficeMaster
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public string OfficeName { get; set; }
        public string Description { get; set; }
    }

    public class AccountCenterMaster
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public int OfficeId { get; set; }
        public string OfficeName { get; set; }
        public string AccountCenterName { get; set; }
        public string AccountCenterCode { get; set; }
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
    }

    public class OfficeSectionMaster
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public string ParentRoleId { get; set; }
        public string ChildRoleId { get; set; }
        public string AuditSectionId { get; set; }       
    }

    public class AuditSchedule
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public int id { get; set; }
        public string AuditYear { get; set; }
        public int AuditCenterId { get; set; }
        public string AuditCenterName { get; set; }
        public string AuditStatus { get; set; }
        public int AuditTypeId { get; set; }
        public string AuditType { get; set; }
        public int? AuditQuarterId { get; set; }
        public string AuditQuarter { get; set; }
        public DateTime? AuditPlanDate { get; set; }
        public DateTime? AuditStartDate { get; set; }
        public string AuditRefNo { get; set; }
        public DateTime? AuditCompletedDate { get; set; }
     //   public string AuditOfficeName { get; set; }
    }

    public class AuditPara
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int AccountingCenterId { get; set; }       
        public string filename { get; set; }
        public string filegroup { get; set; }
        public int randomtempno { get; set; }
        public string BillNo { get; set; }
        public int ParaNo { get; set; }
        public string AuditRefNo { get; set; }
        public bool IsLock { get; set; }
        public string LockedBy { get; set; }
        public string UnLockedBy { get; set; }
        public string paratitle { get; set; }
        public string paradescription { get; set; }
        public string auditquarter { get; set; }
    }

    public class AuditParaTemp
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public string auditrefno { get; set; }
        public string filename { get; set; }
        public string filesize { get; set; }
        public string uploaddate { get; set; }
        public int totalrecord { get; set; }
        public int  uploadedsuccessfully { get; set; }
        public int uploadfailed { get; set; }
        public string billno { get; set; }
        public int parano { get; set; }
    }

    public class AuditParaReassign
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int parano { get; set; }
        public string auditrefno { get; set; }
        public string audittitle { get; set; }
        public string auditdescription { get; set; }
        public string currentassignment { get; set; }
        public string severity { get; set; }
      //  public double reassignamount { get; set; }
        public int reassignsectionid { get; set; }
     //   public string reasonforreassign { get; set; }
        public string auditstatus { get; set; }
    }

    public class AuditParaCompliance
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int parano { get; set; }
        public string auditrefno { get; set; }
        public string audittitle { get; set; }
        public string auditdescription { get; set; } 
        public double complianceamount { get; set; }
        public string complianceremarks { get; set; }
        public string compliancedocument { get; set; }
        public string complianceactionnod { get; set; }
        public string complianceremarksnod { get; set; }
        public string compliancedocnod { get; set; }
        public string auditoraction { get; set; }
        public string compliancedetails { get; set; }
        public string compliancedocauditor{ get; set; }
        public string auditstatus { get; set; }
    }

    public class AuditParaClarification
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int parano { get; set; }
        public string auditrefno { get; set; }
        public string audittitle { get; set; }
        public string auditdescription { get; set; }
        public double? clarificationamount { get; set; }
        public string clarificationreason { get; set; }
        public string clarificationdetails { get; set; }   
        public string clarificationdocauditee { get; set; }
        public string clarificationnodaction { get; set; }
        public string clarificationnodremarks { get; set; }
        public string clarificationdocnod { get; set; }
        public string clarificationdoc1auditor { get; set; }
        public string clarification1auditor { get; set; }
        public int? clarificationcount { get; set; }
        public string clarificationdoc2auditor { get; set; }
        public string clarification2auditor { get; set; }
        public string clarificationdoc3auditor { get; set; }
        public string clarification3auditor { get; set; }
        public string auditstatus { get; set; }
    }

    public class AuditParaClarificationData
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int parano { get; set; }
        public string auditrefno { get; set; }
        public string clarificationdoc1auditor { get; set; }
        public string clarification1auditor { get; set; }
        public int? clarificationcount { get; set; }
        public string clarificationdoc2auditor { get; set; }
        public string clarification2auditor { get; set; }
        public string clarificationdoc3auditor { get; set; }
        public string clarification3auditor { get; set; }
    }

    public class AuditAuthorization
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public string registeras { get; set; }
        public string auditortype { get; set; }
        public string organizationname { get; set; }
        public string contactpersonname { get; set; }
        public string designation { get; set; }
        public string emailid { get; set; }
        public string mobilenumber { get; set; }         
        public string isapprove { get; set; }
        public string auditorusername { get; set; }
        public string password { get; set; }
    }

    public class ComplianceCertificate
    {
        public int chk { get; set; }
        public int id { get; set; }
        public string UserId { get; set; }      
        public string audityear { get; set; }
        public string uploadreport { get; set; }   
        public string description { get; set; }       
    }

    public class CommonAuditModel
    {
        public int chk { get; set; }
        public string userid { get; set; }
        public string roleid { get; set; }       
    }

    public class AuditParaClarificationNODData
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int parano { get; set; }
        public string auditrefno { get; set; }
        public string clarificationdocnod { get; set; }
        public string clarificationremarksnod { get; set; }       
        public string clarificationactionby { get; set; }
        public string clarificationactionon { get; set; }    
    }

    public class AuditParaComplianceNODData
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int parano { get; set; }
        public string auditrefno { get; set; }
        public string compliancedocnod { get; set; }
        public string compliancenremarksnod { get; set; }
        public string complianceactionby { get; set; }
        public string complianceactionon { get; set; }
    }

    public class AuditActivityRoadmap
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public string AuditYear { get; set; }
        public int AccountingCenterId { get; set; }
        public int AuditeeSectionId { get; set; }
        public string AuditCategory { get; set; }
        public int AuditTypeId { get; set; }
        public int AuditQuarterId { get; set; }       
    }

    public class AuditReport
    {
        public int chk { get; set; }
        public int gd_chk { get; set; }
        public int districtchk { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public string AuditYear { get; set; }
        public string? AccountingCenterId { get; set; }
        public string AccountingCenter { get; set; }
        public int AuditeeSectionId { get; set; }
        public string AuditeeSection { get; set; }
        public int AuditTypeId { get; set; }
        public string AuditDescription { get; set; }
        public string AuditStatus { get; set; }
        public int? ParaPendingAt { get; set; }
        public string auditoruserid { get; set; }
    }

    public class AuditCommonDashboard
    {
        public int chk { get; set; }
        public int BoxChk { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public string AuditYear { get; set; }
        public string AccountingCenterId { get; set; }
        public string AuditeeSectionId { get; set; }
        public string AuditCategory { get; set; }
        public int AuditTypeId { get; set; }
        public string AuditQuarterId { get; set; }
    }
    public class AuditParaDetails
    {
        public List<AuditParaCountDetail> AuditParaCountDetail { get; set; }
        public List<AuditAmountDetail> AuditAmountDetail { get; set; }
    }
    public class TransactionStatusforalldata
    {
        public bool ReturnStatus { get; set; }
        public string ReturnMessage { get; set; }
        public int ResponseCode { get; set; }
        public object data { get; set; }
    }
    public class AuditParaCountDetail
    {
        public string name { get; set; }
        public int value { get; set; }
        public int value1 { get; set; }
        
    }
    public class AuditAmountDetail
    {
        public decimal value { get; set; }
        public decimal value1 { get; set; }
    }
}
