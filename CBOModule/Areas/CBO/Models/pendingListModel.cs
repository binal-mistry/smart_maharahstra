using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class pendingListModel
    {
        public List<PendingScrutinyFormList> pendingScrutinyFormLists { get; set; }

        public int totalpendinglistcount { get; set; }
    }

    public class PendingScrutinyFormList
    {
        public int id { get; set; }

        public string name { get; set; }

        public int pendinglistcount { get; set; }
    }

    public class ScrutinyFormName
    {
        public int PrimarySection { get; set; }
        public int Screening { get; set; }
        public int ProposalSubmission { get; set; }
        public int Procurement { get; set; }
        public int ProgressReport { get; set; }
        public int Tranche1 { get; set; }
        public int Tranche2 { get; set; }
        public int Tranche3 { get; set; }
        public int Tranche4 { get; set; }
        public int ProductGallery { get; set; }
    }

    public class SectionWiseScrutinyActivityModel
    {
        public int id { get; set; }
        public int formid { get; set; }
        public string CBOName { get; set; }
        public int districtid { get; set; }
        public string DistrictName { get; set; }
        public int talukaid { get; set; }
        public string TalukaName { get; set; }
        public int villageid { get; set; }
        public string VillageName { get; set; }
        public string ActionTaken { get; set; }
        public string AgencyName { get; set; }
        public string CBONumber { get; set; }
        public string Createdon { get; set; }
        public int levelid { get; set; }
        public string Level { get; set; }
        public string DeskName { get; set; }
        public string ResponsibleDesignatedOfficerName { get; set; }
        public string ResponsibleDesignatedOfficer { get; set; }
        public string ActionTakenDate { get; set; }
        public string email { get; set; }
        public string mobileNo { get; set; }
        public string RegistrationId { get; set; }
        public string userid { get; set; }
        public string assigneduserid { get; set; }
        public string tendername { get; set; }
        public string typeofwork { get; set; }
        public string estimatedcost { get; set; }
        public string AmountDisbursed { get; set; }
        public string TrancheDate { get; set; }
    }
    public class CBOFormForwardDetailModel
    {
        public int id { get; set; }
        public string deskname { get; set; }
        public string roleid { get; set; }
        public string name { get; set; }
        public int levelid { get; set; }
        public int cboformid { get; set; }
    }
    public class RejectChecklistMasterDataModel
    {
        public int id { get; set; }
        public string rejectlistsectionname { get; set; }
        public string rejectlistname { get; set; }
        public int rejectlistparentid { get; set; }
        public bool isparent { get; set; }
        public bool ischecklistselected { get; set; }
    }

    public class ScrutinyActivityScreeningDataModel
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class ScrutinyActivityChecklistMasterDataModel
    {
        public int id { get; set; }
        public string checklistsectionname { get; set; }
        public string checklistname { get; set; }
        public bool ischecklistselected { get; set; }
        public string detail { get; set; }

    }
    public class FppsectionthreeviewverificationModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public bool isfppsectionthree { get; set; }
        public bool isproposalsanction { get; set; }
    }
}
