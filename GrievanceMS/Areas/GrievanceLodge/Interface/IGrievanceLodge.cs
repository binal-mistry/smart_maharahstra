using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GrievanceMS.Areas.Classes.CommonModels;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace GrievanceMS.Areas.GrievanceLodge.Interface
{
    public interface IGrievanceLodge
    {
        Result<DataTable> AddRaisedGrievance(LodgeGrievanceModel obj, string authToken, string refreshTokens);
        Result<DataTable> GetOTPCode(OTPVerificationModel obj);
        Result<DataTable> GetVerifyOTPCode(OTPVerificationModel obj);
    }
}
