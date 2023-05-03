using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Models
{
    public class FinanceDashboardModel
    {
        public int Check { get; set; }
        public string UserId { get; set; }
        public string ImplementingUnit { get; set; }
        public int? OrgId { get; set; }
        public string OrgId_New { get; set; }
        public string FinancialYear { get; set; }
    }
}
