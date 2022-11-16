using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    public class Menu
    {
        public string ClientID { get; set; }
        [Required]
        public string RealmID { get; set; }
        public int MenuID { get; set; }
        public int ParentMenuID { get; set; } 
        //public bool IsParent { get; set; }
        public string MenuName { get; set; }
        public bool IsClientMenu { get; set; }
        public string Url { get; set; }
        public string ImgUrl { get; set; }
        public int DisplaySeqNo { get; set; }
        public int menumappingid { get; set; }
        public bool isParent { get; set; }
    }

    public class ClientMenus
    {
        public int MenuID { get; set; }
        public string MenuName { get; set; }
        public int? ParentMenuID { get; set; }
        public bool IsParentMenu { get; set; }
        public string MenuUrl { get; set; }
        public string ImgUrl { get; set; }
        public int DisplaySeqNo { get; set; }
        public int menumappingid { get; set; }
    }

    public class RoleMenuMapping
    {
        public int RoleMenuID { get; set; }
        public string RoleID { get; set; }
        public string RoleName { get; set; }
        public int MenuID { get; set; }
        public string MenuName { get; set; }
        public bool IsParentMenu { get; set; }
        public int? ParentMenuID { get; set; }
        public int Permissions { get; set; }
        public string MenuUrl { get; set; }
        public string ImgUrl { get; set; }
        public int DisplaySeqNo { get; set; }
        public int? menumappingid { get; set; }
    }

    public class UserMenuMapping
    {
        public int UserMenuID { get; set; }
        public int MenuID { get; set; }
        public string UserID { get; set; }
        public string MenuName { get; set; }
        public bool IsParentMenu { get; set; }
        public int? ParentMenuID { get; set; }
        public int Permissions { get; set; }
        public string MenuUrl { get; set; }
        public string ImgUrl { get; set; }
        public int DisplaySeqNo { get; set; }
    }
}
