using FinanceModule.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Interface
{
    public interface IMasterTable
    {
        Result<string> GetImplementingUnit(ImplementingUnitModel obj);
        Result<DataTable> AddImplementingUnit(ImplementingUnitModel obj);
        Result<DataTable> UpdateImplementingUnit(ImplementingUnitModel obj);
        Result<DataTable> DeleteImplementingUnit(ImplementingUnitModel obj);

        Result<string> GetComponentMasterData(ComponentMasterModel obj);
        Result<DataTable> AddComponentMasterData(ComponentMasterModel obj);
        Result<DataTable> UpdateComponentMasterData(ComponentMasterModel obj);
        Result<DataTable> DeleteComponentMasterData(ComponentMasterModel obj);

        Result<string> GetSubComponentMasterData(SubComponentMasterModel obj);
        Result<DataTable> AddSubComponentMasterData(SubComponentMasterModel obj);
        Result<DataTable> UpdateSubComponentMasterData(SubComponentMasterModel obj);
        Result<DataTable> DeleteSubComponentMasterData(SubComponentMasterModel obj);

        Result<string> GetActivityMasterData(ActivityMasterModel obj);
        Result<DataTable> AddActivityMasterData(ActivityMasterModel obj);
        Result<DataTable> UpdateActivityMasterData(ActivityMasterModel obj);
        Result<DataTable> DeleteActivityMasterData(ActivityMasterModel obj);

        Result<string> GetSubActivityMasterData(SubActivityMasterModel obj);
        Result<DataTable> AddSubActivityMasterData(SubActivityMasterModel obj);
        Result<DataTable> UpdateSubActivityMasterData(SubActivityMasterModel obj);
        Result<DataTable> DeleteSubActivityMasterData(SubActivityMasterModel obj);

        Result<string> GetSubActivityMappingMasterData(SubActivityMappingMasterModel obj);
        Result<DataTable> AddSubActivityMappingMasterData(SubActivityMappingMasterModel obj);
        Result<DataTable> UpdateSubActivityMappingMasterData(SubActivityMappingMasterModel obj);
        Result<DataTable> DeleteSubActivityMappingMasterData(SubActivityMappingMasterModel obj);

        Result<string> GetAllDropdown(SubActivityMappingMasterModel obj);
    }
}
