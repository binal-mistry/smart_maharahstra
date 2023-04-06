using FinanceModule.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Interface
{
    public interface IAuditModule
    {
        Result<string> GetAuditOfficeMasterData(AuditOfficeMaster obj);
        Result<DataTable> AddAuditOfficeMasterData(AuditOfficeMaster obj);
        Result<DataTable> UpdateAuditOfficeMasterData(AuditOfficeMaster obj);
        Result<DataTable> DeleteAuditOfficeMasterData(AuditOfficeMaster obj);
        Result<string> GetOfficeMasterData(OfficeMaster obj);
        Result<DataTable> AddOfficeMasterData(OfficeMaster obj);
        Result<DataTable> UpdateOfficeMasterData(OfficeMaster obj);
        Result<DataTable> DeleteOfficeMasterData(OfficeMaster obj);

    }
}
