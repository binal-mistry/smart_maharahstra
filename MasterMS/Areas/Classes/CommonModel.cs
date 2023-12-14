using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Classes
{
    public class CommonModel
    {
        public string lan { get; set; } = "en";
        public string datetimeformat { get; set; } = "YYYY/MM/DD HH24:MI:SS";
        public int userId { get; set; }
        public int clientId { get; set; }
        public string syncDate { get; set; }
        public string loginUserName { get; set; }
        public string RecordChange { get; set; }
        public string masterrole { get; set; }

    }

    public class OrgStructureModel
    {
        public string realmname { get; set; } 
        public int? clientId { get; set; }
        public int userid  { get; set; } 
    }

    public class TransactionStatusforalldata
    {
        public bool ReturnStatus { get; set; }
        public string ReturnMessage { get; set; }
        public int ResponseCode { get; set; }
        public object data { get; set; }
    }
}
