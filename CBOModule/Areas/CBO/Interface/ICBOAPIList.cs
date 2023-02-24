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

        #region Proposal Sanction Details
        Result<string> fatchProposalSanctionDetails(ProposalSanctionModel obj);
        Result<DataTable> AddProposalSanctionDetails(ProposalSanctionModel obj);
        Result<DataTable> UpdateProposalSanctionDetails(ProposalSanctionModel obj);
        #endregion

        #region Tranche2 Details
        Result<string> fatchCaseMaster();
        Result<string> fatchTranche2Details(Tranche2Model obj);
        Result<DataTable> AddTranche2Details(Tranche2Model obj);
        Result<DataTable> UpdateTranche2Details(Tranche2Model obj);
        #endregion
    }
}
