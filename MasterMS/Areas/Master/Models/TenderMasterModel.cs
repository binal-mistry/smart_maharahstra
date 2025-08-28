using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class TenderMasterModel
    {
        public int id { get; set; }
        public DateTime datetime { get; set; }
        public DateTime datetimelocal { get; set; }
        public string title { get; set; }
        public string titleLocal { get; set; }
        public string tenderDesc { get; set; }
        public string tenderDescLocal { get; set; }
        public string docupload { get; set; }
        public string docuploadlocal { get; set; }
        public string estimatedCost { get; set; }
        public string estimatedCostLocal { get; set; }
        public DateTime closingDateTime { get; set; }
        public string closingDateTimeLocal { get; set; }
        public string linktext { get; set; }
        public string linktextlocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        //public string modifiedby { get; set; }
        public string modifiedon { get; set; }
        public string lang { get; set; }

        public int tenderStatusId { get; set; }
        public int tenderFormOfContractId { get; set; }
        public int tenderCategoryId { get; set; }
        public int tenderTypeId { get; set; }

        public int tenderagenciesid { get; set; }

        public string tenderstatusname { get; set; }
        public string formofcontractname { get; set; }
        public string tendercategoryname { get; set; }
        public string tendertypename { get; set; }
        public DateTime bidopeningdate { get; set; }
        public string loginUserRole { get; set; }
        public string loginUserId { get; set; }
        public int? cbodistrict { get; set; }
        public string cbodistrictname { get; set; }
        public int? implementingunit { get; set; }
        public string implementingunitname { get; set; }
        public int? cboproposalsaction { get; set; }

        public int? machine { get; set; }
        public string othermachine { get; set; }
        public bool? isenable { get; set; }

    }
    public class TenderDocumentValidateModel
    {        
        public int check { get; set; }
        public int tenderid { get; set; }
        public string fullname { get; set; }
        public string email { get; set; }
        public string mobileno { get; set; }
        public string gender { get; set; }
        public string message { get; set; }
        public int otpcode { get; set; }
    }
    public class RoleModel
    {
        public string role_id { get; set; }
        public string name { get; set; }
        public string realm_id { get; set; }
        public bool status { get; set; }
        public bool is_parent { get; set; }
        public string parent_role_id { get; set; }
    }
}
