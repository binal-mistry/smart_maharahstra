using System.Collections.Generic;

namespace UserManagementMS.Areas.Login.Models
{
    public class UserMenuModel
    {
        public int menuid { get; set; }
        public string menuname { get; set; }
        public string menuicon { get; set; }
        public int? parentid { get; set; }
        public bool? isview { get; set; }
        public bool? isadd { get; set; }
        public bool? isedit { get; set; }
        public bool isdelete { get; set; }
        public int? displaysrno { get; set; }
        public string path { get; set; }
        public string loadchildren { get; set; }
        public bool? ngcanactivate { get; set; }
        public IEnumerable<UserMenuModel> Children { get; set; }
    }

    public class UserMenuModelIDAM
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

        public IEnumerable<UserMenuModelIDAM> children { get; set; }
        public string imgUrl { get; set; }

    }

    public class UserMenuModelUI
    {
        public int? menuID { get; set; }
        public string title { get; set; }
        public string link { get; set; } = "Geofencetype";
        public bool isParentMenu { get; set; }
        public int? parentMenuID { get; set; }
        public int? permissions { get; set; }
        public int? displaySeqNo { get; set; }
        public IEnumerable<UserMenuModelUI> children { get; set; }
        public string icon { get; set; }
        public int? menumappingid { get; set; }
        public bool licence {get;set;}

    }

    public class MenuListModel
    {
        
        public string menuname { get; set; }       
        public int? menumappingid { get; set; }
        public bool licence { get; set; }

    }
}
