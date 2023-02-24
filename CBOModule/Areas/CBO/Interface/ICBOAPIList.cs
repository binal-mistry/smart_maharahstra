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
        Result<string> GetDistrictList(RegistrationFilterModel obj);
        Result<string> GetTalukaList(RegistrationFilterModel obj);
        Result<string> GetVillageList(RegistrationFilterModel obj);
        Result<string> GetFarmerDetail();
        Result<DataTable> SaveCBORegistationDetail(CBORegistrationDataModel obj);

        public string CreateUser(UserModel userModel, string authToken, string refreshTokens);
        //public Task<Result<KeyCloakLoginResponseModel>> GenerateKeyCloakWebToken(string userName, string password, string realmid);
        Result<string> GetProposalSubmissionChecklistMasterData(ProposalSubmissionChecklistMasterModel obj);
        Result<string> GetProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj);
        Result<DataTable> InsertProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj);
    }
}
