using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Models
{
    public class AuditorRegistrationModel
    {
        public int id { get; set; }
        public string contactpersonname { get; set; }
        public string organizationname { get; set; }
        public string designation { get; set; }
        public string auditorusername { get; set; }
        public int? auditortypeid { get; set; }
        public string auditormobilenumber { get; set; }
        public string auditoremail { get; set; }
        public string password { get; set; }
    }
    //public class KeyCloakLoginResponseModel
    //{
    //    public string accessToken { get; set; }
    //    public string refreshToken { get; set; }
    //    public int accessTokenExpiryTime { get; set; }
    //    public int refreshTokenExpiryTime { get; set; }
    //    public string sessionState { get; set; }
    //    public int statusCode { get; set; }
    //    public string message { get; set; }
    //}
    //public class KeyCloakLoginModel
    //{
    //    public string username { get; set; }
    //    public string password { get; set; }
    //    public string realm_id { get; set; }
    //    public string realm_name { get; set; }
    //    public string client_id { get; set; }
    //    public string client_secret { get; set; }
    //    public string grant_type { get; set; }
    //}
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
    public class MenuModel
    {
        public int RoleMenuID { get; set; }
        public long? parentMenuID { get; set; }
        public int value { get; set; }
        public long? menuID { get; set; }
        public string menuName { get; set; }
        public bool isParentMenu { get; set; }
        public bool isParent { get; set; }
        //Changes clientId string to int as comming in int
        public int clientID { get; set; }
        public string url { get; set; } = "";
        public string menuUrl { get; set; } = "";
        public string realmID { get; set; }
        public string imgUrl { get; set; } = "";
        public int? displaySeqNo { get; set; }
        public int menusrno { get; set; }
        public string description { get; set; }
        public bool isactive { get; set; }
        public bool isClientMenu { get; set; } = true;
        public int Permissions { get; set; }
        public string userID { get; set; }
        public int? menumappingid { get; set; }
        public string icon { get; set; }
        public List<MenuModel> items { get; set; }
    }
    public class UserMenuAuditModelIDAM
    {
        public string roleID { get; set; }
        public string roleName { get; set; }
        public int? menuID { get; set; }
        public string menuName { get; set; }
        public string menuUrl { get; set; } = "Geofencetype";
        public bool isParentMenu { get; set; }
        public int? parentMenuID { get; set; }
        public int? permissions { get; set; }
        public int? displaySeqNo { get; set; }
        public int? menumappingid { get; set; }

        public IEnumerable<UserMenuAuditModelIDAM> children { get; set; }
        public string imgUrl { get; set; }
    }
    public class UserMenuModelUI
    {
        public int? menuID { get; set; }
        public string title { get; set; }
        public string routerlink { get; set; } = "Geofencetype";
        public bool isParentMenu { get; set; }
        public int? parentMenuID { get; set; }
        public int? permissions { get; set; }
        public int? displaySeqNo { get; set; }
        public IEnumerable<UserMenuModelUI> children { get; set; }
        public string icon { get; set; }
        public int? menumappingid { get; set; }
        public bool licence { get; set; }
    }
}
