using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.ClientConfiguration.Model
{
    public class Userroleassignment
    {
            public int? RoleMenuId { get; set; }
            public string RoleID { get; set; }
            public int MenuID { get; set; }
            public int? Permissions { get; set; }

    }
    public class UserroleassignmentUpdate
    {
        public int? RoleMenuId { get; set; }
        public string RoleID { get; set; }
        public int MenuID { get; set; }
        public int? Permissions { get; set; }

    }
    public class DeleteRole
    {
       
        public string roleName { get; set; }
       

    }
    public class RoleList
    {
        public List<Userroleassignment> role { get; set; }
    }
    public class CRUD_RoleList { 
        public List<Userroleassignment> CreateRoleList { get; set; }
       // public List<UserroleassignmentUpdate> UpdateRoleList { get; set; }
        public List<Userroleassignment> DeleteRoleList { get; set; }
    }

    public class Rolemenuresponse
    {
        public int srno { get; set; }
        public string roleID { get; set; }
        public string roleName { get; set; }
        public string description { get; set; }
        public string clientName { get; set; }
        public bool clientRole { get; set; }
        public List<string> usersAssignedtoRole { get; set; }
    }

}
