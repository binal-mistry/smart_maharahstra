using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.AdminGrievance.Models
{
    public class GrievanceAdminPanelModel
    {
        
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
        public string revertedtolevel { get; set; }
        public string forwardedtoofficer { get; set; }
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
        public string sssigntoofficer { get; set; }
    }

    public class UserDetailModel
    {
        public string id { get; set; }
        public string email { get; set; }
        public string name { get; set; }
    }
}
