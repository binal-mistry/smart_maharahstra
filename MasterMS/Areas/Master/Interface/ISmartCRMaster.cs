using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface ISmartCRMaster
    {
        Result<string> GetSmartCRMasterData();
        Result<DataTable> AddSmartCRMasterData(SmartCRMasterModel obj);
        Result<DataTable> DeleteSmartCRMasterData(SmartCRMasterModel obj);
    }
}
