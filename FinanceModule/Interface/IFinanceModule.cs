using FinanceModule.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Interface
{
    public interface IFinanceModule
    {
        Result<DataTable> GetPFAchievementsDetails(FinanceModuleModel obj);
        //Result<DataTable> UpdatePFAchievementsDetails(FinanceModuleModel obj);
        Result<DataTable> UpdatePFAchievementsDetails(FinanceModuleModelUpdate obj);
        Result<DataTable> ViewPFAchievementData(ViewPFAchievementModel obj);
    }
}
