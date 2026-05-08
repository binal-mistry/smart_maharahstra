using GrievanceMS.Areas.GrievanceDetailMaster.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceDetailMaster.Interface
{
    public interface IGrievanceDetailMaster
    {
        Result<string> GetGrievanceDetailMaster();
        Result<DataTable> AddGrievanceDetailMaster(GrievanceDetailMasterModel obj);
        Result<DataTable> UpdateGrievanceDetailMaster(GrievanceDetailMasterModel obj);
        Result<DataTable> DeleteGrievanceDetailMaster(GrievanceDetailMasterModel obj);
        Result<string> GetGrievanceTabDetailMaster(GrievanceDetailMasterModel obj);

        Result<string> GetGrievanceOrgList(GrievanceDetailMasterModel obj);
        Result<string> GetGrievanceDashboardData(GrievanceDashboardDataModel obj);
    }
}
