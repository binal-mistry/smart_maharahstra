using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class OrgStructureModel
    {
        public int organizationstructureid { get; set; }
        public string organizationstructurename { get; set; }
        public string boundary { get; set; }
        public bool boundaryuploaded { get; set; }
        public bool boundryenabled { get; set; }
        public int orglevelno { get; set; }
        public string orglevelname { get; set; }
        public int levelno { get; set; }
        public int seqno { get; set; }
        public int parentseqno { get; set; }

        public int parentorganizationstructureid { get; set; }
        public bool isparent { get; set; }
        //public int createdby { get; set; }
        public string createdby { get; set; }
        public string userid { get; set; }
        //public int modifiedby { get; set; }
        public string modifiedby { get; set; }
        public int clientid { get; set; }
        public int domainid { get; set; }
        public string domain { get; set; }
        //public string boundary { get; set; }
        public string level1 { get; set; }
        public string level2 { get; set; }
        public string level3 { get; set; }


        public IEnumerable<OrgStructureModel> children { get; set; }

        //Values from UI Structure
        public string item { get; set; }
        public int level { get; set; }

        public string OrganizationStructID { get; set; }
    }

    public class OrgStructureMasterModelLists
    {
        public List<OrgStructureModel> saveList { get; set; }
        public List<OrgStructureModel> deleteList { get; set; }
    }

    public class OrgStructureMasterlatlong
    {
        public int clientid { get; set; }
        public int domainid { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
    }
}
