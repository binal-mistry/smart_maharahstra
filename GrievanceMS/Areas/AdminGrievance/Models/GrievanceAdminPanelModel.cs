using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.AdminGrievance.Models
{
    public class GrievanceAdminPanelModel
    {
        public int srno { get; set; }
        public int id { get; set; }
        public string grievancecode { get; set; }
        public string name { get; set; }
        public string districtname { get; set; }
        public string isresidencemh { get; set; }
        public string grievanceraiseddate { get; set; }
        public string mode { get; set; }
        public string grievancecloseddate { get; set; }
        public int? levelid { get; set; }
        public int? districtid { get; set; }
        public string grievancestagelevel { get; set; }
        public string grievancenature { get; set; }
        public string naturename { get; set; }
        public string grievancedescription { get; set; }
        public string assigntoofficer { get; set; }
        public string actiontaken { get; set; }
        public string actiontakendate { get; set; }
        public int statusid { get; set; }
        public string statuscode { get; set; }
        public string statusname { get; set; }
        public bool? isassigntoyou { get; set; }
        public bool? allowtoaction { get; set; }
        public bool? isreplayed { get; set; }
        public bool? reopned { get; set; }
        public string currentdigoffcer { get; set; }
        public string processflow { get; set; }
        public string lastaddedremarks { get; set; }
        public bool? showrevertbtn { get; set; }
        public int? reopenlevelid { get; set; }
        public string attachment { get; set; }
        public string grievancename { get; set; }
        public string grievancefor { get; set; }
        public string currentdigoffcername { get; set; }

    }

    public class GrievanceHistoryModel
    {
        public int grievancedetailid { get; set; }
        public int grievanceid { get; set; }
        public string grievancecode { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string districtname { get; set; }
        public string talukaname { get; set; }
        public string villagename { get; set; }
        public string pincode { get; set; }
        public string correspondenceaddress { get; set; }
        public string mobileno { get; set; }
        public string emailid { get; set; }
        public string raiseduserattachment { get; set; }
        public string naturename { get; set; }
        public string mode { get; set; }
        public string grievancedescription { get; set; }
        public string createdon { get; set; }
        public string createdby { get; set; }
        public int levelid { get; set; }
        public string levelname { get; set; }
        public string designatedofficer { get; set; }
        public string assigntoofficer { get; set; }
        public string forwardedtolevel { get; set; }
        public string transferredtodistrict { get; set; }
        public string revertedtolevel { get; set; }
        public string forwardedtoofficer { get; set; }
        public string transfertoofficer { get; set; }
        public string revertedtoofficer { get; set; }
        public string escalatedlevel { get; set; }
        public string escalatedlevelofficer { get; set; }
        public string grievanceassigneduser { get; set; }
        public int statusid { get; set; }
        public string statusname { get; set; }
        public string remarks { get; set; }
        public bool isreplayed { get; set; }
        public string attachment { get; set; }
        public string forwardeduserid { get; set; }
        public string revertuserid { get; set; }
        public string transferuserid { get; set; }
        public string sssigntoofficer { get; set; }

        public string currentdigoffcername { get; set; }
    }

    public class UserDetailModel
    {
        public string id { get; set; }
        public string email { get; set; }
        public string name { get; set; }
        public string rolename { get; set; }
    }
}
