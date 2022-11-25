using GrievanceMS.Areas.GrievanceLodgeStatus.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceLodgeStatus.Interface
{
    public interface ILodgeGrievanceStatus
    {
        Result<DataTable> GetUserWiseGrievances(GrievanceStatusModel obj);
    }
}
