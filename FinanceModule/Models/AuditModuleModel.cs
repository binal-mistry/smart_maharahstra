using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Models
{
    public class AuditModuleModel
    {
    }

    public class AuditOfficeMaster
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public string AuditOfficeName { get; set; }
        public int AccountCenterId { get; set; }
        public string AccountCenterName { get; set; }
        public string Description { get; set; }
    }

    public class OfficeMaster
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public string OfficeName { get; set; }
        public string Description { get; set; }
    }

    public class AccountCenterMaster
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public int OfficeId { get; set; }
        public string OfficeName { get; set; }
        public string AccountCode { get; set; }
        public string AccountCenterCode { get; set; }
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
    }

    public class OfficeSectionMaster
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public int OfficeId { get; set; }
        public string SectionName { get; set; }
    }
}
