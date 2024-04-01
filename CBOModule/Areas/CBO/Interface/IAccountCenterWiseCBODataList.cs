using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface IAccountCenterWiseCBODataList
    {
        Result<string> GetAccountCenterWiseCBOData(AccountCenterwiseCBODataModel accountCenterwiseCBODataModel);
    }
}
