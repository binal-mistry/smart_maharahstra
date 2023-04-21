using FinanceModule.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Interface
{
    public interface IAuditRegistration
    {
        Result<DataTable> SaveAuditorRegistationDetails(AuditorRegistrationModel obj);
    }
}
