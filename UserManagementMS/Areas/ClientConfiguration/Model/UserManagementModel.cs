using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.ClientConfiguration.Model
{
    public class UserManagementModel
    {
        public int roleMenuID { get; set; }
        public int permissions { get; set; }
        public int menuID { get; set; }
        public int displaySeqNo { get; set; }
        public string menuName { get; set; }
        public string description { get; set; }
        public string menuUrl { get; set; }
        public string imgUrl { get; set; }
        public string realmID { get; set; }
        public int parentMenuID { get; set; }
        public int menusrno { get; set; }
        public int clientID { get; set; }
        public bool isParentMenu { get; set; }
        public IEnumerable<UserManagementModel> items { get; set; }
    }
}
