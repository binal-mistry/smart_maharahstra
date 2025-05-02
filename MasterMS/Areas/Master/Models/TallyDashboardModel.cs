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
}
