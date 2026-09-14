using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface IUserManualMaster
    {
        Result<string> GetModuleWiseUserManualDocument(UserManualModel obj); 
        Result<string> sendChatMessage(UserManualModel obj); 

    }
}
