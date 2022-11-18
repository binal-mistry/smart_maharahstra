using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Master.Models
{
    public class Modulemastermodel
    {
        public long? moduleid { get; set; }
        public long? menuid { get; set; }
        public long? parentid { get; set; }
        public string menuname { get; set; }
        public int? displaysrno { get; set; }
        public bool isparent { get; set; }
        public string? menuurl { get; set; }
        public string? menuicon { get; set; }
        public string clientid { get; set; }
        public string realmid { get; set; }
        public IEnumerable<Modulemastermodel> Children { get; set; }

        public string[] SelectedMenus { get; set; }
    }

    public class savemodulemaster
    {
        public long? menuID { get; set; }
        public long? parentMenuID { get; set; }
        public string menuName { get; set; }
        public bool isParent { get; set; }
        public string clientID { get; set; }
        public string url { get; set; }
        public string realmID { get; set; }
        public string imgUrl { get; set; }
        public int displaySeqNo { get; set; }
        public int menumappingid { get; set; }
    }

    public class createmodulemaster
    {
        public long? parentMenuID { get; set; }
        public string menuName { get; set; }
        public bool isParent { get; set; }
        public string clientID { get; set; }
        public string url { get; set; }
        public string realmID { get; set; }
        public string imgUrl { get; set; }
        public int displaySeqNo { get; set; }
        public int menumappingid { get; set; }
    }

    public class DeleteAddModules
    {
        public List<createmodulemaster> createModuleMaster { get; set; }
        public List<savemodulemaster> saveModuleMaster { get; set; }
        public List<deleteModules> deleteModuleMaster { get; set; }

    }

    public class deleteModules
    {

        public int menuID { get; set; }
    }

}
