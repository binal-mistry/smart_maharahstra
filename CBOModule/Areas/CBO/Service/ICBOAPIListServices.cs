using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Service
{
    public class ICBOAPIListServices : ICBOAPIList
    {
        ICustomLogger _customLogger;
        string page = "ICBOAPIListServices";

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public ICBOAPIListServices(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> GenerateUniqueCBOCOde(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.SelectResult("CBO.FnGenerateUniqueCBOCOde", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> InsertCBOFormatOneDetails(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                param.Add(_baseRepository.PrepareCommand("@p_cbouniquecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOUniqueCode));
                param.Add(_baseRepository.PrepareCommand("@p_cbomastertypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CBOMasterTypeId));
                param.Add(_baseRepository.PrepareCommand("@p_cbobasicdetailid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CBOBasicDetailId));

                param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOName));
                param.Add(_baseRepository.PrepareCommand("@p_cbotype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CBOType));
                param.Add(_baseRepository.PrepareCommand("@p_promotedby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.PromotedBy));
                param.Add(_baseRepository.PrepareCommand("@p_communicationaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CommunicationAddress));
                param.Add(_baseRepository.PrepareCommand("@p_comdistrictdid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ComDistrictdId));
                param.Add(_baseRepository.PrepareCommand("@p_comtalukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ComTalukaId));
                param.Add(_baseRepository.PrepareCommand("@p_comvillageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ComVillageId));
                param.Add(_baseRepository.PrepareCommand("@p_compincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ComPincode));

                param.Add(_baseRepository.PrepareCommand("@p_addressperregistration", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AddressPerRegistration));
                param.Add(_baseRepository.PrepareCommand("@p_regdistrictdid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RegDistrictdId));
                param.Add(_baseRepository.PrepareCommand("@p_regtalukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RegTalukaId));
                param.Add(_baseRepository.PrepareCommand("@p_regvillageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RegVillageId));
                param.Add(_baseRepository.PrepareCommand("@p_regpincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegPincode));

                param.Add(_baseRepository.PrepareCommand("@p_rdfirstname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDFirstName));
                param.Add(_baseRepository.PrepareCommand("@p_rdmiddlename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDMiddleName));
                param.Add(_baseRepository.PrepareCommand("@p_rdlastname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDLastName));
                param.Add(_baseRepository.PrepareCommand("@p_rdaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDAddress));
                param.Add(_baseRepository.PrepareCommand("@p_rddistrictid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RDDistrictId));
                param.Add(_baseRepository.PrepareCommand("@p_rdtalukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RDTalukaId));
                param.Add(_baseRepository.PrepareCommand("@p_rdvillageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RDVillageId));
                param.Add(_baseRepository.PrepareCommand("@p_rdpincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDPincode));
                param.Add(_baseRepository.PrepareCommand("@p_rdmobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDMobileNo));
                param.Add(_baseRepository.PrepareCommand("@p_rdemailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDEmailId));

                param.Add(_baseRepository.PrepareCommand("@p_ceofirstname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOFirstName));
                param.Add(_baseRepository.PrepareCommand("@p_ceomiddlename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOMiddleName));
                param.Add(_baseRepository.PrepareCommand("@p_ceolastname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOLastName));
                param.Add(_baseRepository.PrepareCommand("@p_ceoaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOAddress));
                param.Add(_baseRepository.PrepareCommand("@p_ceodistrictid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CEODistrictId));
                param.Add(_baseRepository.PrepareCommand("@p_ceotalukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CEOTalukaId));
                param.Add(_baseRepository.PrepareCommand("@p_ceovillageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CEOVillageId));
                param.Add(_baseRepository.PrepareCommand("@p_ceopincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOPincode));
                param.Add(_baseRepository.PrepareCommand("@p_ceomobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOMobileNo));
                param.Add(_baseRepository.PrepareCommand("@p_ceoemailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOEmailId));

                param.Add(_baseRepository.PrepareCommand("@p_registeredcommunityorg", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RegisteredCommunityOrg));
                param.Add(_baseRepository.PrepareCommand("@p_govagencyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GovAgencyId == null ? 0 : obj.GovAgencyId));
                param.Add(_baseRepository.PrepareCommand("@p_registrationdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, Convert.ToString(obj.RegistrationDate)));
                param.Add(_baseRepository.PrepareCommand("@p_registrationno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationNo));
                param.Add(_baseRepository.PrepareCommand("@p_registrationcertificate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationCertificate));
                param.Add(_baseRepository.PrepareCommand("@p_sharecapital", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ShareCapital));

                param.Add(_baseRepository.PrepareCommand("@p_productionchallengeproblem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ProductionChallengeProblem));
                param.Add(_baseRepository.PrepareCommand("@p_postproductionchallengeproblem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PostProductionChallengeProblem));
                param.Add(_baseRepository.PrepareCommand("@p_marketchallengeproblem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MarketChallengeProblem));
                param.Add(_baseRepository.PrepareCommand("@p_financechallengeproblem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinanceChallengeProblem));
                param.Add(_baseRepository.PrepareCommand("@p_f1providedinfostatus", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.F1ProvidedInfoStatus == null ? false : obj.F1ProvidedInfoStatus));

                if (obj.ShareholderForm != null)
                {
                    var ShareholderFormData = JsonConvert.SerializeObject(obj.ShareholderForm);
                    param.Add(_baseRepository.PrepareCommand("@p_shareholderform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ShareholderFormData));
                }

                if (obj.ShareholderDetailsForm != null)
                {
                    var ShareholderDetailsForm = JsonConvert.SerializeObject(obj.ShareholderDetailsForm);
                    param.Add(_baseRepository.PrepareCommand("@p_shareholderdetailsform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ShareholderDetailsForm));
                }

                if (obj.NonShareholderDetailsForm != null)
                {
                    var NonShareholderDetailsForm = JsonConvert.SerializeObject(obj.NonShareholderDetailsForm);
                    param.Add(_baseRepository.PrepareCommand("@p_nonshareholderdetailsform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, NonShareholderDetailsForm));
                }

                if (obj.CBOBODForm != null)
                {
                    var CBOBODForm = JsonConvert.SerializeObject(obj.CBOBODForm);
                    param.Add(_baseRepository.PrepareCommand("@p_cbobodform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, CBOBODForm));
                }

                if (obj.CBOFinancialDetailsForm != null)
                {
                    var CBOFinancialDetailsForm = JsonConvert.SerializeObject(obj.CBOFinancialDetailsForm);
                    param.Add(_baseRepository.PrepareCommand("@p_cbofinancialdetailsform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, CBOFinancialDetailsForm));
                }

                if (obj.AnnualGeneralMeetingForm != null)
                {
                    var AnnualGeneralMeetingForm = JsonConvert.SerializeObject(obj.AnnualGeneralMeetingForm);
                    param.Add(_baseRepository.PrepareCommand("@p_annualgeneralmeetingform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, AnnualGeneralMeetingForm));
                }

                if (obj.CropProductionShareholderForm != null)
                {
                    var CropProductionShareholderForm = JsonConvert.SerializeObject(obj.CropProductionShareholderForm);
                    param.Add(_baseRepository.PrepareCommand("@p_cropproductionshareholderform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, CropProductionShareholderForm));
                }

                if (obj.CropProductionNonShareholderForm != null)
                {
                    var CropProductionNonShareholderForm = JsonConvert.SerializeObject(obj.CropProductionNonShareholderForm);
                    param.Add(_baseRepository.PrepareCommand("@p_cropproductionnonshareholderform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, CropProductionNonShareholderForm));
                }

                if (obj.MarketableAggregationShareholdersForm != null)
                {
                    var MarketableAggregationShareholdersForm = JsonConvert.SerializeObject(obj.MarketableAggregationShareholdersForm);
                    param.Add(_baseRepository.PrepareCommand("@p_marketableaggregationshareholdersform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MarketableAggregationShareholdersForm));
                }

                if (obj.MarketableAggregationNonShareholdersForm != null)
                {
                    var MarketableAggregationNonShareholdersForm = JsonConvert.SerializeObject(obj.MarketableAggregationNonShareholdersForm);
                    param.Add(_baseRepository.PrepareCommand("@p_marketableaggregationnonshareholdersform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MarketableAggregationNonShareholdersForm));
                }

                if (obj.MovableImmovableAssetsForm != null)
                {
                    var MovableImmovableAssetsForm = JsonConvert.SerializeObject(obj.MovableImmovableAssetsForm);
                    param.Add(_baseRepository.PrepareCommand("@p_movableimmovableassetsform", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MovableImmovableAssetsForm));
                }

                if (obj.MajorCommoditiesForm1 != null)
                {
                    var MajorCommoditiesForm1 = JsonConvert.SerializeObject(obj.MajorCommoditiesForm1);
                    param.Add(_baseRepository.PrepareCommand("@p_commodity1", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Commodity1));
                    param.Add(_baseRepository.PrepareCommand("@p_majorcommoditiesform1", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MajorCommoditiesForm1));
                }

                if (obj.MajorCommoditiesForm2 != null)
                {
                    var MajorCommoditiesForm2 = JsonConvert.SerializeObject(obj.MajorCommoditiesForm2);
                    param.Add(_baseRepository.PrepareCommand("@p_commodity2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Commodity2));
                    param.Add(_baseRepository.PrepareCommand("@p_majorcommoditiesform2", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MajorCommoditiesForm2));
                }

                if (obj.MajorCommoditiesForm3 != null)
                {
                    var MajorCommoditiesForm3 = JsonConvert.SerializeObject(obj.MajorCommoditiesForm3);
                    param.Add(_baseRepository.PrepareCommand("@p_commodity3", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Commodity3));
                    param.Add(_baseRepository.PrepareCommand("@p_majorcommoditiesform3", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MajorCommoditiesForm3));
                }

                resultList = _resultListDI.InsertUpdateResult("CBO.FnInsertCBOFormatOneData", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> InsertCBOFormatTwoDetails(CBOFormat2Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                param.Add(_baseRepository.PrepareCommand("@p_cbouniquecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOUniqueCode));
                param.Add(_baseRepository.PrepareCommand("@p_cbomastertypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CBOMasterTypeId));
                param.Add(_baseRepository.PrepareCommand("@p_f2detailid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.F2DetailId));

                param.Add(_baseRepository.PrepareCommand("@p_buyername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyerName));
                param.Add(_baseRepository.PrepareCommand("@p_regunderact", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegUnderAct));
                param.Add(_baseRepository.PrepareCommand("@p_registrationno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationNo));
                param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Address));
                param.Add(_baseRepository.PrepareCommand("@p_responsibleperson", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ResponsiblePerson));
                param.Add(_baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MobileNo));
                param.Add(_baseRepository.PrepareCommand("@p_website", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Website));
                param.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.EmailId));
                param.Add(_baseRepository.PrepareCommand("@p_aboutbuyer", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AboutBuyer));
                param.Add(_baseRepository.PrepareCommand("@p_providedinfostatus", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.F2ProvidedInfoStatus));

                if (obj.InfraDetails != null)
                {
                    var ExistingInfrastructureData = JsonConvert.SerializeObject(obj.InfraDetails);
                    param.Add(_baseRepository.PrepareCommand("@p_infrastructuredetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ExistingInfrastructureData));
                }

                resultList = _resultListDI.InsertUpdateResult("CBO.FnInsertCBOFormatTwoData", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> InsertCBOFormat4Details(CBOFormat4Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                param.Add(_baseRepository.PrepareCommand("@p_cbouniquecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOUniqueCode));
                param.Add(_baseRepository.PrepareCommand("@p_cbomastertypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CBOMasterTypeId));
                param.Add(_baseRepository.PrepareCommand("@p_f4detailid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.F4DetailId == null ? 0 : obj.F4DetailId));

                param.Add(_baseRepository.PrepareCommand("@p_f4subprojectobjectives", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.F4SubProjectObjectives));
                param.Add(_baseRepository.PrepareCommand("@p_f4subprojectexpectedbenefits", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.F4SubProjectExpectedbenefits));
                param.Add(_baseRepository.PrepareCommand("@p_f4expectedincreaseincome", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.F4ExpectedIncreaseIncome));
                param.Add(_baseRepository.PrepareCommand("@p_f4providedinfostatus", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.F4ProvidedInfoStatus));

                if (obj.InterventionsSubProjectForm != null)
                {
                    var MAPInterventionsSubProjectData = JsonConvert.SerializeObject(obj.InterventionsSubProjectForm);
                    param.Add(_baseRepository.PrepareCommand("@p_mapinterventionssubprojectdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MAPInterventionsSubProjectData));
                }

                if (obj.ProposedMeansFinanceForm != null)
                {
                    var MAPProposedMeansFinanceFormData = JsonConvert.SerializeObject(obj.ProposedMeansFinanceForm);
                    param.Add(_baseRepository.PrepareCommand("@p_mapproposedmeansfinanceformdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MAPProposedMeansFinanceFormData));
                }

                resultList = _resultListDI.InsertUpdateResult("CBO.FnInsertCBOFormat4Data", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        #region Proposal Sanction Details
        public Result<string> fatchProposalSanctionDetails(ProposalSanctionModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnproposalsanctiondetailscrud", param);
            return resultList;
        }
        public Result<DataTable> AddProposalSanctionDetails(ProposalSanctionModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_spacnumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.spacnumber));
            param.Add(_baseRepository.PrepareCommand("@p_spacdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.spacdate)));
            param.Add(_baseRepository.PrepareCommand("@p_ordernumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ordernumber));
            param.Add(_baseRepository.PrepareCommand("@p_orderdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.orderdate)));
            param.Add(_baseRepository.PrepareCommand("@p_detailscomponentwisedetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.detailscomponentwisedetails));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnproposalsanctiondetailscrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateProposalSanctionDetails(ProposalSanctionModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_spacnumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.spacnumber));
            param.Add(_baseRepository.PrepareCommand("@p_spacdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.spacdate)));
            param.Add(_baseRepository.PrepareCommand("@p_ordernumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ordernumber));
            param.Add(_baseRepository.PrepareCommand("@p_orderdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.orderdate)));
            param.Add(_baseRepository.PrepareCommand("@p_detailscomponentwisedetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.detailscomponentwisedetails));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnproposalsanctiondetailscrud", param);
            return resultList;
        }
        #endregion

        #region Tranche2 Details

        public Result<string> fatchCaseMaster()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("cbo.fngetcasemaster", param);
            return resultList;
        }
        public Result<string> fatchTranche2Details(Tranche2Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fntranche2detailscrud", param);
            return resultList;
        }
        public Result<DataTable> AddTranche2Details(Tranche2Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_caseid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.caseid));
            param.Add(_baseRepository.PrepareCommand("@p_istotalamountrisedforfirsttrancheisexpended", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.istotalamountrisedforfirsttrancheisexpended));
            param.Add(_baseRepository.PrepareCommand("@p_utilizationcertificatehiredbycbodoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.utilizationcertificatehiredbycbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofloanaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.attestedcopyofbankpassbookofloanaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofcurrentaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_cboattestedcpoiesofinvoiceforexpendituredoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cboattestedcpoiesofinvoiceforexpendituredoc));
            if (obj.isdepositionofequivalentbeneficiarycontributionbyCBO != null)
                param.Add(_baseRepository.PrepareCommand("@p_isdepositionofequivalentbeneficiarycontributionbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isdepositionofequivalentbeneficiarycontributionbyCBO));
            if (obj.attestedcopyofbankpassbookofspecialaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofspecialaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.attestedcopyofbankpassbookofspecialaccountofcbodoc));
            if (obj.isinspectionbytheconcerneddiuaccountant != null)
                param.Add(_baseRepository.PrepareCommand("@p_isinspectionbytheconcerneddiuaccountant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isinspectionbytheconcerneddiuaccountant));
            if (obj.isfieldvisitbythetecnicalteamoftheproject != null)
                param.Add(_baseRepository.PrepareCommand("@p_isfieldvisitbythetecnicalteamoftheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfieldvisitbythetecnicalteamoftheproject));
            if (obj.secondtranchedemandcertificates != null)
                param.Add(_baseRepository.PrepareCommand("@p_secondtranchedemandcertificates", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.secondtranchedemandcertificates));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche2detailscrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateTranche2Details(Tranche2Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_caseid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.caseid));
            param.Add(_baseRepository.PrepareCommand("@p_istotalamountrisedforfirsttrancheisexpended", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.istotalamountrisedforfirsttrancheisexpended));
            param.Add(_baseRepository.PrepareCommand("@p_utilizationcertificatehiredbycbodoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.utilizationcertificatehiredbycbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofloanaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.attestedcopyofbankpassbookofloanaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofcurrentaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_cboattestedcpoiesofinvoiceforexpendituredoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cboattestedcpoiesofinvoiceforexpendituredoc));
            if (obj.isdepositionofequivalentbeneficiarycontributionbyCBO != null)
                param.Add(_baseRepository.PrepareCommand("@p_isdepositionofequivalentbeneficiarycontributionbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isdepositionofequivalentbeneficiarycontributionbyCBO));
            if (obj.attestedcopyofbankpassbookofspecialaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofspecialaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.attestedcopyofbankpassbookofspecialaccountofcbodoc));
            if (obj.isinspectionbytheconcerneddiuaccountant != null)
                param.Add(_baseRepository.PrepareCommand("@p_isinspectionbytheconcerneddiuaccountant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isinspectionbytheconcerneddiuaccountant));
            if (obj.isfieldvisitbythetecnicalteamoftheproject != null)
                param.Add(_baseRepository.PrepareCommand("@p_isfieldvisitbythetecnicalteamoftheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfieldvisitbythetecnicalteamoftheproject));
            if (obj.secondtranchedemandcertificates != null)
                param.Add(_baseRepository.PrepareCommand("@p_secondtranchedemandcertificates", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.secondtranchedemandcertificates));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche2detailscrud", param);
            return resultList;
        }
        #endregion
    }
}
