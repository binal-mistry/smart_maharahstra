using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Master.Models
{
    public class UserModel //: CommonModel
    {
        public int clientId { get; set; }
        public string usertype { get; set; }
        public string lan { get; set; } = "en";
        public string datetimeformat { get; set; } = "YYYY/MM/DD HH24:MI:SS";
        public int userId { get; set; }

        public string syncDate { get; set; }

        public string id { get; set; }
        public string combotextforstaff { get; set; }
        public string username { get; set; }
        public string clientname { get; set; }
        public long? usermasterid { get; set; }
        public string password { get; set; }
        public string emailid { get; set; }
        public long? staffid { get; set; }
        public int? agencyid { get; set; }
        public int? departmentid { get; set; }
        public int? designationid { get; set; }
        //public string divisionids { get; set; }
        public string orgid { get; set; }
        public long? clientmstid { get; set; }

        public string idam_realmid { get; set; }
        public int? reqfrom { get; set; }
        //public string depotids { get; set; }
        public string servicetypeids { get; set; }
        public string accsystems { get; set; }
        public string vehicleoperatorids { get; set; }
        //public string roleids { get; set; }
        public bool isactive { get; set; } = true;
        public bool isdeleted { get; set; } = true;

        public string depotnames { get; set; }
        public string divisionnames { get; set; }
        public string rolenames { get; set; }
        public string servicetypenames { get; set; }
        public string staffname { get; set; }
        public string vehicleoperatornames { get; set; }
        public List<string> MASTER { get; set; }
        public List<string> AVLS { get; set; }
        public List<string> AFCS { get; set; }
        public List<string> PNS { get; set; }

        public List<string> NMDC { get; set; }

        public string mobileNo { get; set; }
        public string firstname { get; set; }
        public string middlename { get; set; }
        public string lastname { get; set; }
        public string agencyname { get; set; }
        public string departmentname { get; set; }
        public string designationname { get; set; }
        public string clientRoles { get; set; }
        public string modifiedon { get; set; }
        public string createdon { get; set; }
        public string createduser { get; set; }
        public string modifieduser { get; set; }
        //public ClientRoles clientRoles0 { get; set; }
        public string iscameraaccess { get; set; } = "false";

    }

    public class UserModelLinq
    {
        public string id { get; set; }
        public string userName { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string email { get; set; }
        public string mobileNo { get; set; }
        public bool enabled { get; set; }
        //public string clientRoles { get; set; }
        public string createdTimestamp { get; set; }
        public string clientRoles { get; set; }
        public string assignedsystems { get; set; }

        public ClientRoles clientRoles0 { get; set; }

        public int? userid { get; set; }
        public string userroles { get; set; }

    }

    public class ClientRoles
    {
        public string[] MASTER { get; set; }
        public string[] AVLS { get; set; }
        public string[] AFCS { get; set; }
        public string[] PNS { get; set; }
        public string[] NMDC { get; set; }

        //public Result AddUserData(List<UserModel> listUser) { 

        //}
    }

    public class UserModelFor
    {
        public int clientid { get; set; }

        public string userids { get; set; }
    }
    public class StaffInfo
    {
        public int clientid { get; set; }

        public int staffid { get; set; }
    }
}
