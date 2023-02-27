using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Models
{
    public class MasterTableModel
    {
    }

    public class ImplementingUnitModel
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int id { get; set; }
        public string UnitName { get; set; }
        public string Description { get; set; }
        public string RoleId { get; set; }
        public int? OrgId { get; set; }
    }

    public class ComponentMasterModel
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int? id { get; set; }
        public int? unitid { get; set; }
        public string ComponentName { get; set; }
        public string Description { get; set; }
        public string RoleId { get; set; }
        public int? OrgId { get; set; }
    }

    public class SubComponentMasterModel
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int? id { get; set; }
        public int? ComponentId { get; set; }
        public string SubComponentName { get; set; }
        public string Description { get; set; }
        public string RoleId { get; set; }
        public int? OrgId { get; set; }
    }

    public class ActivityMasterModel
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int? id { get; set; }
        public int? ComponentId { get; set; }
        public int? SubComponentId { get; set; }
        public string ActivityName { get; set; }
        public string Description { get; set; }
        public string RoleId { get; set; }
        public int? OrgId { get; set; }
    }

    public class SubActivityMasterModel
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int? id { get; set; }
        public int? ComponentId { get; set; }
        public int? SubComponentId { get; set; }
        public int? ActivityId { get; set; }
        public string SubActivityName { get; set; }
        public string Description { get; set; }
        public string RoleId { get; set; }
        public int? OrgId { get; set; }
        public int? CategoryId { get; set; }
        public int? ObjectCode { get; set; }
    }

    public class SubActivityMappingMasterModel
    {
        public int chk { get; set; }
        public string UserId { get; set; }
        public int? id { get; set; }
        public int? ComponentId { get; set; }
        public int? SubComponentId { get; set; }
        public int? ActivityId { get; set; }
        public int? SubActivityId { get; set; }
        public int? UnitId { get; set; }
        public string Description { get; set; }
        public string RoleId { get; set; }
        public int? OrgId { get; set; }
    }
}
