using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICBOAPIList
    {
        Result<string> GenerateUniqueCBOCOde(CBOAPIModel obj);
        Result<DataTable> InsertCBOFormatOneDetails(CBOAPIModel obj);
        Result<DataTable> InsertCBOFormatTwoDetails(CBOFormat2Model obj);
        Result<DataTable> InsertCBOFormat4Details(CBOFormat4Model obj);
        Result<string> GetProposalSubmissionChecklistMasterData(ProposalSubmissionChecklistMasterModel obj);
        Result<string> GetProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj);
        Result<DataTable> InsertProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj);
        Result<string> GetProposalSubmissionProposalData(ProposalSubmissionProposalModel obj);
        Result<DataTable> InsertProposalSubmissionProposal(ProposalSubmissionProposalModel obj);
    }
}
