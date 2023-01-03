using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserManagementMS.Areas.ClientConfiguration.Model;

namespace UserManagementMS.Areas.Master.Models
{
    public class UserModel
    {
        public string id { get; set; }
        //public string combotextforstaff { get; set; }
        public string username { get; set; }
        public string clientname { get; set; }
        public bool enabled { get; set; }
        public long? userid { get; set; }
        public string password { get; set; }
        public string Email { get; set; }
        public string employeeid { get; set; }
        public string phoneNo { get; set; }
        public long? clientid { get; set; }
        public string idam_realmid { get; set; }
        //public string roleids { get; set; }
        public bool isactive { get; set; } = true;
        public bool isdeleted { get; set; } = true;

        public string designation { get; set; }
        public string rolenames { get; set; }

        public string mobileNo { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public Dictionary<string, List<string>> clientRoles { get; set; }
        //public ClientRoles clientRoles0 { get; set; }
        public Access access { get; set; }

        public List<string> roles { get; set; }
        public string rolesId { get; set; }
        public List<MenuModel> menuUIModel { get; set; }
        public string realmName { get; set; }
    }


    public class Access
    {
        public bool maproles { get; set; }
        public bool manage { get; set; }
        public bool view { get; set; }
    }

    public class UserRoleAssignment
    {
        public int? RoleMenuId { get; set; }
        public string RoleID { get; set; }
        public int MenuID { get; set; }
        public int? Permissions { get; set; }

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

        public string Roleid { get; set; }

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

}
