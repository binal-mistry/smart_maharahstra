using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System.Data;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICBOAudit
    {
        Result<string> GetAuditTypeList();

        Result<string> GetPendingCBOList(CBOAuditModel obj);

        Result<string> GetPreAuditOneMasterData(CBOAuditModel obj);
        Result<string> GetCBOLevelRevertMessage(CBOAuditModel obj);

        Result<DataTable> SavePreAuditOneDetails(PreAuditOneModel obj);

        Result<string> GetAuditOneMasterData(CBOAuditModel obj);

        Result<DataTable> SaveAuditOneDetails(AuditOneModel obj);

        Result<string> GetAuditOneCBOList(CBOAuditModel obj);
        Result<string> GetAuditOneStatus(CBOAuditModel obj);

        Result<string> GetCBOAuditReportData(CBOAuditModel obj);

        Result<string> GetAuditOneComplianceLog(AuditOneModel obj);
    }
}
