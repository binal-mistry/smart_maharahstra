using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface IUserEntityMaster
    {
        Result<string> FetchUserMasterData(UserEntityModel obj);
        Result<DataTable> AddUserMasterData(UserEntityModel obj);
        Result<DataTable> UpdateUserMasterData(UserEntityModel obj);
        Result<DataTable> DeleteUserMasterData(UserEntityModel obj);
    }
}
