using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class TallyDashboardModel
    {
            public int? chk { get; set; }
            public int? piu { get; set; }
            public int? riu { get; set; }
            public int? diu { get; set; }
            public int? accountcenterid { get; set; }
            public int? component { get; set; }
            public int? subcomponentid { get; set; }
            public string fromdate { get; set; }
            public string todate { get; set; }
       
    }
    public class TallyDashboardDetail
    { 
        public int? id { get; set; }
        public string name { get; set; }
        public int? accountcenterid { get; set; }
        public string groupname { get; set; }
        public string groupcode { get; set; }
        public string parentgroupcode { get; set; }
        public int objectcode { get; set; }
        public string categoryofexpenditure { get; set; }
        public string financialachievementinlacs { get; set; }
        public string date { get; set; }
        public string componentname { get; set; }
        public int? componentid { get; set; }
        public string component_projectcost { get; set; }
        public string subcomponentname { get; set; }
        public string subcomponent_projectcost { get; set; }
        public string activityname { get; set; }
        public string activity_projectcost { get; set; }
        public string financialyear { get; set; }
        public string salarycategory { get; set; }
        public string financial_month { get; set; }
        public string financial_month_names { get; set; }
        public int? physicaltargetno { get; set; }
        public string financialtarget { get; set; }
        public string subactivityname { get; set; }
        public string CostTableActivity { get; set; }
        
    }

    public class ComponentData
    {
        public int id { get; set; }
        public string componentname { get; set; }
    }

    public class AccountCenterData
    {
        public int id { get; set; }
        public string name { get; set; }
    }
}
