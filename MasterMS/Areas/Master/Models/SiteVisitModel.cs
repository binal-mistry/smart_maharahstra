using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class SiteVisitModel
    {
        public int id { get; set; }
        public int visitorCount { get; set; }
        public int loggedInUserCount { get; set; }
        public int activeUserCount { get; set; }
    }
}
