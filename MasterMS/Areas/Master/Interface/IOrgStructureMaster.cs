using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface IOrgStructureMaster
    {
        public Result<DataTable> GetOrgStructure(List<OrgStructureModel> OrgStructData);

        public Result<string> GetUserOrgStructure(string userId);
        public Result<DataTable> CreateUserOrgStructure(UserDomainOrgModel OrgStructData);
        public Result<DataTable> UpdateUserOrgStructure(UserDomainOrgModel OrgStructData);
    }
}
