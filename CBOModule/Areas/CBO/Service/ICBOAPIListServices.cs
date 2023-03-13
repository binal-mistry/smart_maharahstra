using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Service
{
    public class ICBOAPIListServices : ICBOAPIList
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "ICBOAPIListServices";
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public ICBOAPIListServices(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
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
                if (obj.CBOBasicDetailId != null)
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

                param.Add(_baseRepository.PrepareCommand("@p_commodity1", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Commodity1));
                param.Add(_baseRepository.PrepareCommand("@p_commodity2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Commodity2));
                param.Add(_baseRepository.PrepareCommand("@p_commodity3", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Commodity3));
                param.Add(_baseRepository.PrepareCommand("@p_old_commodity1", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Old_Commodity1));
                param.Add(_baseRepository.PrepareCommand("@p_old_commodity2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Old_Commodity2));
                param.Add(_baseRepository.PrepareCommand("@p_old_commodity3", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Old_Commodity3));
                if (obj.MajorCommoditiesForm1 != null)
                {
                    var MajorCommoditiesForm1 = JsonConvert.SerializeObject(obj.MajorCommoditiesForm1);
                    param.Add(_baseRepository.PrepareCommand("@p_majorcommoditiesform1", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MajorCommoditiesForm1));
                }

                if (obj.MajorCommoditiesForm2 != null)
                {
                    var MajorCommoditiesForm2 = JsonConvert.SerializeObject(obj.MajorCommoditiesForm2);
                    param.Add(_baseRepository.PrepareCommand("@p_majorcommoditiesform2", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, MajorCommoditiesForm2));
                }

                if (obj.MajorCommoditiesForm3 != null)
                {
                    var MajorCommoditiesForm3 = JsonConvert.SerializeObject(obj.MajorCommoditiesForm3);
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
                if (obj.F2DetailId != null)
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

        public Result<string> GetDistrictList(RegistrationFilterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetTalukaList(RegistrationFilterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));

                resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetVillageList(RegistrationFilterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.talukaid));

                resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public string CreateUser(UserModel userModel, string authToken, string refreshTokens)
        {
            DataTable dt = new DataTable();
            DataSet ds;
            ds = new DataSet();
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jstring = JsonConvert.SerializeObject(userModel);
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, userModel.clientid));
            param.Add(_baseRepository.PrepareCommand("@p_realmid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, userModel.realmName));
            param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, userModel.clientid));

            resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            return JsonConvert.SerializeObject(resultList);
            //try
            //{
            //    using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            //    {
            //        string spName = "public.spFetchRoleMenuofClient";

            //        try
            //        {
            //            string cmdText = "SELECT * from " + spName + "('ref1', @p_clientid, @p_realmid, @p_roleid); fetch all in \"ref1\"";

            //            dbconn.Open();
            //            using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
            //            {
            //                cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ClientID);
            //                cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);
            //                cmd.Parameters.AddWithValue("p_roleid", NpgsqlDbType.Text, RoleID);

            //                DataSet ds = new DataSet();
            //                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
            //                adapter.Fill(ds);

            //                if (ds == null)
            //                {
            //                    response = Responses.FailOnError;
            //                }
            //                else if (ds.Tables.Count > 1)
            //                {
            //                    response = Responses.Success;
            //                    return JsonConvert.SerializeObject(ds.Tables[1]);
            //                }
            //                else
            //                    response = Responses.FailOnError;
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            ex.Message.ToString();
            //            response = Responses.FailOnError;
            //            return null;
            //        }
            //    }

            //    //foreach (var item in userModel.id)
            //    //{ 
            //    //var jsonObj = JsonConvert.SerializeObject(userModel);
            //    //string UserAPIUrl = _baseUrl + "api/User/" + userModel.realmName;
            //    //var localResonse = GenerateKeyCloakWebToken(userModel.username, userModel.password, userModel.realmName);
            //    //using (HttpClient createUser = new HttpClient())
            //    //{
            //    //    createUser.DefaultRequestHeaders.Accept.Clear();

            //    //    createUser.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //    //    System.Net.Http.HttpContent httpUserContent = new StringContent(jstring, Encoding.UTF8, "application/json");
            //    //    //Pass access token as authentication parameter .



            //    //    var tokenparam = localResonse.Result.Data.accessToken;
            //    //    createUser.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenparam);
            //    //    //Validate user using email and password.Call Identity Management API .
            //    //    System.Net.Http.HttpResponseMessage UserResponse = createUser.PostAsync(UserAPIUrl, httpUserContent).Result;
            //    //    return JsonConvert.SerializeObject(localResonse);

            //    }

            //catch (Exception ex)
            //{
            //    //CDA.Errorlog(page, Convert.ToString(ex.StackTrace), Convert.ToString(ex.Message), Operation, Convert.ToString(jstring));
            //    return "Failure";
            //}
            //return "Failure";
        }

        //public  async Task<Result<MasterMS.Areas.Master.Models.KeyCloakLoginResponseModel>> GenerateKeyCloakWebToken(string userName, string password, string realmid)
        //{
        //    var resultList = new Result<MasterMS.Areas.Master.Models.KeyCloakLoginResponseModel>();
        //    MasterMS.Areas.Master.Models.KeyCloakLoginModel keyCloakLoginModel = new MasterMS.Areas.Master.Models.KeyCloakLoginModel();
        //    keyCloakLoginModel.realm_id = realmid;

        //    if (realmid == "master")
        //    {
        //        keyCloakLoginModel.client_id = "master";
        //    }
        //    else if (realmid == "Smart_Maharashtra")
        //    {
        //        keyCloakLoginModel.client_id = "Smart_Maharashtra";
        //    }
        //    else if (realmid == "NMDC_Stagging")
        //    {
        //        keyCloakLoginModel.client_id = "NMDC_Stagging";
        //    }
        //    else
        //    {
        //        keyCloakLoginModel.client_id = "MASTER";
        //    }
        //    //Get Client Secret based on client id and relam id of IDAM

        //    var clientSecret = keyCloakLoginModel.GetClientSecret(keyCloakLoginModel.realm_id, keyCloakLoginModel.client_id);

        //    if (clientSecret != "")
        //    {
        //        //keyCloakLoginModel.client_secret = "95bc489c-df3a-4f18-9665-26ca7e61e8ae";
        //        keyCloakLoginModel.client_secret = clientSecret;
        //        keyCloakLoginModel.grant_type = "password";
        //        keyCloakLoginModel.username = userName.ToLower();
        //        keyCloakLoginModel.password = password;
        //        //keyCloakLoginModel.email = password;

        //        MasterMS.Areas.Master.Models.KeyCloakLoginResponseModel responseObj = new MasterMS.Areas.Master.Models.KeyCloakLoginResponseModel();

        //        var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(keyCloakLoginModel));
        //        var response = await CallPostAsyncAPI<object>("api/token/GenerateAccess", jsonObj);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var contents = await response.Content.ReadAsStringAsync();
        //            responseObj = JsonConvert.DeserializeObject<MasterMS.Areas.Master.Models.KeyCloakLoginResponseModel>(contents);
        //            resultList.Data = responseObj;
        //            resultList.Message = response.StatusCode.ToString();
        //            return resultList;
        //        }
        //        resultList.Message = response.StatusCode.ToString();
        //        return resultList;
        //    }
        //    resultList.Message = Microsoft.AspNetCore.Http.StatusCodes.Status500InternalServerError.ToString();
        //    return resultList;
        //}
        //public async Task<HttpResponseMessage> CallPostAsyncAPI<T>(string APIUrl, T request)
        //{

        //     _httpClient = _httpClientFactory.CreateClient();
        //    _httpClient.BaseAddress = new Uri(_baseUrl);
        //    _httpClient.DefaultRequestHeaders.Accept.Clear();
        //    _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //    return await _httpClient.PostAsJsonAsync(APIUrl, request);
        //}

        public Result<string> GetFarmerDetail()
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 10));

                resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> SaveCBORegistationDetail(CBORegistrationDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            // userID = ISDataAccess.FetchUserID(obj.Username, obj.realmname, false);

            //UserEntityModel keycloakRoleModel = new UserEntityModel()
            //{
            //    user_entity_Master_id = 0,
            //    user_entity_id = UserResponse.Content.ReadAsStringAsync().Result.Replace("\"", ""),
            //    role_id = userModel.rolesId,
            //    email = userModel.Email,
            //    email_constraint = userModel.Email,
            //    email_verified = false,
            //    enabled = true,
            //    federation_link = "",
            //    first_name = userModel.firstName,
            //    last_name = userModel.lastName,
            //    realm_id = userModel.realmName,
            //    username = userModel.username,
            //    clientid = userModel.clientid,
            //    isclientadmin = false

            //};
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_registration_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.registrationid));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.district));
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
                param.Add(_baseRepository.PrepareCommand("@p_farmer_detail", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.farmerdetailid));
                param.Add(_baseRepository.PrepareCommand("@p_responsible_manager", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.responsiblemanager));
                param.Add(_baseRepository.PrepareCommand("@p_responsible_manager_mobile", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.responsiblemanagermobile));
                param.Add(_baseRepository.PrepareCommand("@p_cbo_mobile_number", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbomobile));

                resultList = _resultListDI.InsertUpdateResult("cbo.fninsertcboregistrationdata", param);

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        #region Proposal Submission Checklist
        public Result<string> GetProposalSubmissionChecklistMasterData(ProposalSubmissionChecklistMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

                resultList = _resultListDI.SelectResult("cbo.fngetproposalsubmissionchecklistmasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

                resultList = _resultListDI.SelectResult("cbo.fnproposalsubmissionchecklistcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> InsertProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                //param.Add(_baseRepository.PrepareCommand("@p_ischecklistselected", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ischecklistselected));
                //param.Add(_baseRepository.PrepareCommand("@p_checklistmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.proposalSubmissionChecklistMasterId));
                param.Add(_baseRepository.PrepareCommand("@p_selectedchecklistids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.selectedchecklistids));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.createdBy));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnproposalsubmissionchecklistcrud", param);
                return resultList;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
        }
        #endregion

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

        #region Tranche1 Details    

        public Result<string> fatchStageMasterDetails(Tranche1Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fntranche1detailscrud", param);
            return resultList;
        }

        public Result<string> fatchCategoryMasterDetails(Tranche1Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fntranche1detailscrud", param);
            return resultList;
        }
        public Result<string> fatchTranche1Details(Tranche1Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fntranche1detailscrud", param);
            return resultList;
        }
        public Result<DataTable> AddTranche1Details(Tranche1Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_caseid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.caseid));
            param.Add(_baseRepository.PrepareCommand("@p_isopeningdedicatedbankac", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isopeningdedicatedbankac));
            param.Add(_baseRepository.PrepareCommand("@p_bankname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankname));
            param.Add(_baseRepository.PrepareCommand("@p_bankbranchaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankbranchaddress));
            param.Add(_baseRepository.PrepareCommand("@p_bankaccountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankaccountnumber));
            param.Add(_baseRepository.PrepareCommand("@p_ifcscode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ifcscode));
            param.Add(_baseRepository.PrepareCommand("@p_grantagreementdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grantagreementdoc));
            param.Add(_baseRepository.PrepareCommand("@p_sanctionbankloan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sanctionbankloan));
            if (obj.isspecialaccountforsmart != null)
                param.Add(_baseRepository.PrepareCommand("@p_isspecialaccountforsmart", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isspecialaccountforsmart));
            param.Add(_baseRepository.PrepareCommand("@p_ismoneydepositedincurrac", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ismoneydepositedincurrac));
            param.Add(_baseRepository.PrepareCommand("@p_istechnicalapproval", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.istechnicalapproval));
            param.Add(_baseRepository.PrepareCommand("@p_ishiretallypersonbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ishiretallypersonbycbo));
            param.Add(_baseRepository.PrepareCommand("@p_ispurchaseoftallyacbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispurchaseoftallyacbycbo));
            param.Add(_baseRepository.PrepareCommand("@p_firsttranchecertificates", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.firsttranchecertificates));
            param.Add(_baseRepository.PrepareCommand("@p_tranchedetail_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.tranchedetail)));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche1detailscrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateTranche1Details(Tranche1Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_caseid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.caseid));
            param.Add(_baseRepository.PrepareCommand("@p_isopeningdedicatedbankac", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isopeningdedicatedbankac));
            param.Add(_baseRepository.PrepareCommand("@p_bankname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankname));
            param.Add(_baseRepository.PrepareCommand("@p_bankbranchaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankbranchaddress));
            param.Add(_baseRepository.PrepareCommand("@p_bankaccountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankaccountnumber));
            param.Add(_baseRepository.PrepareCommand("@p_ifcscode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ifcscode));
            param.Add(_baseRepository.PrepareCommand("@p_grantagreementdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grantagreementdoc));
            param.Add(_baseRepository.PrepareCommand("@p_sanctionbankloan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sanctionbankloan));
            if (obj.isspecialaccountforsmart != null)
                param.Add(_baseRepository.PrepareCommand("@p_isspecialaccountforsmart", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isspecialaccountforsmart));
            param.Add(_baseRepository.PrepareCommand("@p_isspecialaccountforsmart", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isspecialaccountforsmart));
            param.Add(_baseRepository.PrepareCommand("@p_ismoneydepositedincurrac", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ismoneydepositedincurrac));
            param.Add(_baseRepository.PrepareCommand("@p_istechnicalapproval", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.istechnicalapproval));
            param.Add(_baseRepository.PrepareCommand("@p_ishiretallypersonbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ishiretallypersonbycbo));
            param.Add(_baseRepository.PrepareCommand("@p_ispurchaseoftallyacbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispurchaseoftallyacbycbo));
            param.Add(_baseRepository.PrepareCommand("@p_firsttranchecertificates", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.firsttranchecertificates));
            if (obj.tranchedetail != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tranchedetail_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.tranchedetail)));
            }
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche1detailscrud", param);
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
            param.Add(_baseRepository.PrepareCommand("@p_utilizationcertificatehiredbycbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.utilizationcertificatehiredbycbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofloanaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofloanaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofcurrentaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_cboattestedcpoiesofinvoiceforexpendituredoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboattestedcpoiesofinvoiceforexpendituredoc));
            if (obj.isdepositionofequivalentbeneficiarycontributionbyCBO != null)
                param.Add(_baseRepository.PrepareCommand("@p_isdepositionofequivalentbeneficiarycontributionbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isdepositionofequivalentbeneficiarycontributionbyCBO));
            if (obj.attestedcopyofbankpassbookofspecialaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofspecialaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofspecialaccountofcbodoc));
            if (obj.isinspectionbytheconcerneddiuaccountant != null)
                param.Add(_baseRepository.PrepareCommand("@p_isinspectionbytheconcerneddiuaccountant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isinspectionbytheconcerneddiuaccountant));
            if (obj.isfieldvisitbythetecnicalteamoftheproject != null)
                param.Add(_baseRepository.PrepareCommand("@p_isfieldvisitbythetecnicalteamoftheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfieldvisitbythetecnicalteamoftheproject));
            if (obj.secondtranchedemandcertificates != null)
                param.Add(_baseRepository.PrepareCommand("@p_secondtranchedemandcertificates", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.secondtranchedemandcertificates));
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
            param.Add(_baseRepository.PrepareCommand("@p_utilizationcertificatehiredbycbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.utilizationcertificatehiredbycbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofloanaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofloanaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofcurrentaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_cboattestedcpoiesofinvoiceforexpendituredoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboattestedcpoiesofinvoiceforexpendituredoc));
            if (obj.isdepositionofequivalentbeneficiarycontributionbyCBO != null)
                param.Add(_baseRepository.PrepareCommand("@p_isdepositionofequivalentbeneficiarycontributionbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isdepositionofequivalentbeneficiarycontributionbyCBO));
            if (obj.attestedcopyofbankpassbookofspecialaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofspecialaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofspecialaccountofcbodoc));
            if (obj.isinspectionbytheconcerneddiuaccountant != null)
                param.Add(_baseRepository.PrepareCommand("@p_isinspectionbytheconcerneddiuaccountant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isinspectionbytheconcerneddiuaccountant));
            if (obj.isfieldvisitbythetecnicalteamoftheproject != null)
                param.Add(_baseRepository.PrepareCommand("@p_isfieldvisitbythetecnicalteamoftheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfieldvisitbythetecnicalteamoftheproject));
            if (obj.secondtranchedemandcertificates != null)
                param.Add(_baseRepository.PrepareCommand("@p_secondtranchedemandcertificates", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.secondtranchedemandcertificates));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche2detailscrud", param);
            return resultList;
        }
        #endregion

        #region Proposal Submission Proposal
        public Result<string> GetProposalSubmissionProposalData(ProposalSubmissionProposalModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

                resultList = _resultListDI.SelectResult("cbo.fninsertproposalsubmissionproposal", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<DataTable> InsertProposalSubmissionProposal(ProposalSubmissionProposalModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.landownerdoc != null)
                    param.Add(_baseRepository.PrepareCommand("@p_landownerdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.landownerdoc));
                if (obj.civilworkdoc1 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_civilworkdoc1", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.civilworkdoc1));
                if (obj.civilworkdoc2 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_civilworkdoc2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.civilworkdoc2));
                if (obj.machineryqoutedoc1 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc1", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc1));
                if (obj.machineryqoutedoc2 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc2));
                if (obj.machineryqoutedoc3 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc3", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc3));
                if (obj.machineryqoutedoc4 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc4", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc4));
                if (obj.machineryqoutedoc5 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc5", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc5));
                if (obj.machineryqoutedoc6 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc6", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc6));
                if (obj.machineryqoutedoc7 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc7", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc7));
                if (obj.machineryqoutedoc8 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc8", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc8));
                if (obj.machineryqoutedoc9 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc9", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc9));
                if (obj.machineryqoutedoc10 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_machineryqoutedoc10", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.machineryqoutedoc10));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

                resultList = _resultListDI.InsertUpdateResult("cbo.fninsertproposalsubmissionproposal", param);
                return resultList;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
        }
        #endregion

        #region Tranche3 Details        
        public Result<string> fatchTranche3Details(Tranche3Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fntranche3detailscrud", param);
            return resultList;
        }
        public Result<DataTable> AddTranche3Details(Tranche3Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_caseid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.caseid));
            param.Add(_baseRepository.PrepareCommand("@p_istotalamountrisedforfirsttrancheisexpended", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.istotalamountrisedforfirsttrancheisexpended));
            param.Add(_baseRepository.PrepareCommand("@p_utilizationcertificatehiredbycbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.utilizationcertificatehiredbycbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofloanaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofloanaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofcurrentaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_cboattestedcpoiesofinvoiceforexpendituredoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboattestedcpoiesofinvoiceforexpendituredoc));
            if (obj.isdepositionofequivalentbeneficiarycontributionbyCBO != null)
                param.Add(_baseRepository.PrepareCommand("@p_isdepositionofequivalentbeneficiarycontributionbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isdepositionofequivalentbeneficiarycontributionbyCBO));
            if (obj.attestedcopyofbankpassbookofspecialaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofspecialaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofspecialaccountofcbodoc));
            if (obj.isinspectionbytheconcerneddiuaccountant != null)
                param.Add(_baseRepository.PrepareCommand("@p_isinspectionbytheconcerneddiuaccountant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isinspectionbytheconcerneddiuaccountant));
            if (obj.isfieldvisitbythetecnicalteamoftheproject != null)
                param.Add(_baseRepository.PrepareCommand("@p_isfieldvisitbythetecnicalteamoftheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfieldvisitbythetecnicalteamoftheproject));
            if (obj.thirdtranchedemandcertificatesdoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_thirdtranchedemandcertificatesdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.thirdtranchedemandcertificatesdoc));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche3detailscrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateTranche3Details(Tranche3Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_caseid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.caseid));
            param.Add(_baseRepository.PrepareCommand("@p_istotalamountrisedforfirsttrancheisexpended", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.istotalamountrisedforfirsttrancheisexpended));
            param.Add(_baseRepository.PrepareCommand("@p_utilizationcertificatehiredbycbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.utilizationcertificatehiredbycbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofloanaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofloanaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofcurrentaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_cboattestedcpoiesofinvoiceforexpendituredoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboattestedcpoiesofinvoiceforexpendituredoc));
            if (obj.isdepositionofequivalentbeneficiarycontributionbyCBO != null)
                param.Add(_baseRepository.PrepareCommand("@p_isdepositionofequivalentbeneficiarycontributionbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isdepositionofequivalentbeneficiarycontributionbyCBO));
            if (obj.attestedcopyofbankpassbookofspecialaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofspecialaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofspecialaccountofcbodoc));
            if (obj.isinspectionbytheconcerneddiuaccountant != null)
                param.Add(_baseRepository.PrepareCommand("@p_isinspectionbytheconcerneddiuaccountant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isinspectionbytheconcerneddiuaccountant));
            if (obj.isfieldvisitbythetecnicalteamoftheproject != null)
                param.Add(_baseRepository.PrepareCommand("@p_isfieldvisitbythetecnicalteamoftheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfieldvisitbythetecnicalteamoftheproject));
            if (obj.thirdtranchedemandcertificatesdoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_thirdtranchedemandcertificatesdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.thirdtranchedemandcertificatesdoc));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche3detailscrud", param);
            return resultList;
        }
        #endregion

        #region Tranche4 Details        
        public Result<string> fatchTranche4Details(Tranche4Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fntranche4detailscrud", param);
            return resultList;
        }
        public Result<DataTable> AddTranche4Details(Tranche4Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_isauditbythecaappointedbytheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isauditbythecaappointedbytheproject));
            param.Add(_baseRepository.PrepareCommand("@p_isfieldvisitbythetecnicalteamoftheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfieldvisitbythetecnicalteamoftheproject));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookloanamountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyOfbankpassbookloanamountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche4detailscrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateTranche4Details(Tranche4Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isauditbythecaappointedbytheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isauditbythecaappointedbytheproject));
            param.Add(_baseRepository.PrepareCommand("@p_isfieldvisitbythetecnicalteamoftheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfieldvisitbythetecnicalteamoftheproject));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookloanamountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyOfbankpassbookloanamountofcbodoc));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche4detailscrud", param);
            return resultList;
        }
        #endregion
    }
}
