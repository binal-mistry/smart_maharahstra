using GrievanceMS.Areas.GrievanceLodgeAppeal.Models;
using GrievanceMS.Areas.GrievanceLodgeStatus.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GrievanceMS.Areas.Classes.CommonModels;

namespace GrievanceMS.Areas.GrievanceLodgeAppeal.Interface
{
    public interface IGrievanceAppeal
    {
        Result<DataTable> GetUserwiseGrievanceList(GrievanceStatusModel obj);
        Result<DataTable> LodgeAppealGrievance(GrievanceAppealModel obj);
    }
}
