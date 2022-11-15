using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interfaces
{
    public interface IDepartmentMaster
    {
        Result<string> FetchDepartmentMasterData(DepartmentMasterModel obj);
        Result<DataTable> AddDepartmentMasterData(DepartmentMasterModel obj);
        Result<DataTable> UpdateDepartmentMasterData(DepartmentMasterModel obj);
        Result<DataTable> DeleteDepartmentMasterData(DepartmentMasterModel obj);
    }
}
