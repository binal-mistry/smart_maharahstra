using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System.Data;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICBOAudit
    {
        Result<string> GetAuditTypeList();
        Result<string> GetSpecialAuditDetails(CBOAuditModel obj);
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

        Result<string> GetPreAuditTwoPendingCBOList(CBOAuditModel obj);

        Result<string> GetPreAuditTwoMasterData(CBOAuditModel obj);

        Result<DataTable> SavePreAuditTwoDetails(PreAuditOneModel obj);

        Result<string> GetAuditTwoMasterData(CBOAuditModel obj);

        Result<DataTable> SaveAuditTwoDetails(AuditOneModel obj);

        Result<string> GetAuditTwoCBOList(CBOAuditModel obj);
        Result<string> GetAuditTwoStatus(CBOAuditModel obj);

        Result<string> GetAuditTwoComplianceLog(AuditOneModel obj);

        Result<string> GetCBOAuditorMappingData(CBOAuditModel obj);

        Result<DataTable> SaveCBOAuditorMappingData(cboAuditorMappingModel obj);

        Result<string> GetSpecialPreAuditPendingCBOList(CBOAuditModel obj);

        Result<string> GetSpecialPreAuditMasterData(CBOAuditModel obj);

        Result<DataTable> SaveSpecialPreAuditDetails(PreAuditOneModel obj);

        Result<string> GetSpecialAuditMasterData(CBOAuditModel obj);

        Result<DataTable> SaveSpecialAuditDetails(AuditOneModel obj);

        Result<string> GetSpecialAuditCBOList(CBOAuditModel obj);
        Result<string> GetSpecialAuditStatus(CBOAuditModel obj);

        Result<string> GetSpecialAuditComplianceLog(AuditOneModel obj);
    }
}
