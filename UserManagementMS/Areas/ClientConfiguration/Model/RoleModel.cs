using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.ClientConfiguration.Model
{
    public class RoleModel
    {
        public long? id { get; set; }
        public string roleID { get; set; }
        public string realmName { get; set; }


        public string name { get; set; }

        public string description { get; set; }

        public string clientId { get; set; } //system name of master
                                             //public List<MenuModelFromUI> menuModel { get; set; }
        public List<MenuModel> menuUIModel { get; set; }
        //public string oldname { get; set; }
    }

    public class RequestRoleModel
    {
        public string roleID { get; set; }
        public string name { get; set; }

        public string description { get; set; }

        public string clientId { get; set; } //system name of master

        public bool? composite { get; set; } = true;

        public bool? clientRole { get; set; } = true;
    }
    public class MenuModel
    {
        public int RoleMenuID { get; set; }
        public long? parentMenuID { get; set; }
        public int value { get; set; }
        public long menuID { get; set; }
        public string menuName { get; set; }
        public bool isParentMenu { get; set; }
        public bool isParent { get; set; }

        public string clientID { get; set; }
        public string url { get; set; } = "";
        public string menuUrl { get; set; } = "";
        public string realmID { get; set; }
        public string imgUrl { get; set; } = "";
        public int displaySeqNo { get; set; }
        public int menusrno { get; set; }
        public string description { get; set; }
        public bool isactive { get; set; }
        public bool isClientMenu { get; set; } = true;
        public int Permissions { get; set; }
        public string userID { get; set; }
        public IEnumerable<MenuModel> items { get; set; }
    }


    public class MenuModelFromUI
    {

        public long? parentid { get; set; }
        public long menuid { get; set; }
        public string menuname { get; set; }
        public bool isparent { get; set; }
        public string clientid { get; set; }
        public string menuurl { get; set; }
        public string realmID { get; set; }
        public string menuicon { get; set; }
        public int displaysrno { get; set; }
        public string description { get; set; }
        public int menusrno { get; set; }
        public bool isactive { get; set; }
        public bool isClientMenu { get; set; } = true;

        public int Permissions { get; set; }
    }
}
