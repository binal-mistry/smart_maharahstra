using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using UserManagementMS.Areas.Login.Models;

namespace UserManagementMS.Areas.Login.Interface
{
    public interface ILoginUserService
    {
        List<LoginActiveUserModel> LoginActiveUser();
    }
}
