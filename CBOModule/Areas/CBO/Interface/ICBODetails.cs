using SmartMaharashtra.Database.Domain.Common;

using System.Data;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICBODetails
    {
        Result<DataTable> GetCBOandProposalSanctionDetails();
    }
}
