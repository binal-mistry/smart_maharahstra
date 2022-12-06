using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface IDesignationMaster
    {
        public Result<string> FetchDesignationMasterData();
    }
}
