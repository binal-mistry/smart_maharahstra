using AgriCoopDashboard.Areas.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface IMahaDBTDashboardAPI
    {
        Result<string> getHorticultureFilterData(MahaDBTAPIModel obj);
        Result<string> GetIrrigationDashboardData(MahaDBTAPIModel obj);
        Result<string> GetFarmMechanizationDashboardData(MahaDBTAPIModel obj);
    }
}
