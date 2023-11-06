using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using UserManagementMS.Areas.Login.Model;

namespace UserManagementMS.Areas.Login.Interface
{
    public interface ILoginUserService
    {
        List<LoginActiveUserModel> LoginActiveUser();

        bool forgotpassword(string emailid);

        Result<DataTable> CreateotpDetails(otpModel obj);

        Result<DataTable> CreatecbouserotpDetails(otpModel obj);
        Result<DataTable> VerifiedotpDetails(otpModel obj);
        Result<DataTable> ResetUserPassword(otpModel obj);
        Result<string> GetcbouserRegistrationDetails(string userid);
    }
}
