using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICommonDashboardAPI
    {
        Result<string> GetCommonDashboardData(CommonDashboardModel obj);
        Result<string> GetAIAISCBODetails(AIAISCBODetailsModel obj);
    }
}
