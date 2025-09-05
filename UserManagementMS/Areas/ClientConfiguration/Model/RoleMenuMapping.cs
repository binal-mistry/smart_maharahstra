using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.ClientConfiguration.Model
{
    public class RoleMenuMapping
    {
        public int RoleMenuID { get; set; }
        public string RoleID { get; set; }
        public string RoleName { get; set; }
        public long MenuID { get; set; }
        public string MenuName { get; set; }
        public bool IsParentMenu { get; set; }
        public long? ParentMenuID { get; set; }
        public int? Permissions { get; set; }
        public string MenuUrl { get; set; }
        public string ImgUrl { get; set; }
        public int DisplaySeqNo { get; set; }
    }
}
