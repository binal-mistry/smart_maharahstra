using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class UserDomainOrgModel
    {
        //public List<DomainList> domainlist { get; set; }
        public List<int> orgidlist { get; set; }
        public string userid { get; set; }
        public string createdby { get; set; }
        //public int orgid { get; set; }
    }

    public class DomainList
    {
        public int domainid { get; set; }
        public List<int> orgidlist { get; set; }
    }
}
