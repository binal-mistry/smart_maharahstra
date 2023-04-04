using GrievanceMS.Areas.AdminGrievance.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GrievanceMS.Areas.Classes.CommonModels;

namespace GrievanceMS.Areas.AdminGrievance.Interface
{
    public interface IGrievanceAdminPanel
    {
        Result<string> GetUserwiseGrievanceList(CommonGetListModel obj);
        Result<string> GetAssignedGrievanceCount(CommonGetListModel obj);
        Result<string> GetGrievanceHistoryLog(CommonGetListModel obj);
        Result<string> GetPopupNotificationData(CommonGetListModel obj);
        Result<DataTable> UpdateGrievanceStatus(UpdateGrievanceStatusModel obj, string authToken, string refreshTokens);
    }
}
