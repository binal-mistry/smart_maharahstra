using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOFormActionModel
    {
        public int? desk_id { get; set; }
        public string deskname { get; set; }
        public int? level_id { get; set; }
        public string role_id { get; set; }
        public string assigned_userid { get; set; }
        public int? flag { get; set; }
        public int? form_id { get; set; }
        public int? cbo_auditform_status_masterid { get; set; }
        public int? cboformid { get; set; }
        public int district_id { get; set; }
        public int? p_status { get; set; }
        public string role_name { get; set; }
        public string user_id { get; set; }
        public string remark { get; set; }
        public int? forwarded_level_id { get; set; }
        public bool is_active { get; set; }
        public int? reverted_level_id { get; set; }
        public string correctionat { get; set; }
        public string document { get; set; }
        public string username { get; set; }
        public int? procurementheaderid { get; set; }
        public int? progressreportid { get; set; }
        public string cbo_user_id { get; set; }
        public int? productgalleryheaderid { get; set; }

        public int? agencyid { get; set; }

        public string district { get; set; }
    }
    public class ForwardEmailDetail
    {
        public string email { get; set; }
        public string mobileNo { get; set; }
        public string deskname { get; set; }
        public string cboname { get; set; }
        public int cbonumber { get; set; }
        public string districtname { get; set; }
        public string cbo_number { get; set; }
        public string application_name { get; set; }
        public string responsibledesignatedofficer { get; set; }
        public string responsible_designate_officer_name { get; set; }
        public string username { get; set; }
        public string level { get; set; }
        public string userid { get; set; }
        public string registrationid { get; set; }
        public string actiontaken { get; set; }
        public int numberoffarmerdetails { get; set; }

    }
    public class UserIDAMModel
    {
        public string id { get; set; }
        public string userName { get; set; }
        public string email { get; set; }
        public string mobileNo { get; set; }
        public string firstName { get; set; }
        public string roleId { get; set; }
    }
    public class OrgatizationWiseUserModel
    {
        public int userorgstructuremappingid { get; set; }
        public string userid { get; set; }
        public int orgid { get; set; }
        public int? createdby { get; set; }
        public DateTime createdon { get; set; }
        public bool status { get; set; }
        public bool isdeleted { get; set; }
        public bool isactive { get; set; }

    }
    public class CBOUserSectionDetail
    {
        //public string id { get; set; }
        public string CBONumber { get; set; }
        public string CBOName { get; set; }
        public string userName { get; set; }
        public int Id { get; set; }
        public Int16 FormId { get; set; }
        public int Count { get; set; }
        public DateTime? Createdon { get; set; }
        public string ActionTaken { get; set; }
        public string DeskName { get; set; }
        public int LevelId { get; set; }
        public string Level { get; set; }
        public DateTime? ActionTakenDate { get; set; }
        public string RegistrationId { get; set; }
        public string ResponsibleDesignatedOfficer { get; set; }
        public string ResponsibleDesignatedOfficerName { get; set; }
        public string Userid { get; set; }
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
        public int? District { get; set; }
        public string UserName { get; set; }
        public string ImplementingAgency { get; set; }
        public string AssignedUserId { get; set; }
        public string email { get; set; }
        public string mobileNo { get; set; }
        public string AgencyName { get; set; }
        public string AmountDisbursed { get; set; }
        public DateTime? TrancheDate { get; set; }
        public int TalukaId { get; set; }
        public string TalukaName { get; set; }
        public int VillageId { get; set; }
        public string VillageName { get; set; }
        public string tendername { get; set; }
        public string typeofwork { get; set; }
        public decimal? estimatedcost { get; set; }
        public string cbomobile { get; set; }

        public bool isforwardrevert { get; set; }
        public string riu { get; set; }
        public string loancase { get; set; }
        public string ordercopy { get; set; }
        public string typename { get; set; }
    }
    public class CBOUserModel
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ClientRoles { get; set; }
        public string email { get; set; }
        public string mobileNo { get; set; }
    }

    public class CBOFormLog
    {
        public int Id { get; set; }
        public string RegistrationId { get; set; }
        public string CboCode { get; set; }
        public DateTime CreatedOn { get; set; }
        public string DistrictName { get; set; }
        public string Level { get; set; }
        public string DeskName { get; set; }
        public string ResponsibleDesignatedOfficer { get; set; }
        public string ResponsibleDesignatedOfficerName { get; set; }
        public string ForwardedToNextLevelDesk { get; set; }
        public string ForwardedDesignatedOfficer { get; set; }
        public string ForwardedDesignatedOfficerName { get; set; }
        public string ForwardRemark { get; set; }
        public string ForwardDocument { get; set; }
        public string RevertedToPreviousLevelDesk { get; set; }
        public string RevertedDesignatedOfficer { get; set; }
        public string RevertedDesignatedOfficerName { get; set; }
        public string RevertRemark { get; set; }
        public string RevertCorrectionAt { get; set; }
        public string RevertDocument { get; set; }
        public string RejectedFromLevelDesk { get; set; }
        public string RejectedDesignatedOfficer { get; set; }
        public string RejectedDesignatedOfficerName { get; set; }
        public string Status { get; set; }
    }

    public class CBUUserFormMaster
    {
        public int Id { get; set; }
        public int CboFormId { get; set; }
        public Int16 StatusId { get; set; }
        public string UserId { get; set; }
        public Int16 LevelId { get; set; }
        public string AssignedUserId { get; set; }
        public bool IsFormLocked { get; set; }

    }

    public class EmailDetailsForForwordRevert
    {
        public string assignedtoemail { get; set; }
        public string assignedtousername { get; set; }
        public string assignedbyemail { get; set; }
        public string assignedbyusername { get; set; }
        public string status { get; set; }
        public string form { get; set; }
        public string cboname { get; set; }
    }

    public class ForwordRevrtDetailsModel
    {

    }
    public class MergePdfRequest
    {
        public string GeneratedPdfBase64 { get; set; }
        public string ServerPdfName { get; set; }
    }
}
