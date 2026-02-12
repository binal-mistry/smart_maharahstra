using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using CBOModule.Areas.Shared.Models;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Npgsql;
using SelectPdf;
//using SelectPdf;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Enums.General;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ZXing.QrCode;
using static CBOModule.Areas.CBO.Models.EslipModel;
using ExcelDataReader;
using Microsoft.AspNetCore.Http;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.Caching.Memory;
using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;
using System.Net.Mail;
using MimeKit.Cryptography;
using ServiceStack;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using MasterMS.Areas.Shared.Models;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.EntityFrameworkCore.Internal;
using CBOModule.Areas.Classes;
using ZXing;
using Microsoft.AspNetCore.Mvc;
using SmartMaharashtra.Business.Helpers;
using ServiceStack.Text;
using static CBOModule.Areas.CBO.Models.ReportWizardModels;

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
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private string user_detail = string.Empty;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IMemoryCache _memoryCache;
        private readonly IEmailService _emailService;

        public ICBOAPIListServices(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList,          IHttpClientFactory factory,
            Microsoft.Extensions.Options.IOptions<SMSSettings> smsSettings, Microsoft.Extensions.Options.IOptions<EmailSettings> emailsettings,
            IEmailService emailService, IHostingEnvironment environment, IMemoryCache memoryCache)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
            Constant.EmailSettings = emailsettings.Value;
            Constant.smsSettings = smsSettings.Value;
            _hostingEnvironment = environment;
            _memoryCache = memoryCache;
            _emailService = emailService;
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

                if (obj.AddressPerRegistration != null)
                    param.Add(_baseRepository.PrepareCommand("@p_addressperregistration", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AddressPerRegistration));
                param.Add(_baseRepository.PrepareCommand("@p_regdistrictdid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RegDistrictdId));
                param.Add(_baseRepository.PrepareCommand("@p_regtalukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RegTalukaId));
                param.Add(_baseRepository.PrepareCommand("@p_regvillageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RegVillageId));
                if (obj.RegPincode != null)
                    param.Add(_baseRepository.PrepareCommand("@p_regpincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegPincode));
                if (obj.RDFirstName != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdfirstname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDFirstName));
                if (obj.RDMiddleName != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdmiddlename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDMiddleName));
                if (obj.RDLastName != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdlastname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDLastName));
                if (obj.RDAddress != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDAddress));
                if (obj.RDDistrictId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rddistrictid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RDDistrictId));
                if (obj.RDTalukaId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdtalukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RDTalukaId));
                if (obj.RDVillageId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdvillageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RDVillageId));
                if (obj.RDPincode != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdpincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDPincode));
                if (obj.RDMobileNo != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdmobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDMobileNo));
                if (obj.RDEmailId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_rdemailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RDEmailId));

                if (obj.CEOFirstName != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceofirstname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOFirstName));
                if (obj.CEOMiddleName != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceomiddlename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOMiddleName));
                if (obj.CEOLastName != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceolastname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOLastName));
                if (obj.CEOAddress != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceoaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOAddress));
                if (obj.CEODistrictId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceodistrictid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CEODistrictId));
                if (obj.CEOTalukaId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceotalukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CEOTalukaId));
                if (obj.CEOVillageId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceovillageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CEOVillageId));
                if (obj.CEOPincode != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceopincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOPincode));
                if (obj.CEOMobileNo != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceomobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOMobileNo));
                if (obj.CEOEmailId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ceoemailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CEOEmailId));
                if (obj.RegisteredCommunityOrg != null)
                    param.Add(_baseRepository.PrepareCommand("@p_registeredcommunityorg", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.RegisteredCommunityOrg));
                if (obj.GovAgencyId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_govagencyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GovAgencyId == null ? 0 : obj.GovAgencyId));
                if (obj.RegistrationDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_registrationdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, Convert.ToString(obj.RegistrationDate)));
                if (obj.RegistrationNo != null)
                    param.Add(_baseRepository.PrepareCommand("@p_registrationno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationNo));
                if (obj.RegistrationCertificate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_registrationcertificate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationCertificate));
                if (obj.ShareCapital != null)
                    param.Add(_baseRepository.PrepareCommand("@p_sharecapital", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.ShareCapital));
                if (obj.NoofShareholders != null)
                    param.Add(_baseRepository.PrepareCommand("@p_noofshareholders", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoofShareholders));
                if (obj.ProductionChallengeProblem != null)
                    param.Add(_baseRepository.PrepareCommand("@p_productionchallengeproblem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ProductionChallengeProblem));
                if (obj.PostProductionChallengeProblem != null)
                    param.Add(_baseRepository.PrepareCommand("@p_postproductionchallengeproblem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PostProductionChallengeProblem));
                if (obj.MarketChallengeProblem != null)
                    param.Add(_baseRepository.PrepareCommand("@p_marketchallengeproblem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MarketChallengeProblem));
                if (obj.FinanceChallengeProblem != null)
                    param.Add(_baseRepository.PrepareCommand("@p_financechallengeproblem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinanceChallengeProblem));
                if (obj.F1ProvidedInfoStatus != null)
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
                if (obj.Old_Commodity1 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_old_commodity1", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Old_Commodity1));
                if (obj.Old_Commodity2 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_old_commodity2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Old_Commodity2));
                if (obj.Old_Commodity3 != null)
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
                if (obj.Annexure_A != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_annexure_a", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Annexure_A));
                }
                if (obj.Project_concept_note != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_project_concept_note", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Project_concept_note));
                }
                if (obj.It_return_with_acknowledgement != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_it_return_with_acknowledgement", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.It_return_with_acknowledgement));
                }
                if (obj.Declaration_of_sister_concern_if_any != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_declaration_of_sister_concern_if_any", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Declaration_of_sister_concern_if_any));
                }
                if (obj.Self_funding_declaration != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_self_funding_declaration", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Self_funding_declaration));
                }
                if (obj.Ration_sheet_proof_of_family_separation != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_ration_sheet_proof_of_family_separation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Ration_sheet_proof_of_family_separation));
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

        public Result<DataTable> UpdatePrimarySactionDocumentsDetails(UpdateDocModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if(obj.Check != null)
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                if(!string.IsNullOrEmpty(obj.FileName))
                    param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FileName));
                if (!string.IsNullOrEmpty(obj.CboUserId))
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboUserId));
                if (obj.CBOBasicDetailId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbobasicdetailid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CBOBasicDetailId));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnupdateprimarysactiondocumentsdetails", param);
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
                if (obj.Website != null)
                    param.Add(_baseRepository.PrepareCommand("@p_website", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Website));
                if (obj.EmailId != null)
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
                if (obj.F4SubProjectExpectedbenefits != null)
                    param.Add(_baseRepository.PrepareCommand("@p_f4subprojectexpectedbenefits", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.F4SubProjectExpectedbenefits));
                if (obj.F4ExpectedIncreaseIncome != null)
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

        public Result<DataTable> DeletecbofinancialDetails(CBOFinancialDetailModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));



                resultList = _resultListDI.InsertUpdateResult("cbo.fndeletecbofinancialdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }


        #region CBO Registration      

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
        #endregion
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
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            //param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnproposalsanctiondetailscrud", param);
            return resultList;
        }
        public Result<DataTable> AddProposalSanctionDetails(ProposalSanctionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var param5 = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_spacnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.spacnumber));
            param.Add(_baseRepository.PrepareCommand("@p_spacdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.spacdate));
            param.Add(_baseRepository.PrepareCommand("@p_ordernumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ordernumber));
            param.Add(_baseRepository.PrepareCommand("@p_orderdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.orderdate));
            //param.Add(_baseRepository.PrepareCommand("@p_detailscomponentwisedetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.detailscomponentwisedetails));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            if (obj.spacapprovalfile != null)
                param.Add(_baseRepository.PrepareCommand("@p_spacapprovalfile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.spacapprovalfile));
            param.Add(_baseRepository.PrepareCommand("@p_revisedspac", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.revisedspac));
            if (obj.remark != null)
                param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
            if (obj.revisedspacapprovalfile != null)
                param.Add(_baseRepository.PrepareCommand("@p_revisedspacapprovalfile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.revisedspacapprovalfile));
            param.Add(_baseRepository.PrepareCommand("@p_ciiapproved", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiapproved));
            if (obj.ciiapprovedtotal != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiapprovedtotal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiapprovedtotal));
            if (obj.pcmugrant != null)
                param.Add(_baseRepository.PrepareCommand("@p_pcmugrant", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.pcmugrant));
            if (obj.cbocontribution != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbocontribution", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbocontribution));
            if (obj.sanctiondatdetails > 0)
                param.Add(_baseRepository.PrepareCommand("@p_sanctiondatdetails", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sanctiondatdetails));
            if (obj.ciiapprovalfile != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiapprovalfile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiapprovalfile));
            if (obj.spacapprovalamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_spacapprovalamount", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.spacapprovalamount));
            if (obj.revisedspacamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_revisedspacamount", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.revisedspacamount));
            if (obj.approvedsubproject != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiapprovedsubproject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.approvedsubproject));
            if (obj.moufilename != null)
                param.Add(_baseRepository.PrepareCommand("@p_moufile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.moufilename));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnproposalsanctiondetailscrud", param);

            if (resultList.Data.Rows[0][0].ToString() == "1")
            {
                param5.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param5.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));

                param5.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param5.Add(_baseRepository.PrepareCommand("@p_isproposalsanction", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, true));
                param5.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList5 = _resultListDI.InsertUpdateResult("cbo.fppsectionviewverificationcrud", param5);
            }

            return resultList;
        }
        public Result<DataTable> UpdateProposalSanctionDetails(ProposalSanctionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var param5 = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_spacnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.spacnumber));
            param.Add(_baseRepository.PrepareCommand("@p_spacdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.spacdate));
            param.Add(_baseRepository.PrepareCommand("@p_ordernumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ordernumber));
            param.Add(_baseRepository.PrepareCommand("@p_orderdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.orderdate));
            //param.Add(_baseRepository.PrepareCommand("@p_detailscomponentwisedetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.detailscomponentwisedetails));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            if(obj.spacapprovalfile != null)
                param.Add(_baseRepository.PrepareCommand("@p_spacapprovalfile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.spacapprovalfile));
            param.Add(_baseRepository.PrepareCommand("@p_revisedspac", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.revisedspac));
            if (obj.remark != null)
                param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
            if (obj.revisedspacapprovalfile != null)
                param.Add(_baseRepository.PrepareCommand("@p_revisedspacapprovalfile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.revisedspacapprovalfile));
            param.Add(_baseRepository.PrepareCommand("@p_ciiapproved", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiapproved));
            if (obj.ciiapprovedtotal != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiapprovedtotal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiapprovedtotal));
            if (obj.pcmugrant != null)
                param.Add(_baseRepository.PrepareCommand("@p_pcmugrant", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.pcmugrant));
            if (obj.cbocontribution != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbocontribution", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbocontribution));
            if (obj.sanctiondatdetails > 0)
                param.Add(_baseRepository.PrepareCommand("@p_sanctiondatdetails", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sanctiondatdetails));
            if (obj.ciiapprovalfile != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiapprovalfile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiapprovalfile));
            if (obj.spacapprovalamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_spacapprovalamount", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.spacapprovalamount));
            if (obj.revisedspacamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_revisedspacamount", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.revisedspacamount));
            if (obj.approvedsubproject != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiapprovedsubproject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.approvedsubproject));
            if (obj.moufilename != null)
                param.Add(_baseRepository.PrepareCommand("@p_moufile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.moufilename));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnproposalsanctiondetailscrud", param);

            if (resultList.Data.Rows[0][0].ToString() == "1")
            {
                param5.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param5.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));

                param5.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param5.Add(_baseRepository.PrepareCommand("@p_isproposalsanction", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, true));
                param5.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList5 = _resultListDI.InsertUpdateResult("cbo.fppsectionviewverificationcrud", param5);
            }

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
            if (obj.bankname != null)
                param.Add(_baseRepository.PrepareCommand("@p_bankname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankname));
            //param.Add(_baseRepository.PrepareCommand("@p_bankbranchaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankbranchaddress.Trim()));
            if (obj.bankbranchaddress != null)
                param.Add(_baseRepository.PrepareCommand("@p_bankbranchaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankbranchaddress));
            if (obj.bankaccountnumber != null)
                param.Add(_baseRepository.PrepareCommand("@p_bankaccountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankaccountnumber));
            if (obj.ifcscode != null)
                param.Add(_baseRepository.PrepareCommand("@p_ifcscode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ifcscode));
            if (obj.grantagreementdoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_grantagreementdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grantagreementdoc));
            if (obj.sanctionbankloan != null)
                param.Add(_baseRepository.PrepareCommand("@p_sanctionbankloan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sanctionbankloan));
            if (obj.isspecialaccountforsmart != null)
                param.Add(_baseRepository.PrepareCommand("@p_isspecialaccountforsmart", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isspecialaccountforsmart));
            if (obj.ismoneydepositedincurrac != null)
                param.Add(_baseRepository.PrepareCommand("@p_ismoneydepositedincurrac", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ismoneydepositedincurrac));
            param.Add(_baseRepository.PrepareCommand("@p_istechnicalapproval", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.istechnicalapproval));
            param.Add(_baseRepository.PrepareCommand("@p_ishiretallypersonbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ishiretallypersonbycbo));
            param.Add(_baseRepository.PrepareCommand("@p_ispurchaseoftallyacbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispurchaseoftallyacbycbo));
            if (obj.firsttranchecertificates != null)
                param.Add(_baseRepository.PrepareCommand("@p_firsttranchecertificates", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.firsttranchecertificates));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursed", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursed));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.ordercopy != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopy));
            //param.Add(_baseRepository.PrepareCommand("@p_tranchedetail_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.tranchedetail)));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            if (obj.latestbankstatement != null)
                param.Add(_baseRepository.PrepareCommand("@p_latestbankstatement", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.latestbankstatement));
            if (obj.landingbankname != null)
                param.Add(_baseRepository.PrepareCommand("@p_landingbankname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.landingbankname));
            if (obj.branchname != null)
                param.Add(_baseRepository.PrepareCommand("@p_branchname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.branchname));
            if (obj.nameofbank != null)
                param.Add(_baseRepository.PrepareCommand("@p_nameofbank", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.nameofbank));
            if (obj.accountnumber != null)
                param.Add(_baseRepository.PrepareCommand("@p_accountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.accountnumber));
            param.Add(_baseRepository.PrepareCommand("@p_loanamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.loanamount));
            if (obj.dateofloansaction != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateofloansaction", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateofloansaction)));
            if (obj.insertedbyanotheruser != null && obj.insertedbyanotheruser != string.Empty)
                param.Add(_baseRepository.PrepareCommand("@p_insertedbyanotheruser", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.insertedbyanotheruser));
            if (obj.grantagreementdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_grantagreementdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.grantagreementdate)));
            param.Add(_baseRepository.PrepareCommand("@p_firstinstallmentdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.firstinstallmentgrantdemanddate)));
            param.Add(_baseRepository.PrepareCommand("@p_isaifcaseapproval", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isaifcaseapproval));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedparta", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedparta));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedpartb", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedpartb));
            if(obj.dateb != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateb", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateb)));
            if (obj.ordercopyb != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopyb", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopyb));
            if (obj.ciiamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiamount", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiamount));
            if (obj.ciidate != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciidate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciidate));
            if (obj.ciiordercopy != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiordercopy));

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
            if (obj.bankname != null)
                param.Add(_baseRepository.PrepareCommand("@p_bankname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankname));
            //param.Add(_baseRepository.PrepareCommand("@p_bankbranchaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankbranchaddress.Trim()));
            if (obj.bankbranchaddress != null)
                param.Add(_baseRepository.PrepareCommand("@p_bankbranchaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankbranchaddress));
            if (obj.bankaccountnumber != null)
                param.Add(_baseRepository.PrepareCommand("@p_bankaccountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankaccountnumber));
            if (obj.ifcscode != null)
                param.Add(_baseRepository.PrepareCommand("@p_ifcscode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ifcscode));
            if (obj.grantagreementdoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_grantagreementdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grantagreementdoc));
            if (obj.sanctionbankloan != null)
                param.Add(_baseRepository.PrepareCommand("@p_sanctionbankloan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sanctionbankloan));
            if (obj.isspecialaccountforsmart != null)
                param.Add(_baseRepository.PrepareCommand("@p_isspecialaccountforsmart", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isspecialaccountforsmart));
            if (obj.ismoneydepositedincurrac != null)
                param.Add(_baseRepository.PrepareCommand("@p_ismoneydepositedincurrac", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ismoneydepositedincurrac));
            param.Add(_baseRepository.PrepareCommand("@p_istechnicalapproval", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.istechnicalapproval));
            param.Add(_baseRepository.PrepareCommand("@p_ishiretallypersonbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ishiretallypersonbycbo));
            param.Add(_baseRepository.PrepareCommand("@p_ispurchaseoftallyacbycbo", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispurchaseoftallyacbycbo));
            if (obj.firsttranchecertificates != null)
                param.Add(_baseRepository.PrepareCommand("@p_firsttranchecertificates", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.firsttranchecertificates));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursed", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursed));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.ordercopy != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopy));
            //param.Add(_baseRepository.PrepareCommand("@p_tranchedetail_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.tranchedetail)));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            if (obj.latestbankstatement != null)
                param.Add(_baseRepository.PrepareCommand("@p_latestbankstatement", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.latestbankstatement));
            if (obj.landingbankname != null)
                param.Add(_baseRepository.PrepareCommand("@p_landingbankname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.landingbankname));
            if (obj.branchname != null)
                param.Add(_baseRepository.PrepareCommand("@p_branchname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.branchname));
            if (obj.nameofbank != null)
                param.Add(_baseRepository.PrepareCommand("@p_nameofbank", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.nameofbank));
            if (obj.accountnumber != null)
                param.Add(_baseRepository.PrepareCommand("@p_accountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.accountnumber));
            param.Add(_baseRepository.PrepareCommand("@p_loanamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.loanamount));
            if (obj.dateofloansaction != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateofloansaction", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateofloansaction)));
            if (obj.insertedbyanotheruser != null)
                param.Add(_baseRepository.PrepareCommand("@p_insertedbyanotheruser", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.insertedbyanotheruser));
            if (obj.grantagreementdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_grantagreementdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.grantagreementdate)));
            param.Add(_baseRepository.PrepareCommand("@p_firstinstallmentdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.firstinstallmentgrantdemanddate)));
            param.Add(_baseRepository.PrepareCommand("@p_isaifcaseapproval", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isaifcaseapproval));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedparta", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedparta));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedpartb", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedpartb));
            if (obj.dateb != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateb", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateb)));
            if (obj.ordercopyb != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopyb", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopyb));
            if (obj.ciiamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiamount", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiamount));
            if (obj.ciidate != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciidate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciidate));
            if (obj.ciiordercopy != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiordercopy));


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
            if (obj.utilizationcertificatehiredbycbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_utilizationcertificatehiredbycbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.utilizationcertificatehiredbycbodoc));
            if (obj.attestedcopyofbankpassbookofloanaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofloanaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofloanaccountofcbodoc));
            if (obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofcurrentaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc));
            if (obj.cboattestedcpoiesofinvoiceforexpendituredoc != null)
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
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursed", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursed));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.ordercopy != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopy));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            if (obj.insertedbyanotheruser != null && obj.insertedbyanotheruser != string.Empty)
                param.Add(_baseRepository.PrepareCommand("@p_insertedbyanotheruser", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.insertedbyanotheruser));
            param.Add(_baseRepository.PrepareCommand("@p_secondinstallmentdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.secondinstallmentgrantdemanddate)));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedparta", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedparta));
            if (obj.amountdisbursedpartb != null)
                param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedpartb", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedpartb));
            if (obj.dateb != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateb", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateb)));
            if (obj.ordercopyb != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopyb", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopyb));
            if (obj.ciiamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiamount", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiamount));
            if (obj.ciidate != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciidate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciidate));
            if (obj.ciiordercopy != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiordercopy));
            if (obj.ucbalanceamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucbalanceamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucbalanceamount));
            if (obj.ucutilizedamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucutilizedamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucutilizedamount));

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
            if (obj.utilizationcertificatehiredbycbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_utilizationcertificatehiredbycbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.utilizationcertificatehiredbycbodoc));
            if (obj.attestedcopyofbankpassbookofloanaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofloanaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofloanaccountofcbodoc));
            if (obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc != null)
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookofcurrentaccountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofbankpassbookofcurrentaccountofcbodoc));
            if (obj.cboattestedcpoiesofinvoiceforexpendituredoc != null)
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
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursed", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursed));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.ordercopy != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopy));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            if (obj.insertedbyanotheruser != null)
                param.Add(_baseRepository.PrepareCommand("@p_insertedbyanotheruser", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.insertedbyanotheruser));
            param.Add(_baseRepository.PrepareCommand("@p_secondinstallmentdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.secondinstallmentgrantdemanddate)));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedparta", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedparta));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedpartb", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedpartb));
            if (obj.dateb != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateb", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateb)));
            if (obj.ordercopyb != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopyb", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopyb));
            if (obj.ciiamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiamount", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiamount));
            if (obj.ciidate != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciidate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciidate));
            if (obj.ciiordercopy != null)
                param.Add(_baseRepository.PrepareCommand("@p_ciiordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ciiordercopy));
            if (obj.ucbalanceamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucbalanceamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucbalanceamount));
            if (obj.ucutilizedamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucutilizedamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucutilizedamount));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche2detailscrud", param);
            return resultList;
        }
        #endregion

        #region Tranche Recovery
        public Result<string> FetchTrancheRecoveryDetails(TrancheRecoveryModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));

            if (obj.Id.HasValue)
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

            if (!string.IsNullOrEmpty(obj.CBOUserId))
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOUserId));

            if (obj.TrancheId.HasValue)
                param.Add(_baseRepository.PrepareCommand("@p_trancheid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.TrancheId));

            if (obj.IsTrancheReturn.HasValue)
                param.Add(_baseRepository.PrepareCommand("@p_istranchereturn", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.IsTrancheReturn));

            if (obj.RecoveryAmount.HasValue)
                param.Add(_baseRepository.PrepareCommand("@p_recoveryamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.RecoveryAmount));

            if (obj.RecoveryDate.HasValue)
                param.Add(_baseRepository.PrepareCommand("@p_recoverydate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.RecoveryDate));

            if (!string.IsNullOrEmpty(obj.CreatedBy))
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CreatedBy));

            if (!string.IsNullOrEmpty(obj.ModifiedBy))
                param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ModifiedBy));

            var resultList = _resultListDI.SelectResult("cbo.fntrancherecoverycrud", param);
            return resultList;
        }

        #endregion

        #region Loan Status

        public Result<string> LoanStatusCrud(LoanStatusModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
            if (obj.districtid != null)
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
            if (obj.riuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
            if (obj.piuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
            if (!string.IsNullOrEmpty(obj.CBOUserId))
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOUserId));

            if (obj.LoanStatusDetail != null)
                param.Add(_baseRepository.PrepareCommand("@datajson_loanstatusdetail", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.LoanStatusDetail)));

            var resultList = _resultListDI.SelectResult("cbo.fnloanstatuscrud", param);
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
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursed", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursed));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            param.Add(_baseRepository.PrepareCommand("@p_ordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopy));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            if (obj.ispolicycompletedornot != null)
                param.Add(_baseRepository.PrepareCommand("@p_ispolicycompletedornot", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ispolicycompletedornot));
            if (obj.reportdocument != null)
                param.Add(_baseRepository.PrepareCommand("@p_reportdocument", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.reportdocument));
            if (obj.insertedbyanotheruser != null)
                param.Add(_baseRepository.PrepareCommand("@p_insertedbyanotheruser", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.insertedbyanotheruser));
            param.Add(_baseRepository.PrepareCommand("@p_thirdinstallmentdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.thirdinstallmentgrantdemanddate)));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedparta", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedparta));
            if (obj.amountdisbursedpartb != null)
                param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedpartb", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedpartb));
            if (obj.dateb != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateb", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateb)));
            if (obj.ordercopyb != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopyb", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopyb));
            param.Add(_baseRepository.PrepareCommand("@p_isauditbythecaappointedbytheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isauditbythecaappointedbytheproject));
            param.Add(_baseRepository.PrepareCommand("@p_geotaggedphoto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.geotaggedphoto));
            param.Add(_baseRepository.PrepareCommand("@p_auditdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.auditdate)));
            if (!string.IsNullOrEmpty(obj.auditreports))
                param.Add(_baseRepository.PrepareCommand("@p_auditreports", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditreports));
            param.Add(_baseRepository.PrepareCommand("@p_piurecommendationlatter", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piurecommendationlatter));
            if (obj.ucbalanceamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucbalanceamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucbalanceamount));
            if (obj.ucutilizedamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucutilizedamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucutilizedamount));
            if (obj.cacertifieddocument != null)
                param.Add(_baseRepository.PrepareCommand("@p_cacertifieddocument", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cacertifieddocument));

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
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursed", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursed));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            param.Add(_baseRepository.PrepareCommand("@p_ordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopy));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            if (obj.ispolicycompletedornot != null)
                param.Add(_baseRepository.PrepareCommand("@p_ispolicycompletedornot", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ispolicycompletedornot));
            if (obj.reportdocument != null)
                param.Add(_baseRepository.PrepareCommand("@p_reportdocument", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.reportdocument));
            if (obj.insertedbyanotheruser != null)
                param.Add(_baseRepository.PrepareCommand("@p_insertedbyanotheruser", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.insertedbyanotheruser));
            param.Add(_baseRepository.PrepareCommand("@p_thirdinstallmentdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.thirdinstallmentgrantdemanddate)));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedparta", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedparta));
            param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedpartb", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedpartb));
            if (obj.dateb != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateb", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateb)));
            if (obj.ordercopyb != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopyb", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopyb));
            param.Add(_baseRepository.PrepareCommand("@p_isauditbythecaappointedbytheproject", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isauditbythecaappointedbytheproject));
            param.Add(_baseRepository.PrepareCommand("@p_geotaggedphoto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.geotaggedphoto));
            param.Add(_baseRepository.PrepareCommand("@p_auditdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.auditdate)));
            if (!string.IsNullOrEmpty(obj.auditreports))
                param.Add(_baseRepository.PrepareCommand("@p_auditreports", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditreports));
            param.Add(_baseRepository.PrepareCommand("@p_piurecommendationlatter", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piurecommendationlatter));
            if (obj.ucbalanceamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucbalanceamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucbalanceamount));
            if (obj.ucutilizedamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucutilizedamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucutilizedamount));
            if (obj.cacertifieddocument != null)
                param.Add(_baseRepository.PrepareCommand("@p_cacertifieddocument", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cacertifieddocument));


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
            if(!string.IsNullOrEmpty(obj.attestedcopyOfbankpassbookloanamountofcbodoc))
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookloanamountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyOfbankpassbookloanamountofcbodoc));
            if (!string.IsNullOrEmpty(obj.amountdisbursed))
                param.Add(_baseRepository.PrepareCommand("@p_amountdisbursed", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursed));
            if (!string.IsNullOrEmpty(obj.date))
                param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (!string.IsNullOrEmpty(obj.ordercopy))
                param.Add(_baseRepository.PrepareCommand("@p_ordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopy));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_tranchdemandcertificate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tranchdemandcertificate));
            param.Add(_baseRepository.PrepareCommand("@p_projectcompletionreport", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projectcompletionreport));
            if (obj.insertedbyanotheruser != null)
                param.Add(_baseRepository.PrepareCommand("@p_insertedbyanotheruser", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.insertedbyanotheruser));
            param.Add(_baseRepository.PrepareCommand("@p_auditdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.auditdate)));
            if (!string.IsNullOrEmpty(obj.auditreports))
                param.Add(_baseRepository.PrepareCommand("@p_auditreports", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditreports));
            if (!string.IsNullOrEmpty(obj.finalinstallmentgrantdemanddate))
                param.Add(_baseRepository.PrepareCommand("@p_finalinstallmentdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.finalinstallmentgrantdemanddate)));
            if (!string.IsNullOrEmpty(obj.computationgrantdate))
                param.Add(_baseRepository.PrepareCommand("@p_computationgrantdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.computationgrantdate)));
            param.Add(_baseRepository.PrepareCommand("@p_projectcompleteddate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.projectcompleteddate)));
            if (!string.IsNullOrEmpty(obj.amountdisbursedparta))
                param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedparta", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedparta));
            if (obj.amountdisbursedpartb != null)
                param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedpartb", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedpartb));
            if(obj.dateb != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateb", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateb)));
            if (obj.ordercopyb != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopyb", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopyb));
            param.Add(_baseRepository.PrepareCommand("@p_fieldvisitreport", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fieldvisitreport));
            param.Add(_baseRepository.PrepareCommand("@p_geotaggedphoto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.geotaggedphoto));
            param.Add(_baseRepository.PrepareCommand("@p_audituc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.audituc));
            param.Add(_baseRepository.PrepareCommand("@p_piurecommendationlatter", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piurecommendationlatter));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofinvoice", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofinvoice));
            if (obj.ucbalanceamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucbalanceamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucbalanceamount));
            if (obj.ucutilizedamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucutilizedamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucutilizedamount));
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
            if(!string.IsNullOrEmpty(obj.attestedcopyOfbankpassbookloanamountofcbodoc))
                param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofbankpassbookloanamountofcbodoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyOfbankpassbookloanamountofcbodoc));
            if (!string.IsNullOrEmpty(obj.amountdisbursed))
                param.Add(_baseRepository.PrepareCommand("@p_amountdisbursed", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursed));
            if (!string.IsNullOrEmpty(obj.date))
                param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (!string.IsNullOrEmpty(obj.ordercopy))
                param.Add(_baseRepository.PrepareCommand("@p_ordercopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopy));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_tranchdemandcertificate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tranchdemandcertificate));
            param.Add(_baseRepository.PrepareCommand("@p_projectcompletionreport", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projectcompletionreport));
            if (obj.insertedbyanotheruser != null)
                param.Add(_baseRepository.PrepareCommand("@p_insertedbyanotheruser", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.insertedbyanotheruser));
            param.Add(_baseRepository.PrepareCommand("@p_auditdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.auditdate)));
            if (!string.IsNullOrEmpty(obj.auditreports))
                param.Add(_baseRepository.PrepareCommand("@p_auditreports", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditreports));
            if (!string.IsNullOrEmpty(obj.finalinstallmentgrantdemanddate))
                param.Add(_baseRepository.PrepareCommand("@p_finalinstallmentdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.finalinstallmentgrantdemanddate)));
            if (!string.IsNullOrEmpty(obj.computationgrantdate))
                param.Add(_baseRepository.PrepareCommand("@p_computationgrantdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.computationgrantdate)));
            param.Add(_baseRepository.PrepareCommand("@p_projectcompleteddate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.projectcompleteddate)));
            if (!string.IsNullOrEmpty(obj.amountdisbursedparta))
                param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedparta", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedparta));
            if (!string.IsNullOrEmpty(obj.amountdisbursedpartb))
                param.Add(_baseRepository.PrepareCommand("@p_amountdisbursedpartb", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.amountdisbursedpartb));
            if (obj.dateb != null)
                param.Add(_baseRepository.PrepareCommand("@p_dateb", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.dateb)));
            if (obj.ordercopyb != null)
                param.Add(_baseRepository.PrepareCommand("@p_ordercopyb", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ordercopyb));
            param.Add(_baseRepository.PrepareCommand("@p_fieldvisitreport", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fieldvisitreport));
            param.Add(_baseRepository.PrepareCommand("@p_geotaggedphoto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.geotaggedphoto));
            param.Add(_baseRepository.PrepareCommand("@p_audituc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.audituc));
            param.Add(_baseRepository.PrepareCommand("@p_piurecommendationlatter", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piurecommendationlatter));
            param.Add(_baseRepository.PrepareCommand("@p_attestedcopyofinvoice", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attestedcopyofinvoice));
            if (obj.ucbalanceamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucbalanceamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucbalanceamount));
            if (obj.ucutilizedamount != null)
                param.Add(_baseRepository.PrepareCommand("@p_ucutilizedamount", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ucutilizedamount));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fntranche4detailscrud", param);
            return resultList;
        }
        #endregion

        #region Get CBO Format One Data
        public Result<string> GetCBOFormatOneData(CBOAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboformatonedata", param);
            return resultList;
        }
        #endregion

        #region Get CBO Format Two Data
        public Result<string> GetCBOFormatTwoData(CBOAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboformattwodata", param);
            return resultList;
        }
        #endregion

        #region Get CBO Format Two Data
        public Result<string> GetCBOFormatFourData(CBOAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboformatfourdata", param);
            return resultList;
        }
        #endregion

        #region Insert & Get CBO Format THREE Data
        public Result<DataTable> InsertCBOFormat3Details(CBOFormat3Model obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_f3detailid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.F3DetailId == null ? 0 : obj.F3DetailId));

                param.Add(_baseRepository.PrepareCommand("@p_f3problemandchallenges", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.F3ProblemANDChallenges));
                param.Add(_baseRepository.PrepareCommand("@p_f3marketresearchgrant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.F3MarketResearchGrant));
                param.Add(_baseRepository.PrepareCommand("@p_f3percentagepricerealization", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.F3PercentagePriceRealization));
                param.Add(_baseRepository.PrepareCommand("@p_f3providedinfostatus", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.F3ProvidedInfoStatus));

                if (obj.F3ProposedNewMarketPlan != null)
                {
                    var ProposedMarketPlanData = JsonConvert.SerializeObject(obj.F3ProposedNewMarketPlan);
                    param.Add(_baseRepository.PrepareCommand("@p_f3proposednewmarketplan", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProposedMarketPlanData));
                }

                resultList = _resultListDI.InsertUpdateResult("CBO.fninsertcboformat3data", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }


        public Result<string> GetCBOFormatThreeData(CBOAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboformatthreedata", param);
            return resultList;
        }
        #endregion

        #region Get CBO User Form Master Data
        public Result<string> GetCBOUserFormMasterData(CBOAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", param);
            return resultList;
        }


        #endregion

        #region Scrutiny Activity View checklist
        public Result<string> GetScrutinyActivityChecklistMasterData(ScrutinyActivityChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_screenid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

                resultList = _resultListDI.SelectResult("cbo.fngetscrunityactivitychecklistmasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetScrutinyActivityScreeningData()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

                resultList = _resultListDI.SelectResult("cbo.fngetscrunityactivitychecklistmasterdata", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> InsertScrutinyActivityChecklist(ScrutinyActivityChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@datajson_scrutinyactivitychecklistdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.CheckListModel)));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
                param.Add(_baseRepository.PrepareCommand("@p_screenid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetscrunityactivitychecklistmasterdata", param);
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

        #region Get CBO Registration Primary Saction Data
        public Result<string> GetCBORegistrationPrimarySactionData(CBOAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            //param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOUniqueCode));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboregistrationprimarysactiondata", param);
            return resultList;
        }
        #endregion

        #region Get CBO Status screen
        public Result<string> GetCBOStatusData(CBOAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformId));
            param.Add(_baseRepository.PrepareCommand("@p_formlevel", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboformlevel));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbostatusdata", param);
            return resultList;
        }
        #endregion

        #region CBO Forward Form 
        public Result<string> GetCBOFormForwardDetail(CBOFormActionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_loginroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role_id));
            param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.level_id)));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.flag)));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboformleveldetail", param);
            return resultList;
        }

        public Result<DataTable> FormwardCBOFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false)
        {
            string v_AssignUsers = "";
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            ForwardEmailDetail forwardEmailDetailObj = new ForwardEmailDetail();
            if (!string.IsNullOrEmpty(obj.role_name))
            {
                string userDetail = string.Empty;
                if (obj.role_name.StartsWith("PIU"))
                {
                    CBOAPIModel cboDetail = new CBOAPIModel();
                    cboDetail.check = 0;
                    cboDetail.UserId = obj.cbo_user_id;
                    var resultCBODetail = GetCBORegistrationPrimarySactionData(cboDetail).Data;
                    var cboRegistrationDataModel = JsonConvert.DeserializeObject<List<CBORegistrationModel>>(resultCBODetail).FirstOrDefault();
                    if (cboRegistrationDataModel.agencyid == 42) //Updated for Other PIU Forward
                    {
                        userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                    }
                    else
                    {
                        userDetail = GetUserList(obj.role_name, authToken, (int)cboRegistrationDataModel.agencyid);
                    }
                }
                else
                {
                    userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                }

                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
            }
            else
            {
                var userDetail = GetDistrictWiseUserDetail(obj.user_id, obj.district_id).Data;
                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
            }

            if (v_AssignUsers != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.desk_id > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
                if (obj.level_id >= 0)
                    param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
                if (!string.IsNullOrEmpty(v_AssignUsers))
                    param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
                param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
                param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
                param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.forwarded_level_id != null ? obj.forwarded_level_id : obj.level_id));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
                param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));
                param.Add(_baseRepository.PrepareCommand("@p_isupdatefrommobile", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, IsUpdateFromMobile));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetcboformleveldetail", param);

                if (obj.cboformid == 1 && obj.level_id == 20)
                {
                    var userDetail = GetUserList("DIU-Value Chain Expert", authToken, obj.district_id);

                    string v_DIUAssignUser = "";

                    v_DIUAssignUser = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();

                    //var param1 = new List<NpgsqlParameter>();
                    //param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    //param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                    //param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
                    //param1.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
                    //param1.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_DIUAssignUser));

                    //var result = _resultListDI.InsertUpdateResult("cbo.fnupdatecboformleveldetail", param1);
                    var cboUserFormMasterParam = new List<NpgsqlParameter>();
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbo_user_id));
                    //cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));

                    var formid9Data = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);

                    var resultDta = JsonConvert.DeserializeObject<List<CBUUserFormMaster>>(formid9Data.Data);
                    int formid = resultDta[0].Id;

                    var param1 = new List<NpgsqlParameter>();
                    param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    if (obj.desk_id > 0)
                        param1.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    if (obj.level_id >= 0)
                        param1.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                    if (!string.IsNullOrEmpty(v_DIUAssignUser))
                        param1.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_DIUAssignUser));
                    param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbo_user_id));
                    param1.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                    param1.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, formid));
                    param1.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    param1.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, true));
                    param1.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    param1.Add(_baseRepository.PrepareCommand("@p_isupdatefrommobile", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, IsUpdateFromMobile));

                    var result = _resultListDI.InsertUpdateResult("cbo.fngetcboformleveldetail", param1);
                }

                //try
                //{
                //var senEmailDetail = GetSendEmailAndSMSDetail(obj, v_AssignUsers);
                //var senEmailDetailObj = Conversion.ConvertJSonToObject<List<ForwardEmailDetail>>(senEmailDetail.Data).ToList();
                //var userList = new List<string>();
                //foreach (var item in senEmailDetailObj)
                //{
                //    var userDetail = GetActiveUserRoles(authToken);
                //    var activeUserRoleList = JsonConvert.DeserializeObject<List<UserIDAMModel>>(userDetail);
                //    item.email = activeUserRoleList.Where(x => x.id == item.responsible_designate_officer_name).Select(x => x.email).FirstOrDefault();
                //    item.mobileNo = activeUserRoleList.Where(x => x.id == item.responsible_designate_officer_name).Select(x => x.mobileNo).FirstOrDefault();
                //    item.username = activeUserRoleList.Where(x => x.id == v_AssignUsers).Select(x => x.userName).FirstOrDefault();
                //    item.responsible_designate_officer_name = activeUserRoleList.Where(x => x.id == obj.user_id).Select(x => x.userName).FirstOrDefault();
                //}
                //SendEmailNotification(senEmailDetailObj[0], 1, obj.role_name);
                //}
                //catch (Exception ex)
                //{
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //resultList.Message = ex.Message;
                //return resultList;
                //}
                //string strMessage = "CBO Number - " + senEmailDetailObj[0].registrationid + " " + senEmailDetailObj[0].application_name + " Application Forwarded to Next " + obj.role_name + " level " + senEmailDetailObj[0].deskname;
                return resultList;
            }
            else
            {
                resultList.Message = "Value Chain Expert user does not exist. Please contact to administartor.";
                resultList.IsSuccess = false;
                return resultList;
            }
            //var d = Constant.smsSettings.SendSMS(strMessage, senEmailDetailObj[0].mobileNo);

        }
        Result<string> GetSendEmailAndSMSDetail(CBOFormActionModel obj, string userid)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
            if (!string.IsNullOrEmpty(userid))
                param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userid));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboformleveldetail", param);

            return resultList;
        }
        string GetUserList(string RoleName, string authToken, int districtdId)
        {
            string v_AssignUsers = "";

            var requestUrl = "";
            var RealmID = "Smart_Maharashtra";

            requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + RoleName + "&RealmID=" + RealmID;
            var userData = "";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);
            List<UserIDAMModel> menus = null;
            httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "GET";

            using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
            {
                if (httpResponse.StatusCode == HttpStatusCode.OK)
                {
                    using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        var apiResponse = reader.ReadToEnd();
                        menus = Conversion.ConvertJSonToObject<List<UserIDAMModel>>(apiResponse).ToList();

                        var properties = new List<string>();
                        for (int i = 0; i < menus.Count; i++)
                        {
                            properties.Add(menus[i].id);
                        }
                        v_AssignUsers = string.Join(",", properties);
                        if(districtdId == 0)
                        {
                            userData = v_AssignUsers;
                        }
                        else
                        {
                            userData = GetDistrictWiseUserDetail(v_AssignUsers, districtdId).Data;
                        }

                    }
                }
            }
            return userData;
            //return menus;
        }
        public Result<string> GetDistrictWiseUserDetail(string user, int districtId)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, user));
            param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, districtId));

            var response = _resultListDI.SelectResult("cbo.fngetusersbyorgid", param);
            return response;
        }

        string GetAuditUserList(string RoleName, string authToken, int districtdId, string cbouserid)
        {
            string v_AssignUsers = "";

            var requestUrl = "";
            var RealmID = "Smart_Maharashtra";

            requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + RoleName + "&RealmID=" + RealmID;
            var userData = "";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);
            List<UserIDAMModel> menus = null;
            httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "GET";

            using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
            {
                if (httpResponse.StatusCode == HttpStatusCode.OK)
                {
                    using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        var apiResponse = reader.ReadToEnd();
                        menus = Conversion.ConvertJSonToObject<List<UserIDAMModel>>(apiResponse).ToList();

                        var properties = new List<string>();
                        for (int i = 0; i < menus.Count; i++)
                        {
                            properties.Add(menus[i].id);
                        }
                        v_AssignUsers = string.Join(",", properties);
                        if (districtdId == 0)
                        {
                            userData = v_AssignUsers;
                        }
                        else
                        {
                            userData = GetDistrictWiseAuditUserDetail(v_AssignUsers, districtdId, cbouserid).Data;
                        }

                    }
                }
            }
            return userData;
        }
        public Result<string> GetDistrictWiseAuditUserDetail(string user, int districtId, string cbouserid)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, user));
            param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, districtId));

            if(!string.IsNullOrEmpty(cbouserid))
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, cbouserid));

            var response = _resultListDI.SelectResult("cbo.fngetusersbyorgid", param);
            return response;
        }
        public Result<string> GetCBOFormDetail(CBOFormActionModel obj)
        {
            var cboUserFormMasterParam = new List<NpgsqlParameter>();

            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            //cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);
            return resultList;
        }

        public Result<string> GetCBOAllFormDetail(CBOFormActionModel obj)
        {
            var cboUserFormMasterParam = new List<NpgsqlParameter>();

            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);
            return resultList;
        }
        public Result<DataTable> RevertedCBOFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false)
        {
            var funobj = new CommonFunctions();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string v_AssignUsers = "";

            if (!string.IsNullOrEmpty(obj.role_name))
            {
                if (obj.reverted_level_id == 0 && obj.role_name == "CBO")
                {
                    var cboUserFormMasterParam = new List<NpgsqlParameter>();

                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));

                    var cboUserFormMasterResultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);
                    var resultDta = JsonConvert.DeserializeObject<List<CBUUserFormMaster>>(cboUserFormMasterResultList.Data);
                    v_AssignUsers = resultDta[0].UserId;

                }
                else
                {

                    string userDetail = string.Empty;
                    if (obj.role_name.StartsWith("PIU"))
                    {
                        CBOAPIModel cboDetail = new CBOAPIModel();
                        cboDetail.check = 0;
                        cboDetail.UserId = obj.cbo_user_id;
                        var resultCBODetail = GetCBORegistrationPrimarySactionData(cboDetail).Data;
                        var cboRegistrationDataModel = JsonConvert.DeserializeObject<List<CBORegistrationModel>>(resultCBODetail).FirstOrDefault();
                        if (cboRegistrationDataModel.agencyid == 42) //Updated for Other PIU Revert
                        {
                            userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                        }
                        else
                        {
                            userDetail = GetUserList(obj.role_name, authToken, (int)cboRegistrationDataModel.agencyid);
                        }
                    }
                    else
                    {
                        userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                    }


                    v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
            }
            else
                v_AssignUsers = obj.user_id;

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            //if (obj.desk_id > 0)
            //    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
            if (obj.level_id > 0)
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
            if (!string.IsNullOrEmpty(v_AssignUsers))
                param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
            param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.reverted_level_id != null ? obj.reverted_level_id : obj.level_id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));
            param.Add(_baseRepository.PrepareCommand("@p_correctionat", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.correctionat));
            param.Add(_baseRepository.PrepareCommand("@p_revert_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_isupdatefrommobile", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, IsUpdateFromMobile));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fngetcboformleveldetail", param);


            //try
            //{
            //    var senEmailDetail = GetSendEmailAndSMSDetail(obj, v_AssignUsers);
            //    var senEmailDetailObj = Conversion.ConvertJSonToObject<List<ForwardEmailDetail>>(senEmailDetail.Data).ToList();
            //    var userList = new List<string>();
            //    foreach (var item in senEmailDetailObj)
            //    {
            //        var userDetail = GetActiveUserRoles(authToken);
            //        var activeUserRoleList = JsonConvert.DeserializeObject<List<UserIDAMModel>>(userDetail);//= Conversion.JsonToObject<List<string>>(userDetail);
            //        item.email = activeUserRoleList.Where(x => x.id == item.responsible_designate_officer_name).Select(x => x.email).FirstOrDefault();
            //        item.mobileNo = activeUserRoleList.Where(x => x.id == item.responsible_designate_officer_name).Select(x => x.mobileNo).FirstOrDefault();
            //        item.username = activeUserRoleList.Where(x => x.id == v_AssignUsers).Select(x => x.userName).FirstOrDefault();
            //        item.responsible_designate_officer_name = activeUserRoleList.Where(x => x.id == obj.user_id).Select(x => x.userName).FirstOrDefault();
            //    }
            //    SendEmailNotification(senEmailDetailObj[0], 2, obj.role_name);
            //}
            //catch (Exception ex)
            //{
            //    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
            //    resultList.Message = ex.Message;
            //    return resultList;
            //}
            //string strMessage = "CBO Number - " + senEmailDetailObj[0].registrationid + " Application Reverted to Previous " + obj.role_name + " level " + senEmailDetailObj[0].deskname;
            //var d = Constant.smsSettings.SendSMS(strMessage, senEmailDetailObj[0].mobileNo);
            return resultList;
        }

        public Result<DataTable> CancelCBOFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false)
        {

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_cancel_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
            param.Add(_baseRepository.PrepareCommand("@p_cancel_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            if(obj.cbo_user_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbo_user_id));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fncbocanceldetail", param);
            return resultList;
        }
        private int SendEmailNotification(ForwardEmailDetail obj, int StatusId, string level)
        {
            int isSent = 0;

            var ToEmailIds = "";
            var EmailSubject = "";
            var EmailContent = "";

            if (!string.IsNullOrEmpty(obj.email))
                ToEmailIds = obj.email;
            else
                ToEmailIds = "binal@amnex.com";

            EmailContent = "<HTML><BODY>Dear " + obj.username
                + ",</b>";
            if (StatusId == 1)
            {
                //When Grievance is Closed
                EmailSubject = "CBO Number- " + obj.registrationid + " Application Forwarded to " + level + " level " + obj.deskname;
                EmailContent = EmailContent + "<p>CBO Number- " + obj.registrationid + " Form Forwarded by " + obj.responsibledesignatedofficer + " with Below Details </p>";
                EmailContent = EmailContent + "<p>CBO Form Details :</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + "><tr><th>Sr.No</th><th>CBO Number </th><th>CBO Name</th><th>District</th><th>Level/Desk</th><th>Application Details</th><th>Responsibe Designate officer</th><th>Responsibe Designate officer name</th><th>Status</th></tr>" +
                                              "<tr><td>" + 1 + "</td><td>" + obj.registrationid + "</td><td>" + obj.cboname + "</td><td>" + obj.districtname + "</td><td>" + (obj.level + "/" + obj.deskname) + "</td><td>" + obj.application_name + "</td><td>" + obj.responsibledesignatedofficer + "</td><td>" + obj.responsible_designate_officer_name + "</td><td>" + obj.actiontaken + "</td></tr></table>";
            }
            else if (StatusId == 2)
            {
                //When Grievance is Forwarded
                EmailSubject = "CBO Number-" + obj.registrationid + " Application Reverted to " + level + " level " + obj.deskname;
                EmailContent = EmailContent + "<p>CBO Number-" + obj.registrationid + " Form Reverted by " + obj.responsibledesignatedofficer + " with Below Details </p>";
                EmailContent = EmailContent + "<p>CBO Form Details :</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + "><tr><th>Sr.No</th><th>CBO Number </th><th>CBO Name</th><th>District</th><th>Level/Desk</th><th>Application Details</th><th>Responsibe Designate officer</th><th>Responsibe Designate officer name</th><th>Status</th></tr>" +
                                              "<tr><td>" + 1 + "</td><td>" + obj.registrationid + "</td><td>" + obj.cboname + "</td><td>" + obj.districtname + "</td><td>" + (obj.level + "/" + obj.deskname) + "</td><td>" + obj.application_name + "</td><td>" + obj.responsibledesignatedofficer + "</td><td>" + obj.responsible_designate_officer_name + "</td><td>" + obj.actiontaken + "</td></tr></table>";
            }
            else if (StatusId == 3)
            {
                //When Grievance is Forwarded
                EmailSubject = "CBO Number-" + obj.registrationid + " Application Rejected from " + level + " level " + obj.deskname + " by " + obj.responsibledesignatedofficer;
                //"CBO Autocode" Application Rejected from "Level Name" level "Desk name" by "Respective Designated officer" with Below  Details
                EmailContent = EmailContent + "<p>" + obj.registrationid + " Application Rejected from " + level + " level " + obj.deskname + " by " + obj.responsibledesignatedofficer + " with Below  Details</p>";
                EmailContent = EmailContent + "<p>CBO Form Details :</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + "><tr><th>Sr.No</th><th>CBO Number </th><th>CBO Name</th><th>District</th><th>Level/Desk</th><th>Application Details</th><th>Responsibe Designate officer</th><th>Responsibe Designate officer name</th><th>Status</th></tr>" +
                                              "<tr><td>" + 1 + "</td><td>" + obj.registrationid + "</td><td>" + obj.cboname + "</td><td>" + obj.districtname + "</td><td>" + (obj.level + "/" + obj.deskname) + "</td><td>" + obj.application_name + "</td><td>" + obj.responsibledesignatedofficer + "</td><td>" + obj.responsible_designate_officer_name + "</td><td>" + obj.actiontaken + "</td></tr></table>";
            }
            else if (StatusId == 4)
            {
                //When CBO Register
                EmailSubject = "CBO Registration Sucessfully";
                //"CBO Autocode" Application Rejected from "Level Name" level "Desk name" by "Respective Designated officer" with Below  Details
                EmailContent = EmailContent + "<p>Dear " + obj.cboname + ",</p><p>CBO Registration completed successfuly with below Details</ p>";
                EmailContent = EmailContent + "<p><b>CBO Details :</b>" + obj.registrationid + " Application Rejected from " + level + " level " + obj.deskname + " by " + obj.responsibledesignatedofficer + " with Below  Details</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + "><tr><th>Sr.No</th><th>CBO Registration ID(ROC) </th><th>CBO Name</th><th>District</th><th>Number of Farmers Detail</th></tr>" +
                                              "<tr><td>" + 1 + "</td><td>" + obj.registrationid + "</td><td>" + obj.cboname + "</td><td>" + obj.districtname + "</td><td>" + obj.numberoffarmerdetails + "</td>" + "</tr></table>";
            }

            EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
            EmailContent = EmailContent + "<p>Administrator.</p>";
            EmailContent = EmailContent + "</BODY></HTML>";

            try
            {
                isSent = Constant.EmailSettings.SendEmail(ToEmailIds, "", "", EmailContent, EmailSubject);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                return 0;
            }
            return isSent;
        }
        #endregion

        #region CBO Logs Detail
        public Result<string> GetScrutinyFormList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbologsdetail", param);
            return resultList;
        }

        public Result<string> GetSectionWiseScrutinyActivity(CBOFormActionModel obj, string authToken)
        {
            //Commented because DIU-Nodel Officer not able to view his data in scrutiny - 27/12/2023
            //if ((obj.role_name.ToLower().Contains("mis expert") || obj.role_name.ToLower().Contains("diu-accountant")) && obj.form_id != 7)
            //{
            //    var userDistrictList = GetDistrictListByUserId(authToken, obj.user_id).Data.AsEnumerable().ToList();
            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }

            //    //string districts = string.Join(",", districtList);

            //    //var userDetail = GetDistrictWiseUserDetail(users, obj.districtId).Data;
            //    //assignedUser = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();

            //    var userDetails = GetUserList("DIU-Value Chain Expert", authToken, int.Parse(districtList[0]));

            //    string v_AssignUser = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetails).Select(x => x.userid).FirstOrDefault();
            //    obj.user_id = v_AssignUser;
            //}

            var userDistrictList = GetDistrictListByUserId(authToken, obj.user_id).Data.AsEnumerable().ToList();
            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbologsdetail", param);
            var resultDta = JsonConvert.DeserializeObject<List<CBOUserSectionDetail>>(resultList.Data);
            var userList = new List<string>();
            var userDetail = GetActiveUserRoles(authToken);

            var activeUserRoleList = JsonConvert.DeserializeObject<List<CBOUserModel>>(userDetail);
            var clientRolesDict = new Dictionary<string, Dictionary<string, List<string>>>();

            foreach (var user in activeUserRoleList)
            {
                if (!clientRolesDict.ContainsKey(user.Id))
                {
                    clientRolesDict[user.Id] = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(user.ClientRoles);
                }
            }

            foreach (var item in resultDta)
            {
                if (item.ResponsibleDesignatedOfficer != null && clientRolesDict.TryGetValue(item.ResponsibleDesignatedOfficer, out var clientRoles))
                {
                    if (clientRoles.TryGetValue("Smart_Maharashtra", out var roles))
                    {
                        item.ResponsibleDesignatedOfficer = roles[0];
                        var user = activeUserRoleList.FirstOrDefault(x => x.Id == item.ResponsibleDesignatedOfficer);
                        if (user != null)
                            item.ResponsibleDesignatedOfficerName = user.FirstName + " " + user.LastName;
                    }
                }
            }
            string gg = JsonConvert.SerializeObject(resultDta);
            resultList.Data = gg;
            return resultList;
        }

        public Result<string> GetCBOFormLog(CBOFormActionModel obj, string authToken)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.username));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbologsdetail", param);
            var resultDta = JsonConvert.DeserializeObject<List<CBOFormLog>>(resultList.Data);
            var userList = new List<string>();
            var userDetail = GetActiveUserRoles(authToken);
            var activeUserRoleList = JsonConvert.DeserializeObject<List<CBOUserModel>>(userDetail);
            foreach (var item in resultDta)
            {
                var responsibleUser = activeUserRoleList.Where(x => x.Id == item.ResponsibleDesignatedOfficer).Select(x => x).FirstOrDefault();
                if (responsibleUser != null)
                {
                    var clientRoles = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(responsibleUser.ClientRoles);
                    string roleName = clientRoles["Smart_Maharashtra"][0];
                    item.ResponsibleDesignatedOfficerName = string.Format("{0} {1}", responsibleUser.FirstName, responsibleUser.LastName);
                    item.ResponsibleDesignatedOfficer = roleName;
                }

                var forwardedUser = activeUserRoleList.Where(x => x.Id == item.ForwardedDesignatedOfficer).Select(x => x).FirstOrDefault();
                if (forwardedUser != null)
                {
                    var forwardedClientRoles = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(forwardedUser.ClientRoles);
                    string forwardedRoleName = forwardedClientRoles["Smart_Maharashtra"][0];
                    item.ForwardedDesignatedOfficerName = string.Format("{0} {1}", forwardedUser.FirstName, forwardedUser.LastName);
                    item.ForwardedDesignatedOfficer = forwardedRoleName;
                }

                var revertedUser = activeUserRoleList.Where(x => x.Id == item.RevertedDesignatedOfficer).Select(x => x).FirstOrDefault();
                if (revertedUser != null)
                {
                    var revertedClientRoles = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(revertedUser.ClientRoles);
                    string revertedRoleName = revertedClientRoles["Smart_Maharashtra"][0];
                    item.RevertedDesignatedOfficerName = string.Format("{0} {1}", revertedUser.FirstName, revertedUser.LastName);
                    item.RevertedDesignatedOfficer = revertedRoleName;
                }

                var rejectedUser = activeUserRoleList.Where(x => x.Id == item.RejectedDesignatedOfficer).Select(x => x).FirstOrDefault();
                if (rejectedUser != null)
                {
                    var rejectedClientRoles = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(rejectedUser.ClientRoles);
                    string rejectedRoleName = rejectedClientRoles["Smart_Maharashtra"][0];
                    item.RejectedDesignatedOfficerName = string.Format("{0} {1}", rejectedUser.FirstName, rejectedUser.LastName);
                    item.RejectedDesignatedOfficer = rejectedRoleName;
                }

            }

            string gg = JsonConvert.SerializeObject(resultDta);
            resultList.Data = gg;
            return resultList;
        }

        public Result<string> GetCBODashboard(string authToken)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));
            //param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbodashboard", param);

            return resultList;
        }


        string GetActiveUserRoles(string authToken)
        {
            var cacheKey = $"ActiveUserDetails_{authToken}";

            if (!_memoryCache.TryGetValue(cacheKey, out string apiResponse))
            {
                var RealmID = "Smart_Maharashtra";
                var requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/FetchUsers?realmname=" + RealmID;

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";

                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            apiResponse = reader.ReadToEnd();
                            var cacheEntryOptions = new MemoryCacheEntryOptions
                            {
                                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60), // Cache for 60 minutes
                                SlidingExpiration = TimeSpan.FromMinutes(30) // Reset the cache if accessed within this time
                            };

                            _memoryCache.Set(cacheKey, apiResponse, cacheEntryOptions);
                        }
                    }
                    else
                    {
                        throw new Exception("Failed to retrieve active user details");
                    }
                }
            }
            return apiResponse;
        }

        public Result<DataTable> GetDistrictListByUserId(string authToken, string userId)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, userId);
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region CBO Forward Audit Form 
        public Result<string> GetCBOAuditFormForwardDetail(CBOFormActionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.cboformid != null)
                param.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));
            if (obj.role_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_loginroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role_id));
            if (obj.level_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.level_id)));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboauditformleveldetail", param);
            return resultList;
        }

        public Result<string> GetCBOAuditFormRevertDetail(CBOFormActionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if (obj.cboformid != null)
                param.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));
            if (obj.role_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_loginroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role_id));
            if (obj.level_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.level_id)));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboauditformleveldetail", param);
            return resultList;
        }

        public Result<string> GetNotifications(CBOFormActionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            if (obj.role_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_loginroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role_id));
            if (obj.user_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, (obj.user_id)));

            var resultList = _resultListDI.SelectResult("cbo.fngetcboauditformleveldetail", param);
            return resultList;
        }

        public EmailDetailsForForwordRevert GetEmailDetailsForForwordRevert(CBOFormActionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
           
            if (!string.IsNullOrEmpty(obj.assigned_userid))
                param.Add(_baseRepository.PrepareCommand("@p_assignedtouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.assigned_userid));
            if (obj.user_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_assignedbyuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            if (obj.cboformid != null)
                param.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));
            if (obj.p_status != null)
                param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
            if (obj.level_id >= 0)
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
            if (obj.forwarded_level_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.forwarded_level_id != null ? obj.forwarded_level_id : obj.reverted_level_id != null ? obj.reverted_level_id: obj.level_id));
            if (obj.cbo_user_id != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbo_user_id));

            var resultList = _resultListDI.SelectResult("cbo.fngetemaildetailsforcboaudit", param);

            var result = JsonConvert.DeserializeObject<List<EmailDetailsForForwordRevert>>(resultList.Data);

            var emailDetails = new EmailDetailsForForwordRevert();
            if (result.Count > 0)
            {
                emailDetails = result[0];
                //emailDetails.assignedbyemail = result[0].assignedbyemail;
            }
            return emailDetails;
        }

        private string GenerateForwardRevertEmailBody(EmailDetailsForForwordRevert emailDetails)
        {
            if (emailDetails == null)
                return string.Empty;

            var sb = new StringBuilder();

            sb.AppendLine($"<p>Dear {emailDetails.assignedtousername},</p>");
            sb.AppendLine($"<p><strong>CBO Name:</strong> {emailDetails.cboname}</p>");
            sb.AppendLine($"<p>This is to inform you that <strong>{emailDetails.assignedbyusername}</strong> has <strong>{emailDetails.status}</strong> the form <strong>{emailDetails.form}</strong>.</p>");
            sb.AppendLine("<p>Kindly review the details on SMART MIS and take the necessary action as soon as possible.</p>");
            sb.AppendLine("<br/>");
            sb.AppendLine("<p><em>This is an auto-generated email from the PCMU Department – SMART Website.<br/>");
            sb.AppendLine("Please do not reply to this email as it is system-generated.</em></p>");
            sb.AppendLine("<p>Thank you,<br/>");
            sb.AppendLine("PCMU – SMART Office, Pune</p>");

            return sb.ToString();
        }

        public Result<DataTable> FormwardCBOAuditFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false)
        {
            string v_AssignUsers = "";
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            ForwardEmailDetail forwardEmailDetailObj = new ForwardEmailDetail();
            if (!string.IsNullOrEmpty(obj.role_name))
            {
                string userDetail = string.Empty;
                if (obj.role_name.StartsWith("PIU"))
                {
                    CBOAPIModel cboDetail = new CBOAPIModel();
                    cboDetail.check = 0;
                    cboDetail.UserId = obj.cbo_user_id;
                    var resultCBODetail = GetCBORegistrationPrimarySactionData(cboDetail).Data;
                    var cboRegistrationDataModel = JsonConvert.DeserializeObject<List<CBORegistrationModel>>(resultCBODetail).FirstOrDefault();
                    if (cboRegistrationDataModel.agencyid == 42) //Updated for Other PIU Forward
                    {
                        userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                    }
                    else
                    {
                        userDetail = GetUserList(obj.role_name, authToken, (int)cboRegistrationDataModel.agencyid);
                    }
                    v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
                else if (obj.role_name.Contains("cbo"))
                {
                    v_AssignUsers = obj.cbo_user_id;
                }
                else if (obj.role_name.ToLower() == "cbo auditor")
                {
                    userDetail = GetAuditUserList(obj.role_name, authToken, obj.district_id, obj.cbo_user_id);
                    v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
                else
                {
                    userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                    v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
            }
            else
            {
                var userDetail = GetDistrictWiseUserDetail(obj.user_id, obj.district_id).Data;
                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
            }

            if (v_AssignUsers != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                if (obj.desk_id > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
                if (obj.level_id >= 0)
                    param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
                if (!string.IsNullOrEmpty(v_AssignUsers))
                    param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
                if(obj.user_id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
                if(obj.cbo_user_id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbo_user_id));
                if(obj.p_status != null)
                    param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
                if(obj.cboformid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));
                if(obj.cbo_auditform_status_masterid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cbo_auditform_status_masterid));
                if(obj.remark != null)
                    param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
                if (obj.forwarded_level_id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.forwarded_level_id != null ? obj.forwarded_level_id : obj.level_id));
                if(obj.is_active != null)
                    param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetcboauditformleveldetail", param);

                if (resultList != null && resultList.Data != null && resultList.Data.Rows.Count > 0)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0]["flag"]) == 1)
                    {
                        obj.assigned_userid = v_AssignUsers;
                        var emailDetails = GetEmailDetailsForForwordRevert(obj);
                        if (emailDetails != null) 
                        { 
                            var emailBody = GenerateForwardRevertEmailBody(emailDetails);
                            if (emailBody != null)
                            {
                                var subject = "Urgent Action Required on SMART Project- CBO Audit Module";
                                if (_hostingEnvironment.IsProduction())
                                {
                                    emailDetails.assignedtoemail =  emailDetails.assignedtoemail == "ronak.agarwal@skpatodia.in" 
                                                                    ? "ronak.agarwal@skpatodia.in,smart.pune@skpatodia.in" 
                                                                    : emailDetails.assignedtoemail;
                                    _emailService.SendEmailAsync(emailDetails.assignedtoemail, subject, emailBody);
                                }
                            }
                        }
                    }
                }


                return resultList;
            }
            else
            {
                resultList.Message = "Value Chain Expert user does not exist. Please contact to administartor.";
                resultList.IsSuccess = false;
                return resultList;
            }

        }
       
        public Result<DataTable> RevertedCBOAuditFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false)
        {
            var funobj = new CommonFunctions();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string v_AssignUsers = "";

            if (!string.IsNullOrEmpty(obj.role_name))
            {
                if (obj.reverted_level_id == 0 && obj.role_name == "CBO")
                {
                    var cboUserFormMasterParam = new List<NpgsqlParameter>();

                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                    if (!string.IsNullOrEmpty(obj.user_id))
                        cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
                    if (obj.cboformid != null)
                        cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));
                    if (!string.IsNullOrEmpty(obj.cbo_user_id))
                        cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbo_user_id));
                    if (obj.cbo_auditform_status_masterid != null)
                        cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cbo_auditform_status_masterid));

                    //var cboUserFormMasterResultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);
                    var cboUserFormMasterResultList = _resultListDI.SelectResult("cbo.fngetcboauditformleveldetail", cboUserFormMasterParam);
                    var resultDta = JsonConvert.DeserializeObject<List<CBUUserFormMaster>>(cboUserFormMasterResultList.Data);
                    v_AssignUsers = resultDta[0].UserId;

                }
                else
                {

                    string userDetail = string.Empty;
                    if (obj.role_name.StartsWith("PIU"))
                    {
                        CBOAPIModel cboDetail = new CBOAPIModel();
                        cboDetail.check = 0;
                        cboDetail.UserId = obj.cbo_user_id;
                        var resultCBODetail = GetCBORegistrationPrimarySactionData(cboDetail).Data;
                        var cboRegistrationDataModel = JsonConvert.DeserializeObject<List<CBORegistrationModel>>(resultCBODetail).FirstOrDefault();
                        if (cboRegistrationDataModel.agencyid == 42) //Updated for Other PIU Revert
                        {
                            userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                        }
                        else
                        {
                            userDetail = GetUserList(obj.role_name, authToken, (int)cboRegistrationDataModel.agencyid);
                        }
                        v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                    }
                    if (obj.role_name.Contains("cbo"))
                    {
                        v_AssignUsers = obj.cbo_user_id;
                    }
                    else
                    {
                        userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                        v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                    }

                    //v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
            }
            else
                v_AssignUsers = obj.user_id;

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            if (obj.level_id > 0)
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
            if (!string.IsNullOrEmpty(v_AssignUsers))
                param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
            param.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbo_user_id));
            param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
            param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.reverted_level_id != null ? obj.reverted_level_id : obj.level_id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fngetcboauditformleveldetail", param);

            if (resultList != null && resultList.Data != null && resultList.Data.Rows.Count > 0)
            {
                if (Convert.ToInt32(resultList.Data.Rows[0]["flag"]) == 1)
                {
                    obj.assigned_userid = v_AssignUsers;
                    obj.forwarded_level_id = obj.reverted_level_id != null ? obj.reverted_level_id : obj.level_id;
                    var emailDetails = GetEmailDetailsForForwordRevert(obj);
                    if (emailDetails != null)
                    {
                        var emailBody = GenerateForwardRevertEmailBody(emailDetails);
                        if (emailBody != null)
                        {
                            var subject = "Urgent Action Required on SMART Project- CBO Audit Module";
                            if(_hostingEnvironment.IsProduction())
                            {
                                emailDetails.assignedtoemail = emailDetails.assignedtoemail == "ronak.agarwal@skpatodia.in"
                                ? "ronak.agarwal@skpatodia.in,smart.pune@skpatodia.in"
                                : emailDetails.assignedtoemail;
                                _emailService.SendEmailAsync(emailDetails.assignedtoemail, subject, emailBody);
                            }
                        }
                    }
                }
            }

            return resultList;
        }
        #endregion

        #region Primary Saction Reject List
        public Result<string> GetRejectChecklistMasterData(RejectChecklistMasterModel obj)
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

                resultList = _resultListDI.SelectResult("cbo.fngetrejectchecklistmasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetRejectChecklist(RejectChecklistModel obj)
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

                resultList = _resultListDI.SelectResult("cbo.fnrejectchecklistcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> InsertRejectChecklist(RejectChecklistModel obj, string authToken)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_selectedchecklistids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.selectedchecklistids));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.createdBy));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnrejectchecklistcrud", param);
                var rejectFormData = getRejectedFormDetail(obj);
                var senEmailDetailObj = Conversion.ConvertJSonToObject<List<ForwardEmailDetail>>(rejectFormData.Data).ToList();
                var userList = new List<string>();
                foreach (var item in senEmailDetailObj)
                {
                    var userDetail = GetActiveUserRoles(authToken);
                    var activeUserRoleList = JsonConvert.DeserializeObject<List<UserIDAMModel>>(userDetail);//= Conversion.JsonToObject<List<string>>(userDetail);
                    item.email = activeUserRoleList.Where(x => x.id == item.responsible_designate_officer_name).Select(x => x.email).FirstOrDefault();
                    item.mobileNo = activeUserRoleList.Where(x => x.id == item.responsible_designate_officer_name).Select(x => x.mobileNo).FirstOrDefault();
                    item.username = senEmailDetailObj[0].cboname;
                    item.responsible_designate_officer_name = activeUserRoleList.Where(x => x.id == obj.userId).Select(x => x.userName).FirstOrDefault();
                }
                try
                {
                    SendEmailNotification(senEmailDetailObj[0], 3, obj.role_name);
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    resultList.Message = ex.Message;
                    return resultList;
                }
                string strMessage = "CBO Number - " + senEmailDetailObj[0].registrationid + " " + senEmailDetailObj[0].application_name + "  Application Rejected from " + obj.role_name + " level " + senEmailDetailObj[0].deskname + " by " + senEmailDetailObj[0].responsible_designate_officer_name;
                // var d = Constant.smsSettings.SendSMS(strMessage, senEmailDetailObj[0].mobileNo);
                return resultList;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
        }
        Result<string> getRejectedFormDetail(RejectChecklistModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_loginroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleid));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formid));

            resultList = _resultListDI.SelectResult("cbo.fngetcboformleveldetail", param);

            return resultList;

        }
        #endregion

        #region FPP Section 3
        public Result<DataTable> GetProposedSubjectTypeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetproposedsubjecttypemasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject type list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetProposedSubjectSocialCategoryList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetsocialcategorymasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject social category list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetElectricCityPowerConnectionList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetelectriccitypowerconnectionmasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetBusinessActivityLabelList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetbusinessactivitieslabelsdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> InsertFPPSectionThreeDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var param2 = new List<NpgsqlParameter>();
            var param3 = new List<NpgsqlParameter>();
            var param4 = new List<NpgsqlParameter>();
            var param5 = new List<NpgsqlParameter>();
            var param6 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            var resultList2 = new Result<DataTable>();
            var resultList3 = new Result<DataTable>();
            var resultList4 = new Result<DataTable>();
            var resultList5 = new Result<DataTable>();
            var resultList6 = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param.Add(_baseRepository.PrepareCommand("@p_proposedsubjectname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ProposedSubProjectName));

                param.Add(_baseRepository.PrepareCommand("@p_proposedsubjecttypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.proposedsubjecttypeid));
                param.Add(_baseRepository.PrepareCommand("@p_decidedpriceofcommodity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DecidedPriceofCommodity));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.fincancialyearid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fincancialyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fincancialyearid));
                resultList = _resultListDI.InsertUpdateResult("cbo.fnproposedsubprojectmastercrud", param);

                ////infrastructure details
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param1.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Village));
                param1.Add(_baseRepository.PrepareCommand("@p_grampanchayat", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Grampanchayat));
                param1.Add(_baseRepository.PrepareCommand("@p_block", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Block));
                param1.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.District));
                param1.Add(_baseRepository.PrepareCommand("@p_state", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.State));
                param1.Add(_baseRepository.PrepareCommand("@p_villagelatitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Villagelatitude));
                param1.Add(_baseRepository.PrepareCommand("@p_villagelongitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Villagelongitude));
                param1.Add(_baseRepository.PrepareCommand("@p_totalrequiredland", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.InfrastructureDetails.Totalrequiredland));
                param1.Add(_baseRepository.PrepareCommand("@p_islandownedbyorganization", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Islandownedbyorganization));
                if (obj.InfrastructureDetails.Surveyno != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_surveyno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Surveyno));
                if (obj.InfrastructureDetails.Landlatitude != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_landlatitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Landlatitude));
                if (obj.InfrastructureDetails.Landlongitude != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_landlongitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Landlongitude));
                param1.Add(_baseRepository.PrepareCommand("@p_isleaseland", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Isleaseland));
                if (obj.InfrastructureDetails.Leaselandsurveyno != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_leaselandsurveyno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Leaselandsurveyno));
                if (obj.InfrastructureDetails.Tenureofagreement != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_tenureofagreement", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.InfrastructureDetails.Tenureofagreement));
                //param1.Add(_baseRepository.PrepareCommand("@p_dateofagreement", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.InfrastructureDetails.Dateofagreement));
                //if (obj.InfrastructureDetails.Dateofagreement != null || !String.IsNullOrEmpty(obj.InfrastructureDetails.Dateofagreement))
                if (!String.IsNullOrEmpty(obj.InfrastructureDetails.Dateofagreement))
                    param1.Add(_baseRepository.PrepareCommand("@p_dateofagreement", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, Convert.ToDateTime(obj.InfrastructureDetails.Dateofagreement)));
                if (obj.InfrastructureDetails.Leaselandlatitude != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_leaselandlatitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Leaselandlatitude));
                if (obj.InfrastructureDetails.Leaselandlongitude != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_leaselandlongitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Leaselandlongitude));
                param1.Add(_baseRepository.PrepareCommand("@p_socialcategoryid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.InfrastructureDetails.Socialcategoryid));
                param1.Add(_baseRepository.PrepareCommand("@p_isencroachment", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Isencroachment));
                param1.Add(_baseRepository.PrepareCommand("@p_proposedlanduse", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Proposedlanduse));
                param1.Add(_baseRepository.PrepareCommand("@p_iselectriccitysupply", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Iselectriccitysupply));
                if (obj.InfrastructureDetails.Electriccityconnectionholdername != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_electriccityconnectionholdername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Electriccityconnectionholdername));
                if (obj.InfrastructureDetails.Powerconnectiontypeid != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_powerconnectiontypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.InfrastructureDetails.Powerconnectiontypeid));
                if (obj.InfrastructureDetails.Capacity != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_capacity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Capacity));
                param1.Add(_baseRepository.PrepareCommand("@p_iswaterrequired", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Iswaterrequired));
                if (obj.InfrastructureDetails.Waterdetailsoffacilities != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_waterdetailsoffacilities", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Waterdetailsoffacilities));
                if (obj.InfrastructureDetails.Wateravailablemonth != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_wateravailablemonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.InfrastructureDetails.Wateravailablemonth));
                param1.Add(_baseRepository.PrepareCommand("@p_isroadconnectivity", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Isroadconnectivity));
                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnproposedsubjectexistinginfrastructuredetailscrud", param1);
                ////buyer details
                param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                param2.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param2.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.BuyersDetails.Buyername != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_buyername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Buyername));
                if (obj.BuyersDetails.Address != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Address));
                if (obj.BuyersDetails.Contactnumber != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_contactnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Contactnumber));
                if (obj.BuyersDetails.Authorizedpersonname != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_authorizedpersonname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Authorizedpersonname));
                if (obj.BuyersDetails.Designation != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Designation));
                if (obj.BuyersDetails.Authorizedpersoncontactnumber != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_authorizedpersoncontactnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Authorizedpersoncontactnumber));
                if (obj.BuyersDetails.Authorizedpersonemail != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_authorizedpersonemail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Authorizedpersonemail));
                if (obj.BuyersDetails.Buyerorganizationid != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_buyerorganizationid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.BuyersDetails.Buyerorganizationid));
                if (obj.BuyersDetails.Buyerannualproduce != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_buyerannualproduce", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.BuyersDetails.Buyerannualproduce));
                if (obj.BuyersDetails.Registrationno != null)
                    param2.Add(_baseRepository.PrepareCommand("@p_registrationno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Registrationno));
                resultList2 = _resultListDI.InsertUpdateResult("cbo.fnproposedsubjectselectedbuyerdetailsscrud", param2);
                if (obj.ProposedobjectiveModel != null)
                {
                    var ProposedobjectiveModelData = JsonConvert.SerializeObject(obj.ProposedobjectiveModel);
                    param3.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param3.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param3.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param3.Add(_baseRepository.PrepareCommand("@p_proposedobjectivedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProposedobjectiveModelData));
                    param3.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList3 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param3);
                }
                if (obj.QualityofAgriProduceModel != null)
                {
                    var QualityofAgriProduceModelData = JsonConvert.SerializeObject(obj.QualityofAgriProduceModel);
                    param4.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param4.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));

                    param4.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param4.Add(_baseRepository.PrepareCommand("@p_qualityofagriproducedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, QualityofAgriProduceModelData));
                    param4.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList4 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param4);
                }
                if (obj.BusinessActivitiesComponenets != null)
                {
                    var BusinessActivitiesComponenetsData = JsonConvert.SerializeObject(obj.BusinessActivitiesComponenets);
                    param5.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param5.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));

                    param5.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param5.Add(_baseRepository.PrepareCommand("@p_businessactivitiescomponenetsdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, BusinessActivitiesComponenetsData));
                    param5.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList5 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param5);
                }
                if (obj.AgriProduceAggregationModel != null)
                {
                    var AgriProduceAggregationData = JsonConvert.SerializeObject(obj.AgriProduceAggregationModel);
                    param6.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param6.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

                    param6.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param6.Add(_baseRepository.PrepareCommand("@p_agriproduceaggregationdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, AgriProduceAggregationData));
                    param6.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList6 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param6);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> getFPPSectionThreeDetails(FPPSectionThree obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fnproposedsubprojectmastercrud", param);
            return resultList;
        }
        public Result<string> getFPPSectionThreeInfraStrtuctureDetails(FPPSectionThree obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fnproposedsubjectexistinginfrastructuredetailscrud", param);
            return resultList;
        }
        public Result<string> getFPPSectionThreeBuyerDetails(FPPSectionThree obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fnproposedsubjectselectedbuyerdetailsscrud", param);
            return resultList;
        }
        public Result<string> getFPPSectionThreeKeyComponenetsDetails(FPPSectionThree obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fnproposedsubprojectkeycomponentmastercrud", param);
            return resultList;
        }

        public Result<DataTable> GetBuyerOrganizationTypeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngebuyerorganizationtypemasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject type list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> getFPPSectionThreeAgriProduceAggregationsDetails(FPPSectionThree obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetagriproduceaggregationdetails", param);
            return resultList;
        }

        #endregion

        #region FPP Section 5
        public Result<DataTable> InsertFPPSectionFiveBudgetDetails(CommonBudgetModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                if (obj.SubProjectBudgetModel != null)
                {
                    var SubProjectBudgetData = JsonConvert.SerializeObject(obj.SubProjectBudgetModel);
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param.Add(_baseRepository.PrepareCommand("@p_subprojectbudgetdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, SubProjectBudgetData));
                    param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fnsubprojectbudgetcrud", param);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> getFPPSectionFiveBudgetDetails(CommonBudgetModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fnsubprojectbudgetcrud", param);
            return resultList;
        }

        public Result<DataTable> InsertFPPSectionFiveFinanceDetails(CommonFinanceModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                if (obj.SubProjectFinanceModel != null)
                {
                    var SubProjectFinanceData = JsonConvert.SerializeObject(obj.SubProjectFinanceModel);
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param.Add(_baseRepository.PrepareCommand("@p_subprojectfinancedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, SubProjectFinanceData));
                    param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fnsubprojectfinancecrud", param);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> getFPPSectionFiveFinanceDetails(CommonFinanceModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fnsubprojectfinancecrud", param);
            return resultList;
        }

        public Result<DataTable> InsertFPPSectionFiveFinanceIndicatorDetails(SubProjectFinanceIndocatorModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                if (obj != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param.Add(_baseRepository.PrepareCommand("@p_returnoncapital", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.Returnoncapital));
                    param.Add(_baseRepository.PrepareCommand("@p_netpresentvalue", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Netpresentvalue));
                    param.Add(_baseRepository.PrepareCommand("@p_internalrateofreturn", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.Internalrateofreturn));
                    param.Add(_baseRepository.PrepareCommand("@p_paybackperiod", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Paybackperiod));
                    param.Add(_baseRepository.PrepareCommand("@p_breakevenpoint", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Breakevenpoint));
                    param.Add(_baseRepository.PrepareCommand("@p_debtservice", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Debtservice));
                    param.Add(_baseRepository.PrepareCommand("@p_sensitivityanalysis", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Sensitivityanalysis));
                    param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fnproposedsubprojectfinanceindicatormastercrud", param);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> getFPPSectionFiveFinanceInicatorDetails(SubProjectFinanceIndocatorModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fnproposedsubprojectfinanceindicatormastercrud", param);
            return resultList;
        }


        #endregion

        public Result<string> getFPPSectionThreeProposedObjectivesDetails(FPPSectionThree obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetproposedobjectivesdetails", param);
            return resultList;
        }
        public Result<string> getFPPSectionThreeQualityofAgriProduceDetails(FPPSectionThree obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetqualityofagriproducedetails", param);
            return resultList;
        }

        public Result<DataTable> InsertProposedSubprojectKeycomponentactivityDetails(FPPSectionThreeKeyComponentView obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                if (obj.ProposedSubprojectKeyComponentactivity != null)
                {
                    var ProposedSubprojectKeyComponentactivityData = JsonConvert.SerializeObject(obj.ProposedSubprojectKeyComponentactivity);
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param.Add(_baseRepository.PrepareCommand("@p_businessactivitykeycomponent_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProposedSubprojectKeyComponentactivityData));
                    param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fnproposedsubprojectkeycomponentactivitymastercrud", param);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> getProposedSubprojectKeycomponentactivityDetails(FPPSectionThreeKeyComponentView obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fnproposedsubprojectkeycomponentactivitymastercrud", param);
            return resultList;
        }
        public Result<string> getProcurementSubProjectListCBOWise(FPPSectionThreeKeyComponentView obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.fngetprocurementsubprojectlist", param);
            return resultList;
        }
        public Result<DataTable> GetProcurementStageList(ProcurementStagesModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param.Add(_baseRepository.PrepareCommand("@p_procurementcommonmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementcommonmasterid));
                //param.Add(_baseRepository.PrepareCommand("@p_procurementstageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementstageid));
                //param.Add(_baseRepository.PrepareCommand("@p_subbusinessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.subbusinessactivityid));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementstagelabelsdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> InsertProcurementStagesDetails(ProcurementStagesModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var param2 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            var resultList2 = new Result<DataTable>();
            try
            {
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param1.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementcommonmasterid));
                param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                //param1.Add(_baseRepository.PrepareCommand("@p_subbusinessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementstageid));
                //param1.Add(_baseRepository.PrepareCommand("@p_subprojectactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.subbusinessactivityid));
                param1.Add(_baseRepository.PrepareCommand("@p_subbusinessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param1.Add(_baseRepository.PrepareCommand("@p_subprojectactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param1.Add(_baseRepository.PrepareCommand("@p_planneddate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.planneddate)));
                param1.Add(_baseRepository.PrepareCommand("@p_approvedcost", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.approvedcost));
                param1.Add(_baseRepository.PrepareCommand("@p_estimatedcost", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.estimatedcost));
                param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param1.Add(_baseRepository.PrepareCommand("@p_subsidystatus", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.subsidystatus));
                param1.Add(_baseRepository.PrepareCommand("@p_tendercost", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.tendercost));
                param1.Add(_baseRepository.PrepareCommand("@p_typeofworkid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofworkid));
                param1.Add(_baseRepository.PrepareCommand("@p_approvedsubcomponentsid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.approvedsubcomponentsid));
                param1.Add(_baseRepository.PrepareCommand("@p_tendername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tendername));
                param1.Add(_baseRepository.PrepareCommand("@p_isretender", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isretender));

                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnprocurementcommonmastermastercrud", param1);
                if (Convert.ToInt32(resultList1.Data.Rows[0][0]) > 0 && obj.ProcurementStages != null)
                {
                    int procurementcommonmasterid = Convert.ToInt32(resultList1.Data.Rows[0][0]);
                    var ProcurementStagesData = JsonConvert.SerializeObject(obj.ProcurementStages);
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param.Add(_baseRepository.PrepareCommand("@p_procurementstagesdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProcurementStagesData));
                    param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_procurementcommonmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, procurementcommonmasterid));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fninsertcboprocurementstagesdata", param);
                }
                if (Convert.ToInt32(resultList1.Data.Rows[0][0]) > 0 && obj.ProcurementKeyComponentMappingMaster != null)
                {
                    int procurementcommonmasterid = Convert.ToInt32(resultList1.Data.Rows[0][0]);
                    var Procurementtenderdata = JsonConvert.SerializeObject(obj.ProcurementKeyComponentMappingMaster);
                    param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param2.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param2.Add(_baseRepository.PrepareCommand("@p_procurementtenderdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, Procurementtenderdata));
                    param2.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param2.Add(_baseRepository.PrepareCommand("@p_procurementcommonmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, procurementcommonmasterid));

                    resultList2 = _resultListDI.InsertUpdateResult("cbo.fninsertcboprocurementtenderdata", param2);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<DataTable> GetProcurementCommonDetails(ProcurementStagesModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param.Add(_baseRepository.PrepareCommand("@p_subbusinessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementstageid));
                param.Add(_baseRepository.PrepareCommand("@p_subprojectactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.subbusinessactivityid));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnprocurementcommonmastermastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> UpdateCBOCodeCBORegistrationUserDetails(CBOAPIModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOAutoCode));

                resultList = _resultListDI.InsertUpdateResult("CBO.fnupdatecbocodeincboregistrationuserdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<DataTable> InsertBusinessCalculatorCBOFile(BusinessCalculatorFile obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param1.Add(_baseRepository.PrepareCommand("@p_attachedfilename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attachedfilename));
                param1.Add(_baseRepository.PrepareCommand("@p_filetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filetype));
                //param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnbusinesscalculatorfilecbocrud", param1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> GetCBOBusinessCalculatorFile(string cbonumber, string filetype)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, cbonumber));
                //param.Add(_baseRepository.PrepareCommand("@p_attachedfilename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attachedfilename));
                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                //resultList = _resultListDI.SelectResult("cbo.fnbusinesscalculatorfilecbocrud", param);
                param.Add(_baseRepository.PrepareCommand("@p_filetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, filetype));
                resultList = _resultListDI.InsertUpdateResult("cbo.fnbusinesscalculatorfilecbocrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #region Desk wise section detail
        public Result<string> GetSectionWiseDeskList(DeskWiseSectionDetail obj, string authToken)
        {
            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formid));
            if (obj.fromdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.fromdate)));
            if (obj.todate != null)
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.todate)));
            if (obj.registrationid != null)
                param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.registrationid));
            if (obj.districtid != null && obj.districtid != "")
            {
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.districtid));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
            }
            if (obj.taluka != null)
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
            if (obj.village != null)
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
            if (obj.isprocurementpendency != null)
                param.Add(_baseRepository.PrepareCommand("@p_isprocurementpendency", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isprocurementpendency));
            if (obj.statusid != null)
                param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.statusid));
            if (obj.implementingagencyid != null)
                param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagencyid));
            if (obj.projecttype != null)
                param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));

            var resultList = _resultListDI.SelectResult("cbo.fngetdeskwisesectiondetail", param);
            return resultList;
        }
        public Result<string> GetDeskWiseSectionDetail(DeskWiseSectionDetail obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            //string district = Convert.ToString(obj.districtid);
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.deskid));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formid));
            param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.levelid));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.fromdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.fromdate)));
            if (obj.todate != null)
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.todate)));
            if (obj.registrationid != null)
                param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.registrationid));
            if (obj.districtid != null && obj.districtid != "")
            {
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.districtid));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
            }
            if (obj.taluka != null)
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
            if (obj.village != null)
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
            if (obj.isprocurementpendency != null)
                param.Add(_baseRepository.PrepareCommand("@p_isprocurementpendency", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isprocurementpendency));
            if (obj.statusid != null)
                param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.statusid));
            if (obj.implementingagencyid != null)
                param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagencyid));
            if (obj.projecttype != null)
                param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));
            resultList = _resultListDI.SelectResult("cbo.fngetdeskwisesectiondetail", param);
            var resultDta = JsonConvert.DeserializeObject<List<CBOUserSectionDetail>>(resultList.Data);
            var userList = new List<string>();
            var userDetail = GetActiveUserRoles(authToken);

            var activeUserRoleList = JsonConvert.DeserializeObject<List<CBOUserModel>>(userDetail);
            var clientRolesDict = new Dictionary<string, Dictionary<string, List<string>>>();

            foreach (var user in activeUserRoleList)
            {
                if (!clientRolesDict.ContainsKey(user.Id))
                {
                    clientRolesDict[user.Id] = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(user.ClientRoles);
                }
            }

            foreach (var item in resultDta)
            {
                if (item.ResponsibleDesignatedOfficer != null && clientRolesDict.TryGetValue(item.ResponsibleDesignatedOfficer, out var clientRoles))
                {
                    if (clientRoles.TryGetValue("Smart_Maharashtra", out var roles))
                    {
                        item.ResponsibleDesignatedOfficer = roles[0];
                        var user = activeUserRoleList.FirstOrDefault(x => x.Id == item.ResponsibleDesignatedOfficer);
                        if (user != null)
                            item.ResponsibleDesignatedOfficerName = user.FirstName + " " + user.LastName;
                    }
                }
            }

            string gg = JsonConvert.SerializeObject(resultDta);
            resultList.Data = gg;
            return resultList;
        }


        public Result<string> GetLevelByDesk(DeskWiseSectionDetail obj, string authToken)
        {
            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.deskid));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formid));
            if (obj.fromdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.fromdate)));
            if (obj.todate != null)
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.todate)));
            if (obj.registrationid != null)
                param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.registrationid));
            if (obj.districtid != null && obj.districtid != "")
            {
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.districtid));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
            }
            if (obj.taluka != null)
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
            if (obj.village != null)
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
            if (obj.isprocurementpendency != null)
                param.Add(_baseRepository.PrepareCommand("@p_isprocurementpendency", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isprocurementpendency));
            if (obj.statusid != null)
                param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.statusid));
            if (obj.implementingagencyid != null)
                param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagencyid));
            if (obj.projecttype != null)
                param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));
            resultList = _resultListDI.SelectResult("cbo.fngetdeskwisesectiondetail", param);

            return resultList;
        }

        public Result<string> GetWarehouseGodownApprovedList(ProjectImplementationReportModel obj)
        {
            
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
           
            resultList = _resultListDI.SelectResult("cbo.fngetwarehousegodownapprovedlist", param);

            return resultList;
        }
        #endregion

        #region post implementation 
        public Result<string> GetMarketLinkageMapDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            // param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagemapcrud", param);
            return resultList;
        }

        public Result<string> GetMarketLinkageMapMasterDataNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            // param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.yearid != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagemapcrud_new", param);
            return resultList;
        }

        public Result<string> GetMarketLinkageMapDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            // param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.yearid != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagemapcrud_new", param);
            return resultList;
        }

        public Result<string> GetMarketLinkageMapList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagemapcrud", param);
            return resultList;
        }

        public Result<string> GetMarketLinkageMapListNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagemapcrud_new", param);
            return resultList;
        }

        public Result<DataTable> DeleteMarketLinkageMapDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmarketlinkagemapcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteMarketLinkageMapDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmarketlinkagemapcrud_new", param);
            return resultList;
        }

        public Result<DataTable> SaveMarketLinkageMapDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));

            param.Add(_baseRepository.PrepareCommand("@datajson_marketlinkagemapdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.MarketLinkageMapDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmarketlinkagemapcrud", param);
            return resultList;
        }

        public Result<DataTable> SaveMarketLinkageMapDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.yearid != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));

            param.Add(_baseRepository.PrepareCommand("@datajson_marketlinkagemapdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.MarketLinkageMapDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmarketlinkagemapcrud_new", param);
            return resultList;
        }

        public Result<string> GetFinanceDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            //param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.SelectResult("cbo.fnfinancecrud", param);
            return resultList;
        }
        public Result<DataTable> SaveFinanceDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_financedetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.FinanceDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfinancecrud", param);
            return resultList;
        }
        public Result<string> GetFinanceList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnfinancecrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteFinanceDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfinancecrud", param);
            return resultList;
        }
        public Result<string> GetFarmerReachDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            // param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.SelectResult("cbo.fnfarmerreachcrud", param);
            return resultList;
        }
        public Result<DataTable> SaveFarmerReachDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_farmaerreachdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.FarmerReachDetails)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfarmerreachcrud", param);
            return resultList;
        }
        public Result<string> GetFarmerReachList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnfarmerreachcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteFarmerReachDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfarmerreachcrud", param);
            return resultList;
        }

        public Result<string> GetFarmerReachDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.SelectResult("cbo.fnfarmerreachcrudnew", param);
            return resultList;
        }
        public Result<DataTable> SaveFarmerReachDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_farmaerreachdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.FarmerReachDetails)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfarmerreachcrudnew", param);
            return resultList;
        }
        public Result<string> GetFarmerReachListNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnfarmerreachcrudnew", param);
            return resultList;
        }

        public Result<DataTable> DeleteFarmerReachDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfarmerreachcrudnew", param);
            return resultList;
        }
        public Result<string> GetComponentDetail()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            // param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            // param.Add(_baseRepository.PrepareCommand("@datajson_farmaerreachdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.FarmerReachDetails)));

            var resultList = _resultListDI.SelectResult("cbo.fnfarmerreachcrud", param);
            return resultList;
        }

        public Result<string> GetMarketLinkageCMADetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            //param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagecmacrud", param);
            return resultList;
        }
        public Result<DataTable> SaveMarketLinkageCMADetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_marketlinkagecmadetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.MarketLinkageCMADetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmarketlinkagecmacrud", param);
            return resultList;
        }

        public Result<string> GetMarketLinkageCMAList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagecmacrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteMarketLinkageCMADetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmarketlinkagecmacrud", param);
            return resultList;
        }

        public Result<string> GetMarketLinkageCMADetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagecmacrudnew", param);
            return resultList;
        }
        public Result<DataTable> SaveMarketLinkageCMADetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_marketlinkagecmadetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.MarketLinkageCMADetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmarketlinkagecmacrudnew", param);
            return resultList;
        }

        public Result<string> GetMarketLinkageCMAListNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnmarketlinkagecmacrudnew", param);
            return resultList;
        }

        public Result<DataTable> DeleteMarketLinkageCMADetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmarketlinkagecmacrudnew", param);
            return resultList;
        }

        public Result<string> GetEmploymentcategoryList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            // param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            // param.Add(_baseRepository.PrepareCommand("@datajson_farmaerreachdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.FarmerReachDetails)));

            var resultList = _resultListDI.SelectResult("cbo.fnemploymentgenerationcrud", param);
            return resultList;
        }
        public Result<string> GetEmploymentGenerationDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            // param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.SelectResult("cbo.fnemploymentgenerationcrud", param);
            return resultList;
        }

        public Result<string> GetEmploymentGenerationDetailNew(EmploymentGenerationObjectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if(obj.cbouserid != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.month)));

            var resultList = _resultListDI.SelectResult("cbo.fnemploymentgenerationcrud_new", param);
            return resultList;
        }

        public Result<string> GetEmploymentGenerationList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnemploymentgenerationcrud", param);
            return resultList;
        }

        public Result<string> GetEmploymentGenerationListNew(EmploymentGenerationObjectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnemploymentgenerationcrud_new", param);
            return resultList;
        }
        public Result<string> GetEmploymentGenerationYearWiseListNew(EmploymentGenerationObjectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnemploymentgenerationcrud_new", param);
            return resultList;
        }

        public Result<DataTable> DeleteEmploymentGenerationDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnemploymentgenerationcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteEmploymentGenerationDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.month)));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnemploymentgenerationcrud_new", param);
            return resultList;
        }
        public Result<DataTable> SaveEmploymentGenerationDetail(PostImplementationModel obj)
        {
            var categoryArr = new List<categoryModel>();
            List<categoryModel> categoryObj = new List<categoryModel>();
            foreach (var data in obj.EmploymentGenerationDetails)
            {
                if (data.categoryData != null && data.categoryData.Count > 0)
                {

                    foreach (var category in data.categoryData)
                    {
                        foreach (var subCategory in category)
                        {
                            // categoryArr.Add(category);
                            categoryObj.Add(subCategory);
                        }


                    }

                }
            }
            obj.EmploymentGenerationDetails = obj.EmploymentGenerationDetails.Where(x => x.categoryData == null).ToList();
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_employmentgenerationdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.EmploymentGenerationDetails)));
            param.Add(_baseRepository.PrepareCommand("@datajson_categorydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(categoryObj)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnemploymentgenerationcrud", param);
            return resultList;
        }

        public Result<DataTable> SaveEmploymentGenerationDetailNew(EmploymentGenerationObjectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_employmentgenerationdetail", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.EmploymentGenerationDetails)));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnemploymentgenerationcrud_new", param);
            return resultList;
        }
        #endregion
        public Result<string> GetCBOCode(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

                resultList = _resultListDI.SelectResult("CBO.fngetcbonumberbyuserid", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        #region report
        public Result<string> GetCBORegisteredUserFormDetail(CBOReportFilterDetail obj, string authToken)
        {
            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.districtid);
            }
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.agencyid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, Convert.ToString(obj.agencyid)));
                //if (obj.districtid != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (obj.riu != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                if (obj.projecttype != null)
                    param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));
                resultList = _resultListDI.SelectResult("CBO.fngetcbouserregisteredformdetailfinal", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> GetCBOPendingDocumentReportDetail(CBOReportFilterDetail obj, string authToken)
        {
            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.districtid);
            }

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.agencyid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, Convert.ToString(obj.agencyid)));
                if (obj.riu != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu.ToString()));
                //if (obj.districtid != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

                resultList = _resultListDI.SelectResult("CBO.fngetcbouserregisteredformdetail", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        #endregion
        public Result<DataTable> GetFinancialYearList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 0));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetfinancialyeardetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get financial year list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> InsertFPPSectionThreeKeyComponentsDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var param5 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            var resultList5 = new Result<DataTable>();
            try
            {
                if (obj.BusinessActivitiesComponenets != null)
                {
                    var BusinessActivitiesComponenetsData = JsonConvert.SerializeObject(obj.BusinessActivitiesComponenets);
                    param5.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param5.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));

                    param5.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param5.Add(_baseRepository.PrepareCommand("@p_businessactivitiescomponenetsdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, BusinessActivitiesComponenetsData));
                    param5.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList5 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param5);

                    if (resultList5.Data.Rows[0][0].ToString() == "1")
                    {
                        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                        param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                        param.Add(_baseRepository.PrepareCommand("@p_isfppsectionthree", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, true));
                        param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                        resultList = _resultListDI.InsertUpdateResult("cbo.fppsectionviewverificationcrud", param);
                    }
                    if (resultList5.Data.Rows[0][0].ToString() == "1" && obj.KeyComponentMasterApprovalDetails != null)
                    {
                        param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                        param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                        param1.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.KeyComponentMasterApprovalDetails.cbouserid));
                        param1.Add(_baseRepository.PrepareCommand("@p_totalapprovedamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.KeyComponentMasterApprovalDetails.totalapprovedamount));
                        param1.Add(_baseRepository.PrepareCommand("@p_expentitureamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.KeyComponentMasterApprovalDetails.expentitureamount));
                        param1.Add(_baseRepository.PrepareCommand("@p_approvedprojectcostamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.KeyComponentMasterApprovalDetails.approvedprojectcostamount));
                        param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginUserId));

                        resultList1 = _resultListDI.InsertUpdateResult("cbo.fppsectionthreekeycomponentmasterapprovaldetailscrud", param1);
                    }
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList5;
        }
        public Result<DataTable> GetBusinessActivityLabelListDropDown()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetbusinessactivitieslabelsnamedata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> ProcurementSubDropDownList(ProcurementSubDropDownList obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param.Add(_baseRepository.PrepareCommand("@p_subbusinessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.subbusinessactivityid));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementsubstagelabelsdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetFppsectionthreeviewverification(CommonModelforFPP obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));

            var resultList = _resultListDI.SelectResult("cbo.fppsectionviewverificationcrud", param);
            return resultList;
        }
        public Result<string> GetProcurementSubmitVerification(CommonModelforFPP obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));

            var resultList = _resultListDI.SelectResult("cbo.fngetcountforsubmittedprocurementactivity", param);
            return resultList;
        }

        public Result<DataTable> GetCbodashboarddata(CbodashboarddataModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string district = Convert.ToString(obj.district);
            if (string.IsNullOrEmpty(district))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                district = string.Join(",", districtList);

            }
            else
            {
                district = Convert.ToString(obj.district);
            }

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.checkid));
            if (obj.userid != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            if (obj.fromdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.fromdate)));
            if (obj.todate != null)
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.todate)));
            if (obj.registrationid != null)
                param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.registrationid));
            if (district != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, district));
            if (obj.taluka != null)
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
            if (obj.village != null)
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
            if (obj.isactive != null)
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            if (obj.agencyid != null)
                param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agencyid));
            if (obj.formid != null)
                param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formid));
            if (obj.fromformid != null)
                param.Add(_baseRepository.PrepareCommand("@p_fromformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fromformid));
            if (obj.statusid != null)
                param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.statusid));
            if (obj.implementingagencyid != null)
                param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagencyid));
            if (obj.riuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
            if (obj.projecttype != null)
                param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));

            resultList = _resultListDI.InsertUpdateResult("cbo.fngetcbodashboarddata", param);
            return resultList;
        }

        public Result<DataTable> GetTotalCBO()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 0));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngettotacclcbobydistrict", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get financial year list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetPropsalCBORegisteredUserDetail(PostImplementationModel obj, string authToken)
        {

            var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
            var resultList = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param);
            return resultList;
        }

        #region CBO Report
        public Result<string> GetCBODeskDesignationPendingReportDetail(CBOReportFilterDetail obj, string authToken)
        {
            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.districtid);
            }
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (obj.agencyid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, Convert.ToString(obj.agencyid)));
                //if (obj.districtid != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

                resultList = _resultListDI.SelectResult("cbo.fngetdeskanddesignationwisependencyreportdata", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        #endregion
        public Result<DataTable> GetEquipmentList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetequipmentmasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get equipment list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetUnitList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetunitmasterdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get equipment list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> ApproveCBOFormBySuperUser(ForwardCBOForm obj, string authToken)
        {
            var CBOFormLevel = new List<CBOFormLevel>();
            var rf = new Result<DataTable>();
            var resultList = new Result<string>();
            var resultForwardCBOForm = new Result<DataTable>();
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formId));

            resultList = _resultListDI.SelectResult("cbo.fngetcboformlevel", param);

            CBOFormLevel = JsonConvert.DeserializeObject<List<CBOFormLevel>>(resultList.Data).Select(x => x).ToList();

            var userList = GetActiveUserRoles(authToken);
            var activeUserList = JsonConvert.DeserializeObject<List<UserIDAMModel>>(userList);

            var lastLevel = CBOFormLevel.Select(x => x.Id).Max() + 1;
            string previousUserId = string.Empty;

            for (int i = 0; i < (CBOFormLevel.Count() + 1); i++)
            {
                var assignedUser = string.Empty;
                if ((i + 1) < lastLevel)
                {
                    var activeUsers = activeUserList.Where(x => x.roleId == CBOFormLevel[i].RoleId).Select(x => x.id).ToList();
                    var users = string.Join(",", activeUsers);
                    var userDetail = GetDistrictWiseUserDetail(users, obj.districtId).Data;
                    assignedUser = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                    //var user = activeUserList.Where(x => x.roleId == CBOFormLevel[i].RoleId).Select(x => x).FirstOrDefault();
                }

                param = new List<NpgsqlParameter>();



                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, i == 0 ? 0 : CBOFormLevel[i - 1].Id));
                param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, lastLevel == (i + 1) ? previousUserId : assignedUser));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, i == 0 ? obj.cboUserId : previousUserId));
                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, lastLevel == (i + 1) ? 6 : 3));
                param.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboUserFormMasterId));
                param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, "Forwarded by Superuser"));
                param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, lastLevel == (i + 1) ? 0 : CBOFormLevel[i].Id));

                previousUserId = assignedUser;
                //if (obj.formId <= 2 && ((i + 1) != lastLevel))
                if (obj.formId >= 1 && obj.formId < 7 && obj.formId != 2)
                {
                    resultForwardCBOForm = _resultListDI.InsertUpdateResult("cbo.fnforwardcboformbysuperuser", param);
                }
                else if (obj.formId == 2)
                {
                    if ((i + 1) != lastLevel)
                    {
                        resultForwardCBOForm = _resultListDI.InsertUpdateResult("cbo.fnforwardcboformbysuperuser", param);
                    }
                }

            }

            return resultForwardCBOForm;
        }

        public Result<string> GetcboRegistrationDetails(string userid)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userid));
            var resultList = _resultListDI.SelectResult("cbo.fngetcboregistrationdetails", param);
            return resultList;
        }
        public Result<string> GetCSATechnologyDetail(CSATechnologyDetail obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            //param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            }
            if (obj.year != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            }

            var resultList = _resultListDI.SelectResult("cbo.fncsatechnologycrud", param);
            return resultList;
        }

        public Result<string> GetCSATechnologyadoptedDetail(CSATechnologyDetail obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.month != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            }
            if (obj.year != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            }
            var resultList = _resultListDI.SelectResult("cbo.fncsatechnologyadoptedcrud", param);
            return resultList;
        }

        public Result<string> DeleteCSATechnologyadoptedDetail(CSATechnologyDetail obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.month != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            }
            if (obj.year != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            }
            var resultList = _resultListDI.SelectResult("cbo.fncsatechnologyadoptedcrud", param);
            return resultList;
        }
        public Result<DataTable> SaveCSATechnologyDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_loginuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginuserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_csatechnologydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.CSATechnologyDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fncsatechnologycrud", param);
            SaveCSATechnologyadoptedDetail(obj);
            return resultList;
        }

        public Result<DataTable> SaveCSATechnologyadoptedDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_loginuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginuserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_csatechnologyadopteddetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.csaTechnologyAdoptedDetails)));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fncsatechnologyadoptedcrud", param);
            return resultList;
        }

        public Result<string> GetCSATechnologyName(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("cbo.fngetcsatechnologyname", param);
            return resultList;
        }

        public Result<string> GetCSATechnologyList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fncsatechnologycrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteCSATechnologyDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fncsatechnologycrud", param);
            return resultList;
        }
        public Result<string> GetMonthData()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            var resultList = _resultListDI.SelectResult("cbo.fngetmonthyeardata", param);
            return resultList;
        }
        public Result<string> GetYearData()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            var resultList = _resultListDI.SelectResult("cbo.fngetmonthyeardata", param);
            return resultList;
        }

        public string GetMarketLinkageType()
        {
            var param = new List<NpgsqlParameter>();

            List<MarketinkageType> marketLinkagelst = new List<MarketinkageType>();
            MarketinkageType marketinkageObj = new MarketinkageType();
            marketinkageObj.Text = MarketLinkageType.Buyer.ToString();
            marketinkageObj.Value = (int)MarketLinkageType.Buyer;
            marketLinkagelst.Add(marketinkageObj);

            MarketinkageType marketinkageObj1 = new MarketinkageType();
            marketinkageObj1.Text = MarketLinkageType.market.ToString();
            marketinkageObj1.Value = (int)MarketLinkageType.market;
            marketLinkagelst.Add(marketinkageObj1);

            MarketinkageType marketinkageObj2 = new MarketinkageType();
            marketinkageObj2.Text = MarketLinkageType.Exporter.ToString();
            marketinkageObj2.Value = (int)MarketLinkageType.Exporter;
            marketLinkagelst.Add(marketinkageObj2);

            var resultList = JsonConvert.SerializeObject(marketLinkagelst);
            return resultList;
        }
        public Result<DataTable> InsertFPPSectionThreePhase1Details(FPPSectionThreePhase1Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param1 = new List<NpgsqlParameter>();
            var param2 = new List<NpgsqlParameter>();
            var resultList1 = new Result<DataTable>();
            var resultList12 = new Result<DataTable>();
            try
            {

                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                //param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param1.Add(_baseRepository.PrepareCommand("@p_proposedsubjectname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ProposedSubProjectName));

                param1.Add(_baseRepository.PrepareCommand("@p_proposedsubjecttypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.proposedsubjecttypeid));
                //param1.Add(_baseRepository.PrepareCommand("@p_decidedpriceofcommodity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DecidedPriceofCommodity));
                param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                //if (obj.fincancialyearid != null)
                //    param1.Add(_baseRepository.PrepareCommand("@p_fincancialyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fincancialyearid));
                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnproposedsubprojectmastercrud", param1);

                if (obj.ProposedobjectiveModel != null)
                {
                    var ProposedobjectiveModelData = JsonConvert.SerializeObject(obj.ProposedobjectiveModel);
                    param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param2.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param2.Add(_baseRepository.PrepareCommand("@p_proposedobjectivedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProposedobjectiveModelData));
                    param2.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList12 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param2);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList1.Message = ex.Message;
                return resultList1;
            }
            return resultList1;
        }
        public Result<DataTable> InsertFPPSectionThreePhase2Details(FPPSectionThreePhase2Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param1 = new List<NpgsqlParameter>();
            var resultList1 = new Result<DataTable>();
            try
            {
                ////infrastructure details
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param1.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Village));
                param1.Add(_baseRepository.PrepareCommand("@p_grampanchayat", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Grampanchayat));
                param1.Add(_baseRepository.PrepareCommand("@p_block", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Block));
                param1.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.District));
                param1.Add(_baseRepository.PrepareCommand("@p_state", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.State));
                param1.Add(_baseRepository.PrepareCommand("@p_villagelatitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Villagelatitude));
                param1.Add(_baseRepository.PrepareCommand("@p_villagelongitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Villagelongitude));
                param1.Add(_baseRepository.PrepareCommand("@p_totalrequiredland", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.InfrastructureDetails.Totalrequiredland));
                param1.Add(_baseRepository.PrepareCommand("@p_islandownedbyorganization", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Islandownedbyorganization));
                if (obj.InfrastructureDetails.Surveyno != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_surveyno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Surveyno));
                if (obj.InfrastructureDetails.Landlatitude != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_landlatitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Landlatitude));
                if (obj.InfrastructureDetails.Landlongitude != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_landlongitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Landlongitude));
                param1.Add(_baseRepository.PrepareCommand("@p_isleaseland", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Isleaseland));
                if (obj.InfrastructureDetails.Leaselandsurveyno != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_leaselandsurveyno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Leaselandsurveyno));
                if (obj.InfrastructureDetails.Tenureofagreement != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_tenureofagreement", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.InfrastructureDetails.Tenureofagreement));
                //param1.Add(_baseRepository.PrepareCommand("@p_dateofagreement", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.InfrastructureDetails.Dateofagreement));
                //if (obj.InfrastructureDetails.Dateofagreement != null || !String.IsNullOrEmpty(obj.InfrastructureDetails.Dateofagreement))
                if (!String.IsNullOrEmpty(obj.InfrastructureDetails.Dateofagreement))
                    param1.Add(_baseRepository.PrepareCommand("@p_dateofagreement", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, Convert.ToDateTime(obj.InfrastructureDetails.Dateofagreement)));
                if (obj.InfrastructureDetails.Leaselandlatitude != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_leaselandlatitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Leaselandlatitude));
                if (obj.InfrastructureDetails.Leaselandlongitude != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_leaselandlongitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Leaselandlongitude));
                param1.Add(_baseRepository.PrepareCommand("@p_socialcategoryid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.InfrastructureDetails.Socialcategoryid));
                param1.Add(_baseRepository.PrepareCommand("@p_isencroachment", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Isencroachment));
                param1.Add(_baseRepository.PrepareCommand("@p_proposedlanduse", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Proposedlanduse));
                param1.Add(_baseRepository.PrepareCommand("@p_iselectriccitysupply", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Iselectriccitysupply));
                if (obj.InfrastructureDetails.Electriccityconnectionholdername != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_electriccityconnectionholdername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Electriccityconnectionholdername));
                if (obj.InfrastructureDetails.Powerconnectiontypeid != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_powerconnectiontypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.InfrastructureDetails.Powerconnectiontypeid));
                if (obj.InfrastructureDetails.Capacity != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_capacity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Capacity));
                param1.Add(_baseRepository.PrepareCommand("@p_iswaterrequired", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Iswaterrequired));
                if (obj.InfrastructureDetails.Waterdetailsoffacilities != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_waterdetailsoffacilities", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Waterdetailsoffacilities));
                if (obj.InfrastructureDetails.Wateravailablemonth != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_wateravailablemonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.InfrastructureDetails.Wateravailablemonth));
                param1.Add(_baseRepository.PrepareCommand("@p_isroadconnectivity", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.InfrastructureDetails.Isroadconnectivity));
                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnproposedsubjectexistinginfrastructuredetailscrud", param1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList1.Message = ex.Message;
                return resultList1;
            }
            return resultList1;
        }
        public Result<DataTable> InsertFPPSectionThreePhase3Details(FPPSectionThreePhase3Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.fincancialyearid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fincancialyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fincancialyearid));
                resultList = _resultListDI.InsertUpdateResult("cbo.fnproposedsubprojectmastercrud", param);

                if (obj.AgriProduceAggregationModel != null)
                {
                    var AgriProduceAggregationData = JsonConvert.SerializeObject(obj.AgriProduceAggregationModel);
                    param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param1.Add(_baseRepository.PrepareCommand("@p_agriproduceaggregationdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, AgriProduceAggregationData));
                    param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList1 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param1);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList1.Message = ex.Message;
                return resultList1;
            }
            return resultList1;
        }
        public Result<DataTable> InsertFPPSectionThreePhase4Details(FPPSectionThreePhase4Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                ////buyer details
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.BuyersDetails.Buyername != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_buyername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Buyername));
                if (obj.BuyersDetails.Address != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Address));
                if (obj.BuyersDetails.Contactnumber != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_contactnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Contactnumber));
                if (obj.BuyersDetails.Authorizedpersonname != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_authorizedpersonname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Authorizedpersonname));
                if (obj.BuyersDetails.Designation != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Designation));
                if (obj.BuyersDetails.Authorizedpersoncontactnumber != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_authorizedpersoncontactnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Authorizedpersoncontactnumber));
                if (obj.BuyersDetails.Authorizedpersonemail != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_authorizedpersonemail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Authorizedpersonemail));
                if (obj.BuyersDetails.Buyerorganizationid != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_buyerorganizationid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.BuyersDetails.Buyerorganizationid));
                if (obj.BuyersDetails.Buyerannualproduce != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_buyerannualproduce", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.BuyersDetails.Buyerannualproduce));
                if (obj.BuyersDetails.Registrationno != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_registrationno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BuyersDetails.Registrationno));
                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnproposedsubjectselectedbuyerdetailsscrud", param1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList1;
            }
            return resultList1;
        }
        public Result<DataTable> InsertFPPSectionThreePhase5Details(FPPSectionThreePhase5Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param.Add(_baseRepository.PrepareCommand("@p_decidedpriceofcommodity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DecidedPriceofCommodity));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                resultList = _resultListDI.InsertUpdateResult("cbo.fnproposedsubprojectmastercrud", param);

                if (obj.QualityofAgriProduceModel != null)
                {
                    var QualityofAgriProduceModelData = JsonConvert.SerializeObject(obj.QualityofAgriProduceModel);
                    param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param1.Add(_baseRepository.PrepareCommand("@p_qualityofagriproducedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, QualityofAgriProduceModelData));
                    param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                    resultList1 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param1);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<DataTable> InsertFPPSectionThreePhase6Details(FPPSectionThreePhase6Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                if (obj.BusinessActivitiesComponenets != null)
                {
                    var BusinessActivitiesComponenetsData = JsonConvert.SerializeObject(obj.BusinessActivitiesComponenets);
                    param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param1.Add(_baseRepository.PrepareCommand("@p_businessactivitiescomponenetsdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, BusinessActivitiesComponenetsData));
                    param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    resultList1 = _resultListDI.InsertUpdateResult("cbo.fninsertproposedobjectivedata", param1);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList1;
            }
            return resultList1;
        }
        public Result<string> GetGHGgoatRearingdetails(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            // param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
            if (obj.yearid != null)
                param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));

            var resultList = _resultListDI.SelectResult("cbo.fnghggoatrearingdetailscrud", param);
            return resultList;
        }
        public Result<string> GetGHGgoatRearingdetailsDropdown()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("cbo.fngetghggoatrearingdetailsdropdown", param);
            return resultList;
        }
        public Result<DataTable> saveGHGgoatRearingdetails(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_ghggoatrearingdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.ghgGoatRearingDetails)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnghggoatrearingdetailscrud", param);
            return resultList;
        }

        public Result<string> GetGhgEmissionGoatList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnghggoatrearingdetailscrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteGhgEmissionGoatDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnghggoatrearingdetailscrud", param);
            return resultList;
        }


        public Result<string> GetCSATechnologyReport(CSATechnologyDetail obj, string authToken)
        {
            var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            var userList = new List<string>();
            string userIds = string.Empty;

            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);

            if (districts != null)
            {
                var param1 = new List<NpgsqlParameter>();

                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param1.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                var resultList1 = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param1);

                var resultData = JsonConvert.DeserializeObject<List<CSAUserDetailModel>>(resultList1.Data);

                for (int i = 0; i < resultData.Count; i++)
                {
                    string userid = resultData[i].userid;
                    userList.Add(userid);
                }
                userIds = string.Join(",", userList);
            }

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            if (userIds != null)
                param.Add(_baseRepository.PrepareCommand("@p_userids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userIds));

            var resultList = _resultListDI.SelectResult("cbo.fngetcsatechnologyreportdata", param);
            return resultList;
        }

        public Result<string> GetRenewableEnergySourceInfrastReport(PostImplementationReport obj, string authToken)
        {
            var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            var userList = new List<string>();
            string userIds = string.Empty;

            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);

            if (districts != null)
            {
                var param1 = new List<NpgsqlParameter>();

                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param1.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                var resultList1 = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param1);

                var resultData = JsonConvert.DeserializeObject<List<CSAUserDetailModel>>(resultList1.Data);

                for (int i = 0; i < resultData.Count; i++)
                {
                    string userid = resultData[i].userid;
                    userList.Add(userid);
                }
                userIds = string.Join(",", userList);
            }

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.month != 0 && obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != 0 && obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            if (userIds != null)
                param.Add(_baseRepository.PrepareCommand("@p_userids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userIds));

            var resultList = _resultListDI.SelectResult("cbo.fngetrenewableenergysourcereportdata", param);
            return resultList;
        }

        public Result<string> GetRenewableEnergyList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud", param);
            return resultList;
        }

        public Result<string> GetRenewableEnergyListNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud_new", param);
            return resultList;
        }

        public Result<DataTable> DeleteRenewableEnergyDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnrenewableenergysourceinfrastcrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteRenewableEnergyDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnrenewableenergysourceinfrastcrud_new", param);
            return resultList;
        }



        public Result<string> GetFinanceReport(PostImplementationReport obj, string authToken)
        {
            var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            var userList = new List<string>();
            string userIds = string.Empty;

            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);

            if (districts != null)
            {
                var param1 = new List<NpgsqlParameter>();

                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param1.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                var resultList1 = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param1);

                var resultData = JsonConvert.DeserializeObject<List<CSAUserDetailModel>>(resultList1.Data);

                for (int i = 0; i < resultData.Count; i++)
                {
                    string userid = resultData[i].userid;
                    userList.Add(userid);
                }
                userIds = string.Join(",", userList);
            }

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            if (userIds != null)
                param.Add(_baseRepository.PrepareCommand("@p_userids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userIds));

            var resultList = _resultListDI.SelectResult("cbo.fngetfinancereportdata", param);
            return resultList;
        }

        public Result<string> GetFarmerReachReport(PostImplementationReport obj, string authToken)
        {
            var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            var userList = new List<string>();
            string userIds = string.Empty;

            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);

            if (districts != null)
            {
                var param1 = new List<NpgsqlParameter>();

                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param1.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                var resultList1 = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param1);

                var resultData = JsonConvert.DeserializeObject<List<CSAUserDetailModel>>(resultList1.Data);

                for (int i = 0; i < resultData.Count; i++)
                {
                    string userid = resultData[i].userid;
                    userList.Add(userid);
                }
                userIds = string.Join(",", userList);
            }

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));
            if (obj.toyear != null)
                param.Add(_baseRepository.PrepareCommand("@p_toyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.toyear)));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.month)));
            if (obj.tomonth != null)
                param.Add(_baseRepository.PrepareCommand("@p_tomonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.tomonth)));
            if (userIds != null)
                param.Add(_baseRepository.PrepareCommand("@p_userids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userIds));

            var resultList = _resultListDI.SelectResult("cbo.fngetfarmerreachreportdata", param);
            return resultList;
        }

        public Result<string> GetEmploymentGenerationReport(PostImplementationReport obj, string authToken)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.month != null && obj.month != 0)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null && obj.year != 0)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            //if (userIds != null)
            //    param.Add(_baseRepository.PrepareCommand("@p_userids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userIds));

            var resultList = _resultListDI.SelectResult("cbo.fngetemploymentgenerationreportdata", param);
            return resultList;

            //var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            //var userList = new List<string>();
            //string userIds = string.Empty;

            //var districtList = new List<string>();
            //foreach (var r in userDistrictList)
            //{
            //    districtList.Add(r.ItemArray[0].ToString());
            //}

            //string districts = string.Join(",", districtList);

            //if (districts != null)
            //{
            //    var param1 = new List<NpgsqlParameter>();

            //    param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            //    param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            //    param1.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
            //    var resultList1 = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param1);

            //    var resultData = JsonConvert.DeserializeObject<List<CSAUserDetailModel>>(resultList1.Data);

            //    for (int i = 0; i < resultData.Count; i++)
            //    {
            //        string userid = resultData[i].userid;
            //        userList.Add(userid);
            //    }
            //    userIds = string.Join(",", userList);
            //}


        }
        public Result<string> GetMarketLinkageCMAReport(PostImplementationReport obj, string authToken)
        {


            var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            var userList = new List<string>();
            string userIds = string.Empty;

            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);
            if (districts != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                var resultListOfCBOUser = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param);


                var resultData = JsonConvert.DeserializeObject<List<dynamic>>(resultListOfCBOUser.Data);
                for (int i = 0; i < resultData.Count; i++)
                {
                    string userid = resultData[i].userid;
                    userList.Add(userid);
                }
                userIds = string.Join(",", userList);
            }
            var param1 = new List<NpgsqlParameter>();
            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.month != 0)
                param1.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != 0)
                param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            param1.Add(_baseRepository.PrepareCommand("@p_userids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userIds));
            var resultList = _resultListDI.SelectResult("cbo.fngetmarketlinkagecmareportdata", param1);


            return resultList;
        }


        public Result<string> GetMarketLinkagePPMapReport(PostImplementationReport obj, string authToken)
        {


            var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            var userList = new List<string>();
            string userIds = string.Empty;

            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);
            if (districts != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                var resultListOfCBOUser = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param);


                var resultData = JsonConvert.DeserializeObject<List<dynamic>>(resultListOfCBOUser.Data);
                for (int i = 0; i < resultData.Count; i++)
                {
                    string userid = resultData[i].userid;
                    userList.Add(userid);
                }
                userIds = string.Join(",", userList);
            }
            var param1 = new List<NpgsqlParameter>();
            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.month != 0 && obj.month != null)
                param1.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != 0 && obj.year != null)
                param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            param1.Add(_baseRepository.PrepareCommand("@p_userids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userIds));
            var resultList = _resultListDI.SelectResult("cbo.fngetmarketlinkageppmapreportdata", param1);


            return resultList;
        }

        public Result<string> GetNewMarketLinkagePPMapReport(PostImplementationReport obj, string authToken)
        {

            var param1 = new List<NpgsqlParameter>();
            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            if (obj.year != 0 && obj.year != null)
                param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            if (obj.crop != 0 && obj.crop != null)
                param1.Add(_baseRepository.PrepareCommand("@p_crop", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.crop));

            var resultList = _resultListDI.SelectResult("cbo.fngetnewmarketlinkageppmapreportdata", param1);

            return resultList;
        }

        public Result<string> GetPPWarehouseReport(PostImplementationReport obj, string authToken)
        {

            var param1 = new List<NpgsqlParameter>();
            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.month != 0 && obj.month != null)
                param1.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != 0 && obj.year != null)
                param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            var resultList = _resultListDI.SelectResult("cbo.fngetppwarehousereportdata", param1);

            return resultList;
        }
        
        public Result<string> GetDecentralizedWarehousingReport(PostImplementationReport obj, string authToken)
        {

            var param1 = new List<NpgsqlParameter>();
            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.month != 0 && obj.month != null)
                param1.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != 0 && obj.year != null)
                param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            var resultList = _resultListDI.SelectResult("cbo.fngetdecentralizedwarehousereportdata", param1);

            return resultList;
        }

        public Result<string> GetCIIReport(PostImplementationReport obj, string authToken)
        {
            var param1 = new List<NpgsqlParameter>();
            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if (obj.month != 0 && obj.month != null)
                param1.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != 0 && obj.year != null)
                param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            if (obj.approvedSubProject != 0 && obj.approvedSubProject != null)
                param1.Add(_baseRepository.PrepareCommand("@p_approvedsubproject", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.approvedSubProject));
            var resultList = _resultListDI.SelectResult("cbo.fnciiformreport", param1);

            return resultList;
        }

        public Result<string> GetGHGvaluechainReport(GHGvaluechainReport obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.createdby));

            var resultList = _resultListDI.SelectResult("cbo.fnghgagrivaluechainreport", param);
            return resultList;
        }
        public Result<DataTable> getRIUListDetails()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                resultList = _resultListDI.InsertUpdateResult("cbo.fngetriudetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetProcurementReport(EslipReportModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                //int chk = obj.riuid > 0 ? 0 : 1;
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, chk));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                //param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (!string.IsNullOrEmpty(obj.riu))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu));
                if (!string.IsNullOrEmpty(obj.diu))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.diu));
                if (!string.IsNullOrEmpty(obj.piu))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
                if (!string.IsNullOrEmpty(obj.worktype))
                    param.Add(_baseRepository.PrepareCommand("@p_worktype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.worktype));
                if (obj.tenderrange > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderrange", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderrange));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                if(!string.IsNullOrEmpty(obj.projecttype))
                    param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region district wise report
        public Result<string> GetDistrictWiseCBOUserFormReportData(CbodashboarddataModel obj, string authToken)
        {
            var resultList = new Result<string>();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string districts = Convert.ToString(obj.district);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();


                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                if (districtList.Count() == 1)
                {
                    if (int.Parse(districtList[0], 0) >= 43 && int.Parse(districtList[0], 0) <= 53)
                    {
                        obj.checkid = 3;
                    }
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.district);
            }

            if (districts != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.checkid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                if (obj.fromdate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.fromdate)));
                if (obj.todate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.todate)));
                if (obj.registrationid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.registrationid));
                //if (districts != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.taluka != null)
                    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
                if (obj.village != null)
                    param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
                if (obj.isactive != null)
                    param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
                if (obj.agencyid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agencyid));
                if (obj.formid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formid));
                if (obj.statusid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.statusid));
                if (obj.implementingagencyid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagencyid));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.projecttype != null)
                    param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));
                resultList = _resultListDI.SelectResult("cbo.fngetdistrictwisecbouserformreportdata", param);
            }
            return resultList;
        }

        public Result<string> GetCBOUserWiseFormStatusData(CBOGEOTaggingModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (obj.district != null)
                    param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
                if (obj.taluka != null)
                    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));
                if(obj.category != null)
                    param.Add(_baseRepository.PrepareCommand("@p_category", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.category));
                resultList = _resultListDI.SelectResult("cbo.fngetcbouserwiseformstatusdetail", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        //public Result<DataTable> ForwardPostImplementationForm(CBOFormActionModel obj, string authToken)
        //{
        //    string v_AssignUsers = "";
        //    var resultList = new Result<DataTable>();
        //    var jString = JsonConvert.SerializeObject(obj);
        //    string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

        //    ForwardEmailDetail forwardEmailDetailObj = new ForwardEmailDetail();
        //    if (!string.IsNullOrEmpty(obj.role_name))
        //    {
        //        var userDetail = GetUserList(obj.role_name, authToken, obj.district_id);

        //        v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
        //    }
        //    else
        //    {
        //        var userDetail = GetDistrictWiseUserDetail(obj.user_id, obj.district_id).Data;
        //        v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
        //    }

        //    if (v_AssignUsers != null)
        //    {
        //        var param = new List<NpgsqlParameter>();
        //        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
        //        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
        //        if (obj.desk_id > 0)
        //            param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
        //        if (obj.level_id >= 0)
        //            param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
        //        if (!string.IsNullOrEmpty(v_AssignUsers))
        //            param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
        //        param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
        //        param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
        //        param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
        //        param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
        //        param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.forwarded_level_id != null ? obj.forwarded_level_id : obj.level_id));
        //        param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
        //        param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));

        //        resultList = _resultListDI.InsertUpdateResult("cbo.fngetcboformleveldetail", param);

        //        return resultList;
        //    }
        //    else
        //    {
        //        resultList.Message = "Value Chain Expert user does not exist. Please contact to administartor.";
        //        resultList.IsSuccess = false;
        //        return resultList;
        //    }

        //}
        public Result<string> GetKPIReport(CbodashboarddataModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            //var resultList = new Result<DataTable>();
            var resultList = new Result<string>();
            string districts = Convert.ToString(obj.district);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();


                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.district);
            }
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.checkid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                //resultList = _resultListDI.InsertUpdateResult("cbo.fngetkpireportdata", param);
                resultList = _resultListDI.SelectResult("cbo.fngetkpireportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetMNEIndicatorCount(mneModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            //var resultList = new Result<DataTable>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.districtid));
                if (obj.taluka != null)
                    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
                if (obj.village != null)
                    param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
                if (obj.implementingagencyid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagencyid));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.projecttype != null)
                    param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));
                if (obj.statusid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.statusid));
                resultList = _resultListDI.SelectResult("cbo.fngetpostimplemantationdashboardcount", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetDistrictAndCBODetails(CboAndDistrictDetails obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                //param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                if (obj.districtid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                //if (obj.diuid != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));
                resultList = _resultListDI.InsertUpdateResult("cbo.fngetdistrictandcbodata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetKPICBOLevelReport(CbodashboarddataModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            //var resultList = new Result<DataTable>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                //resultList = _resultListDI.InsertUpdateResult("cbo.fngetkpireportdata", param);
                resultList = _resultListDI.SelectResult("cbo.fngetkpicbolevelreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteProposedobjective(ProposedobjectiveModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfppsectionthreedata", param);
            return resultList;
        }
        public Result<DataTable> DeleteAgriProduceAggregation(AgriProduceAggregationModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfppsectionthreedata", param);
            return resultList;
        }
        public Result<DataTable> DeleteQualityParametersofAgriProduce(QualityofAgriProduceModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfppsectionthreedata", param);
            return resultList;
        }
        public Result<DataTable> DeleteFppSectionFiveBudgetDetails(SubProjectBudgetModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            //param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fnsubprojectbudgetcrud", param);
            return resultList;
        }
        public Result<string> GetRIUKPIReport(CbodashboarddataModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            //var resultList = new Result<DataTable>();
            var resultList = new Result<string>();
            string districts = Convert.ToString(obj.district);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();
                string userIds = string.Empty;
                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }
                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.district);
            }
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.checkid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                //resultList = _resultListDI.InsertUpdateResult("cbo.fngetkpireportdata", param);
                resultList = _resultListDI.SelectResult("cbo.fngetriukpireportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> getFPPSectionThreeBusinessActivityApprovalDetails(FPPSectionThree obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.SelectResult("cbo.getbusinessactivityapprovaldetails", param);
            return resultList;
        }
        public Result<string> GetGrantWiseReport(CbodashboarddataModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            //var resultList = new Result<DataTable>();
            var resultList = new Result<string>();
            string districts = Convert.ToString(obj.district);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();
                string userIds = string.Empty;
                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }
                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.district);
            }
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.checkid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                //resultList = _resultListDI.InsertUpdateResult("cbo.fngetkpireportdata", param);
                resultList = _resultListDI.SelectResult("cbo.fngetgrantwisereportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> getGrantwiseReportCBOwise(CbodashboarddataModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.checkid));
                if(obj.district != null)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
                if(obj.riuid != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                resultList = _resultListDI.SelectResult("cbo.fngetgrantwisereportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> ProcurementApprovedSubComponentDropDownList(ProcurementApprovedSubComponentDropDownModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jString = JsonConvert.SerializeObject(obj);
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param.Add(_baseRepository.PrepareCommand("@p_worktypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktypeid));
                param.Add(_baseRepository.PrepareCommand("@p_procurementid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementid));
                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementapprovedsubcomponentdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetProcurementTenderList(ProcurementtendorlistModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));
                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementtenderdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteProcurementTender(ProcurementStagesModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementcommonmasterid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_approvedsubcomponentsid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.approvedsubcomponentsid));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fnprocurementcommonmastermastercrud", param);
            return resultList;
        }
        public Result<DataTable> FormwardCBOProcurementFormDetail(CBOFormActionModel obj, string authToken)
        {
            string v_AssignUsers = "";
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            ForwardEmailDetail forwardEmailDetailObj = new ForwardEmailDetail();
            if (!string.IsNullOrEmpty(obj.role_name))
            {
                if (obj.role_name == "CBO")
                {
                    var cboUserFormMasterParam = new List<NpgsqlParameter>();

                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));

                    var cboUserFormMasterResultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);
                    var resultDta = JsonConvert.DeserializeObject<List<CBUUserFormMaster>>(cboUserFormMasterResultList.Data);
                    v_AssignUsers = resultDta[0].UserId;

                }
                else
                {
                    var userDetail = GetUserList(obj.role_name, authToken, obj.district_id);

                    v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
            }
            else
            {
                var userDetail = GetDistrictWiseUserDetail(obj.user_id, obj.district_id).Data;
                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
            }

            if (v_AssignUsers != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.desk_id > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
                if (obj.level_id >= 0)
                    param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
                if (!string.IsNullOrEmpty(v_AssignUsers))
                    param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
                param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
                param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
                param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.forwarded_level_id != null ? obj.forwarded_level_id : obj.level_id));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
                param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));
                param.Add(_baseRepository.PrepareCommand("@p_procurementheaderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementheaderid));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementcboformleveldetail", param);
                return resultList;
            }
            else
            {
                resultList.Message = "Value Chain Expert user does not exist. Please contact to administartor.";
                resultList.IsSuccess = false;
                return resultList;
            }
            //var d = Constant.smsSettings.SendSMS(strMessage, senEmailDetailObj[0].mobileNo);
        }
        public Result<DataTable> RevertedCBOProcurementFormDetail(CBOFormActionModel obj, string authToken)
        {
            var funobj = new CommonFunctions();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string v_AssignUsers = "";

            if (!string.IsNullOrEmpty(obj.role_name))
            {
                if (obj.reverted_level_id == 0 && obj.role_name == "CBO")
                {
                    var cboUserFormMasterParam = new List<NpgsqlParameter>();

                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));

                    var cboUserFormMasterResultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);
                    var resultDta = JsonConvert.DeserializeObject<List<CBUUserFormMaster>>(cboUserFormMasterResultList.Data);
                    v_AssignUsers = resultDta[0].UserId;

                }
                else
                {
                    var userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                    v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
            }
            else
                v_AssignUsers = obj.user_id;

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            //if (obj.desk_id > 0)
            //    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
            if (obj.level_id > 0)
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
            if (!string.IsNullOrEmpty(v_AssignUsers))
                param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
            param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.reverted_level_id != null ? obj.reverted_level_id : obj.level_id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));
            param.Add(_baseRepository.PrepareCommand("@p_correctionat", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.correctionat));
            param.Add(_baseRepository.PrepareCommand("@p_revert_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_procurementheaderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementheaderid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementcboformleveldetail", param);
            return resultList;
        }
        public Result<DataTable> DeleteBusinessActivityComponent(BusinessActivitiesComponenetsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginUserId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfppsectionthreetableno15deletedata", param);
            return resultList;
        }

        public Result<string> GetProgressReportLabelList(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (obj.worktypeid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_worktypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktypeid));

                resultList = _resultListDI.SelectResult("cbo.fngetprogressreportlabelsdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetProgressReportBillDetailList(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                resultList = _resultListDI.SelectResult("cbo.fngetprogressreportlabelsdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetProgressReportBillDataList(CBOAPIModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                if (obj.UserId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.SelectResult("cbo.fngetprogressreportlabelsdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetProgressReportWorkType(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));

                resultList = _resultListDI.SelectResult("CBO.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetProgressReportTenderListData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));

                resultList = _resultListDI.SelectResult("CBO.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> InsertProgressReportDetail(ProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.id != null && obj.id != 0)
                    param1.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                if (obj.cboNumber != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboNumber));
                param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param1.Add(_baseRepository.PrepareCommand("@p_tenderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderid));
                param1.Add(_baseRepository.PrepareCommand("@p_worktypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktypeid));
                param1.Add(_baseRepository.PrepareCommand("@p_progressdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.progressdate));
                param1.Add(_baseRepository.PrepareCommand("@p_workcompleteid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.workcompleteid)));
                param1.Add(_baseRepository.PrepareCommand("@p_workfilename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.workfilename));
                param1.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));

                if (obj.workingdrawing != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_workingdrawing", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.workingdrawing));
                if (obj.sanctionestimatecopy != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_sanctionestimatecopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sanctionestimatecopy));
                if (obj.l1contractBOQ != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_l1contractboq", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.l1contractBOQ));
                param1.Add(_baseRepository.PrepareCommand("@p_israbill", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.israbill));


                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnprogressmonitoringreportmastercrud", param1);

                if (Convert.ToInt32(resultList1.Data.Rows[0][0]) > 0 && obj.ProgressReportBillDetail != null)
                {
                    int procurementcommonmasterid = Convert.ToInt32(resultList1.Data.Rows[0][0]);
                    var ProgressReportBillData = JsonConvert.SerializeObject(obj.ProgressReportBillDetail);
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboNumber));
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_progressreportbilldata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProgressReportBillData));
                    //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_progressreportworkcompletemasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, procurementcommonmasterid));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fnprogressmonitoringreportmastercrud", param);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList1;
        }

        public Result<DataTable> UpdateProgressReportDetail(ProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.id != null && obj.id != 0)
                    param1.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                if (obj.cboNumber != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboNumber));
                param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param1.Add(_baseRepository.PrepareCommand("@p_tenderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderid));
                param1.Add(_baseRepository.PrepareCommand("@p_worktypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktypeid));
                param1.Add(_baseRepository.PrepareCommand("@p_progressdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.progressdate));
                param1.Add(_baseRepository.PrepareCommand("@p_workcompleteid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.workcompleteid)));
                param1.Add(_baseRepository.PrepareCommand("@p_workfilename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.workfilename));
                param1.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));

                if (obj.workingdrawing != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_workingdrawing", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.workingdrawing));
                if (obj.sanctionestimatecopy != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_sanctionestimatecopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sanctionestimatecopy));
                if (obj.l1contractBOQ != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_l1contractboq", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.l1contractBOQ));
                param1.Add(_baseRepository.PrepareCommand("@p_israbill", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.israbill));


                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnprogressmonitoringreportmastercrud", param1);

                if (Convert.ToInt32(resultList1.Data.Rows[0][0]) > 0 && obj.ProgressReportBillDetail != null)
                {
                    int procurementcommonmasterid = Convert.ToInt32(resultList1.Data.Rows[0][0]);
                    var ProgressReportBillData = JsonConvert.SerializeObject(obj.ProgressReportBillDetail);
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 10));// For update only Final RA bill details
                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboNumber));
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_progressreportbilldata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProgressReportBillData));
                    //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_progressreportworkcompletemasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, procurementcommonmasterid));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fnprogressmonitoringreportmastercrud", param);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList1;
        }

        public Result<DataTable> DeleteProgressReport(ProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboNumber));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_tenderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderid));
                param.Add(_baseRepository.PrepareCommand("@p_worktypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktypeid));
                param.Add(_baseRepository.PrepareCommand("@p_workcompleteid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.workcompleteid)));
                param.Add(_baseRepository.PrepareCommand("@p_progressreportworkcompletemasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnprogressmonitoringreportmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetProgressReportDetailList(ProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.cboNumber != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboNumber));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.SelectResult("CBO.fnprogressmonitoringreportmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetProgressReportDataByID(ProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
                if (obj.id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.SelectResult("CBO.fnprogressmonitoringreportmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> FormwardCBOProgressReportFormDetail(CBOFormActionModel obj, string authToken)
        {
            string v_AssignUsers = "";
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            ForwardEmailDetail forwardEmailDetailObj = new ForwardEmailDetail();
            if (!string.IsNullOrEmpty(obj.role_name))
            {
                var userDetail = GetUserList(obj.role_name, authToken, obj.district_id);

                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
            }
            else
            {
                var userDetail = GetDistrictWiseUserDetail(obj.user_id, obj.district_id).Data;
                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
            }

            if (v_AssignUsers != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.desk_id > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
                if (obj.level_id >= 0)
                    param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
                if (!string.IsNullOrEmpty(v_AssignUsers))
                    param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
                param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
                param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
                param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.forwarded_level_id != null ? obj.forwarded_level_id : obj.level_id));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
                param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));
                param.Add(_baseRepository.PrepareCommand("@p_progressreportid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.progressreportid));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprogressreportcboformleveldetail", param);
                return resultList;
            }
            else
            {
                resultList.Message = "Value Chain Expert user does not exist. Please contact to administartor.";
                resultList.IsSuccess = false;
                return resultList;
            }
            //var d = Constant.smsSettings.SendSMS(strMessage, senEmailDetailObj[0].mobileNo);
        }
        public Result<DataTable> RevertedProgressReportFormDetail(CBOFormActionModel obj, string authToken)
        {
            var funobj = new CommonFunctions();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string v_AssignUsers = "";
            if (!string.IsNullOrEmpty(obj.role_name))
            {
                if (obj.reverted_level_id == 0 && obj.role_name == "CBO")
                {
                    var cboUserFormMasterParam = new List<NpgsqlParameter>();
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
                    var cboUserFormMasterResultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);
                    var resultDta = JsonConvert.DeserializeObject<List<CBUUserFormMaster>>(cboUserFormMasterResultList.Data);
                    v_AssignUsers = resultDta[0].UserId;
                }
                else
                {
                    var userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                    v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
            }
            else
                v_AssignUsers = obj.user_id;

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            //if (obj.desk_id > 0)
            //    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
            if (obj.level_id > 0)
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
            if (!string.IsNullOrEmpty(v_AssignUsers))
                param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
            param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.reverted_level_id != null ? obj.reverted_level_id : obj.level_id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));
            param.Add(_baseRepository.PrepareCommand("@p_correctionat", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.correctionat));
            param.Add(_baseRepository.PrepareCommand("@p_revert_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_progressreportid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.progressreportid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fngetprogressreportcboformleveldetail", param);
            return resultList;
        }

        public Result<string> GetProjectImplementationPlanningReportDetails(ProjectImplementationPlanningReportModel obj, string authToken)
        {

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_cbo_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
                //if (obj.startyear != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.startyear));

                //param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));

                resultList = _resultListDI.SelectResult("cbo.fngetcboprojectimplementationplanningdetailsreport", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetCboWiseActualDatesForProjectImplementation(ProjectImplementationPlanningReportModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_cbo_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

                resultList = _resultListDI.SelectResult("cbo.fngetcbowiseactualdatesforprojectimplementation", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> InsertUpdateStagesOfActionForProjectConstruction(ProjectSteps obj)
        {

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbo_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
                param.Add(_baseRepository.PrepareCommand("@p_projectstagedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj));

                resultList = _resultListDI.SelectResult("cbo.fninsertupdatestagesofactionforprojectconstruction", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetProgressMonitoringReport(CboAndDistrictDetails obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (obj.districtid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                if (obj.tranchedays != null)
                    param.Add(_baseRepository.PrepareCommand("@p_tranchedays", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tranchedays));

                resultList = _resultListDI.SelectResult("cbo.fngetprogressmonitoringreport", param);

                var result = JsonConvert.DeserializeObject<List<ProjectMonitoringReportDetailsList>>(resultList.Data);

                var projectMonitoringDetails = result.Where(p => p.UniqueTender == 1).Select(p => new ProjectMonitoringDetails() {
                    UniqueCBO = p.UniqueCBO,
                    UniqueTender = p.UniqueTender,
                    SrNo = p.SrNo,
                    TenderId1 = p.TenderId1,
                    TenderId2 = p.TenderId2,
                    CboCode = p.CboCode,
                    PIU = p.PIU,
                    RIU = p.RIU,
                    DIU = p.DIU,
                    CboName = p.CboName,
                    SPACDate = p.SPACDate,
                    Components = p.Components,
                    CropNames = p.CropNames,
                    ProposalCost = p.ProposalCost,
                    ApprovalCost = p.ApprovalCost,
                    GrantsReleased = p.GrantsReleased,
                    Tranche1Amount = p.Tranche1Amount,
                    Tranche1Date = p.Tranche1Date,
                    Tranche2Amount = p.Tranche2Amount,
                    Tranche2Date = p.Tranche2Date,
                    Tranche3Amount = p.Tranche3Amount,
                    Tranche3Date = p.Tranche3Date,
                    Tranche4Amount = p.Tranche4Amount,
                    Tranche4Date = p.Tranche4Date,
                    TotalTranche = p.TotalTranche,
                    SanctionOrderDate = p.SanctionOrderDate,
                    ExpenditureAsPerESlip = p.ExpenditureAsPerESlip,
                    TrancheDaysDiff = p.TrancheDaysDiff,
                    TenderAndProgressReportDetails = result.Where(r => r.UniqueCBO == p.UniqueCBO).AsEnumerable().
                    Select(t=>new ProjectMonitoringCboTenderAndProgressReportDetails()
                    {
                        TenderId1 = t.TenderId1,
                        TenderName = t.TenderName,
                        CBOCost =  t.CBOCost,
                        BOQSanction = t.BOQSanction,
                        AdvertiseStage = t.AdvertiseStage,
                        TechnicalBidStage = t.TechnicalBidStage,
                        FianincialBidStage = t.FianincialBidStage,
                        WorkOrderStage = t.WorkOrderStage,
                        TenderCost = t.TenderCost,
                        AwardCost = t.AwardCost,
                        NameOfAgencyOrContractor = t.NameOfAgencyOrContractor,
                        DateOfWorkOrder = t.DateOfWorkOrder,
                        Timelimit = t.Timelimit,

                        TenderId2 = t.TenderId2,
                        PercentageWorkComplete = t.PercentageWorkComplete,
                        MBRecord = t.MBRecord,
                        FirstRABillAmount = t.FirstRABillAmount,
                        FirstRABillDate = t.FirstRABillDate,
                        SecondRABillAmount = t.SecondRABillAmount,
                        SecondRABillDate = t.SecondRABillDate,
                        ThirdRABillAmount = t.ThirdRABillAmount,
                        ThirdRABillDate = t.ThirdRABillDate,
                        FourthRABillAmount = t.FourthRABillAmount,
                        FourthRABillDate = t.FourthRABillDate,
                        FinalRABillAmount = t.FinalRABillAmount,
                        FinalRABillDate = t.FinalRABillDate,
                        Remark = t.Remark
                    }).ToList()
                }).ToList();

                var TempResult = new Result<string>();
                TempResult.Data = JsonConvert.SerializeObject(projectMonitoringDetails);
                TempResult.IsSuccess = true;
                return TempResult;

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetDiuWiseCBOCurrentProgressReport(SocialInclusionReportObjectModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.cbouserid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
                if (obj.districtid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                resultList = _resultListDI.SelectResult("cbo.fngetdiuwisecbocurrentprogressreport", param);

                return resultList;

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<ProcurementDashboardChartsModel> GetProcurementDashboardDetails(ProcurementDashboardParamsModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultData = new List<ProcurementDashboardDataModel>();

            var resultList = new Result<ProcurementDashboardChartsModel>
            {
                Data = new ProcurementDashboardChartsModel() // Initialize the Data property
            };
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));

                if (!string.IsNullOrEmpty(obj.RIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIUList));
                if (!string.IsNullOrEmpty(obj.DIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIUList));
                if (!string.IsNullOrEmpty(obj.PIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIUList));
                if (!string.IsNullOrEmpty(obj.typeofwork))
                    param.Add(_baseRepository.PrepareCommand("@p_worktype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.typeofwork));
                if (obj.tenderrange > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderrange", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderrange));
                if (obj.FromDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.FromDate));
                if (obj.ToDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.ToDate));
                if (!string.IsNullOrEmpty(obj.CBOUserIds))
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOUserIds));
                if (!string.IsNullOrEmpty(obj.CBOCodes))
                    param.Add(_baseRepository.PrepareCommand("@p_cbocodes", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOCodes));
                if (obj.projecttype > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projecttype));
                var result = _resultListDI.SelectResult("cbo.fngetprocurementdashboarddetails", param);

                resultData = JsonConvert.DeserializeObject<List<ProcurementDashboardDataModel>>(result.Data);

                resultList.Data.TenderPublishedChartData = resultData.GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.DIUList) ? g.DIUId :
                                            !string.IsNullOrEmpty(obj.RIUList) ? g.DIUId : g.RIUId
                                      ).Select(x => new TenderPublishedChart()
                                      {
                                          OrgID = Convert.ToInt32(x.Key),
                                          OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                          PlannedTenderCount = x.Where(p => p.PlanDate != null).Count(),
                                          ActualTenderCount = x.Where(p => p.ActualDate != null).Count(),
                                          TypeOfWorkId = x.FirstOrDefault().TypeOfWorkId,
                                          TypeOfWorkName = x.FirstOrDefault().TypeOfWorkName
                                      }).ToList();

                resultList.Data.TenderPublishedGoodsChartData = resultData.Where(r => r.TypeOfWorkId == 1).GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.DIUList) ? g.DIUId :
                                            !string.IsNullOrEmpty(obj.RIUList) ? g.DIUId : g.RIUId
                                      ).Select(x => new TenderPublishedChart()
                                      {
                                          OrgID = Convert.ToInt32(x.Key),
                                          OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                          PlannedTenderCount = x.Where(p => p.PlanDate != null).Count(),
                                          ActualTenderCount = x.Where(p => p.ActualDate != null).Count(),
                                          TypeOfWorkId = x.FirstOrDefault().TypeOfWorkId,
                                          TypeOfWorkName = x.FirstOrDefault().TypeOfWorkName
                                      }).ToList();

                resultList.Data.TenderPublishedWorksChartData = resultData.Where(r => r.TypeOfWorkId == 2).GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.DIUList) ? g.DIUId :
                                            !string.IsNullOrEmpty(obj.RIUList) ? g.DIUId : g.RIUId
                                      ).Select(x => new TenderPublishedChart()
                                      {
                                          OrgID = Convert.ToInt32(x.Key),
                                          OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                          PlannedTenderCount = x.Where(p => p.PlanDate != null).Count(),
                                          ActualTenderCount = x.Where(p => p.ActualDate != null).Count(),
                                          TypeOfWorkId = x.FirstOrDefault().TypeOfWorkId,
                                          TypeOfWorkName = x.FirstOrDefault().TypeOfWorkName
                                      }).ToList();

                resultList.Data.ProcurementCycleChartData = resultData.GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.DIUList) ? g.DIUId :
                                            !string.IsNullOrEmpty(obj.RIUList) ? g.DIUId :
                                            !string.IsNullOrEmpty(obj.PIUList) ? g.RIUId : g.RIUId
                                        ).Select(x => new ProcurementCycleChart()
                                        {
                                            OrgID = Convert.ToInt32(x.Key),
                                            OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                                            !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU :
                                                                            !string.IsNullOrEmpty(obj.PIUList) ? x.FirstNonDefault()?.RIU
                                                                            : x.FirstNonDefault()?.RIU,
                                            OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                                            !string.IsNullOrEmpty(obj.RIUList) ? "RIU" : "RIU",
                                            UpToTenLakhTenderDays = x.Where(s => s.UpToTenLakhTenderDays != null).Any()
                                                                    ? x.Sum(s => s.UpToTenLakhTenderDays.GetValueOrDefault()) / x.Count(s => s.UpToTenLakhTenderDays != null)
                                                                    : 0,
                                            UpToTenLakhTendersCount = x.Count(s => s.UpToTenLakhTenderDays != null),

                                            TenToSeventyLakhTenderDays = x.Where(s => s.TenToSeventyLakhTenderDays != null).Any()
                                                                    ? x.Sum(s => s.TenToSeventyLakhTenderDays.GetValueOrDefault()) / x.Count(s => s.TenToSeventyLakhTenderDays != null)
                                                                    : 0,
                                            TenToSeventyLakhTendersCount = x.Count(s => s.TenToSeventyLakhTenderDays != null),

                                            AboveSeventyLakhTenderDays = x.Where(s => s.AboveSeventyLakhTenderDays != null).Any()
                                                                    ? x.Sum(s => s.AboveSeventyLakhTenderDays.GetValueOrDefault()) / x.Count(s => s.AboveSeventyLakhTenderDays != null)
                                                                    : 0,
                                            AboveSeventyLakhTendersCount = x.Count(s => s.AboveSeventyLakhTenderDays != null),

                                            ProcurementCycleTenderRangeWiseData = x.Select(s => new ProcurementCycleTenderRangeWiseData()
                                            {
                                                UpToTenLakhTenderExcelData = x.Where(r => r.UpToTenLakhTenderDays != null ).Select(s => new ProcurementCycleExcelModel()
                                                {
                                                    CBOName = s.CBOName,
                                                    PIU = s.PIU,
                                                    RIU = s.RIU,
                                                    DIU = s.DIU,
                                                    TenderName = s.TenderName,
                                                    TenderCost = s.TenderCost,
                                                    PlannedDate = s.PlannedDate,
                                                    ApprovedCost = s.ApprovedCost,
                                                    ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                    PlanBidPublishDateR5 = s.PlanBidPublishDateR5,
                                                    ActualBidPublishDateR5 = s.ActualBidPublishDateR5,
                                                    PlanAwardDateR28 = s.PlanAwardDateR28,
                                                    ActualAwardDateR28 = s.ActualAwardDateR28,
                                                    DelayInDays = s.DelayInDays
                                                }).ToList(),

                                                TenToSeventyLakhTenderExcelData = x.Where(r => r.TenToSeventyLakhTenderDays != null).Select(s => new ProcurementCycleExcelModel()
                                                {
                                                    CBOName = s.CBOName,
                                                    PIU = s.PIU,
                                                    RIU = s.RIU,
                                                    DIU = s.DIU,
                                                    TenderName = s.TenderName,
                                                    TenderCost = s.TenderCost,
                                                    PlannedDate = s.PlannedDate,
                                                    ApprovedCost = s.ApprovedCost,
                                                    ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                    PlanBidPublishDateR5 = s.PlanBidPublishDateR5,
                                                    ActualBidPublishDateR5 = s.ActualBidPublishDateR5,
                                                    PlanAwardDateR28 = s.PlanAwardDateR28,
                                                    ActualAwardDateR28 = s.ActualAwardDateR28,
                                                    DelayInDays = s.DelayInDays
                                                }).ToList(),

                                                AboveSeventyLakhTenderExcelData = x.Where(r => r.AboveSeventyLakhTenderDays != null).Select(s => new ProcurementCycleExcelModel()
                                                {
                                                    CBOName = s.CBOName,
                                                    PIU = s.PIU,
                                                    RIU = s.RIU,
                                                    DIU = s.DIU,
                                                    TenderName = s.TenderName,
                                                    TenderCost = s.TenderCost,
                                                    PlannedDate = s.PlannedDate,
                                                    ApprovedCost = s.ApprovedCost,
                                                    ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                    PlanBidPublishDateR5 = s.PlanBidPublishDateR5,
                                                    ActualBidPublishDateR5 = s.ActualBidPublishDateR5,
                                                    PlanAwardDateR28 = s.PlanAwardDateR28,
                                                    ActualAwardDateR28 = s.ActualAwardDateR28,
                                                    DelayInDays = s.DelayInDays
                                                }).ToList()


                                            }).FirstOrDefault()
                                        }).ToList();


                resultList.Data.ProcurementCycleTenderWiseChartData = resultData.GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.CBOUserIds) ? g.TenderId : g.TenderId
                                        ).Select(x => new ProcurementCycleTenderWiseChart()
                                        {
                                            OrgID = Convert.ToInt32(x.FirstOrDefault().DIUId),
                                            OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                                            !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU :
                                                                            !string.IsNullOrEmpty(obj.PIUList) ? x.FirstNonDefault()?.RIU
                                                                            : x.FirstNonDefault()?.RIU,
                                            OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                                            !string.IsNullOrEmpty(obj.RIUList) ? "RIU" : "RIU",
                                            TenderId = x.Key,
                                            TenderName = x.FirstOrDefault().TenderName,
                                            UpToTenLakhTenderDays = x.Where(s => s.UpToTenLakhTenderDays != null).Any()
                                                                    ? x.Sum(s => s.UpToTenLakhTenderDays.GetValueOrDefault()) / x.Count(s => s.UpToTenLakhTenderDays != null)
                                                                    : 0,
                                            UpToTenLakhTendersCount = x.Count(s => s.UpToTenLakhTenderDays != null),

                                            TenToSeventyLakhTenderDays = x.Where(s => s.TenToSeventyLakhTenderDays != null).Any()
                                                                    ? x.Sum(s => s.TenToSeventyLakhTenderDays.GetValueOrDefault()) / x.Count(s => s.TenToSeventyLakhTenderDays != null)
                                                                    : 0,
                                            TenToSeventyLakhTendersCount = x.Count(s => s.TenToSeventyLakhTenderDays != null),

                                            AboveSeventyLakhTenderDays = x.Where(s => s.AboveSeventyLakhTenderDays != null).Any()
                                                                    ? x.Sum(s => s.AboveSeventyLakhTenderDays.GetValueOrDefault()) / x.Count(s => s.AboveSeventyLakhTenderDays != null)
                                                                    : 0,
                                            AboveSeventyLakhTendersCount = x.Count(s => s.AboveSeventyLakhTenderDays != null),

                                            ProcurementCycleTenderRangeWiseData = x.Select(s => new ProcurementCycleTenderRangeWiseData()
                                            {
                                                UpToTenLakhTenderExcelData = x.Where(r => r.UpToTenLakhTenderDays != null).Select(s => new ProcurementCycleExcelModel()
                                                {
                                                    CBOName = s.CBOName,
                                                    PIU = s.PIU,
                                                    RIU = s.RIU,
                                                    DIU = s.DIU,
                                                    TenderName = s.TenderName,
                                                    TenderCost = s.TenderCost,
                                                    PlannedDate = s.PlannedDate,
                                                    ApprovedCost = s.ApprovedCost,
                                                    ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                    PlanBidPublishDateR5 = s.PlanBidPublishDateR5,
                                                    ActualBidPublishDateR5 = s.ActualBidPublishDateR5,
                                                    PlanAwardDateR28 = s.PlanAwardDateR28,
                                                    ActualAwardDateR28 = s.ActualAwardDateR28,
                                                    DelayInDays = s.DelayInDays
                                                }).ToList(),

                                                TenToSeventyLakhTenderExcelData = x.Where(r => r.TenToSeventyLakhTenderDays != null).Select(s => new ProcurementCycleExcelModel()
                                                {
                                                    CBOName = s.CBOName,
                                                    PIU = s.PIU,
                                                    RIU = s.RIU,
                                                    DIU = s.DIU,
                                                    TenderName = s.TenderName,
                                                    TenderCost = s.TenderCost,
                                                    PlannedDate = s.PlannedDate,
                                                    ApprovedCost = s.ApprovedCost,
                                                    ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                    PlanBidPublishDateR5 = s.PlanBidPublishDateR5,
                                                    ActualBidPublishDateR5 = s.ActualBidPublishDateR5,
                                                    PlanAwardDateR28 = s.PlanAwardDateR28,
                                                    ActualAwardDateR28 = s.ActualAwardDateR28,
                                                    DelayInDays = s.DelayInDays
                                                }).ToList(),

                                                AboveSeventyLakhTenderExcelData = x.Where(r => r.AboveSeventyLakhTenderDays != null).Select(s => new ProcurementCycleExcelModel()
                                                {
                                                    CBOName = s.CBOName,
                                                    PIU = s.PIU,
                                                    RIU = s.RIU,
                                                    DIU = s.DIU,
                                                    TenderName = s.TenderName,
                                                    TenderCost = s.TenderCost,
                                                    PlannedDate = s.PlannedDate,
                                                    ApprovedCost = s.ApprovedCost,
                                                    ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                    PlanBidPublishDateR5 = s.PlanBidPublishDateR5,
                                                    ActualBidPublishDateR5 = s.ActualBidPublishDateR5,
                                                    PlanAwardDateR28 = s.PlanAwardDateR28,
                                                    ActualAwardDateR28 = s.ActualAwardDateR28,
                                                    DelayInDays = s.DelayInDays
                                                }).ToList()


                                            }).FirstOrDefault()

                                        }).ToList();

                resultList.Data.TenderResponseChartData = resultData.GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.DIUList) ? g.DIUId :
                                            !string.IsNullOrEmpty(obj.RIUList) ? g.DIUId : g.RIUId
                                      ).Select(x => new TenderResponseChart()
                                      {
                                          OrgID = Convert.ToInt32(x.Key),
                                          OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                          TendersReceived = x.Sum(p => p.TendersReceived),
                                          TendersReceivedTenderCounts = x.Count(p => p.TendersReceived != null),
                                          QualifiedBidders = x.Sum(p => p.QualifiedBidders),
                                          QualifiedBiddersTenderCounts = x.Count(p => p.QualifiedBidders != null),

                                          TenderResponseWiseData = x.Select(s=> new TenderResponseWiseData()
                                          {
                                              TendersReceivedExcelData = x.Where(r => r.TendersReceived != null).Select(s => new TenderResponseExcelModel()
                                              {
                                                  CBOName = s.CBOName,
                                                  PIU = s.PIU,
                                                  RIU = s.RIU,
                                                  DIU = s.DIU,
                                                  TenderName = s.TenderName,
                                                  TenderCost = s.TenderCost,
                                                  PlannedDate = s.PlannedDate,
                                                  ApprovedCost = s.ApprovedCost,
                                                  ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                  ParticipatedBidderCountR13 = s.ParticipatedBidderCountR13,
                                                  QualifiedBidderCountR16 = s.QualifiedBidderCountR16,
                                                  ActualAwardDateR28 = s.ActualAwardDateR28
                                              }).ToList(),

                                              QualifiedBiddersExcelData = x.Where(r => r.QualifiedBidders != null).Select(s => new TenderResponseExcelModel()
                                              {
                                                  CBOName = s.CBOName,
                                                  PIU = s.PIU,
                                                  RIU = s.RIU,
                                                  DIU = s.DIU,
                                                  TenderName = s.TenderName,
                                                  TenderCost = s.TenderCost,
                                                  PlannedDate = s.PlannedDate,
                                                  ApprovedCost = s.ApprovedCost,
                                                  ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                  ParticipatedBidderCountR13 = s.ParticipatedBidderCountR13,
                                                  QualifiedBidderCountR16 = s.QualifiedBidderCountR16,
                                                  ActualAwardDateR28 = s.ActualAwardDateR28
                                              }).ToList()
                                          }).FirstOrDefault()

                                      }).ToList();

                resultList.Data.TenderResponseTenderWiseChartData = resultData.GroupBy(g =>
                                               !string.IsNullOrEmpty(obj.CBOUserIds) ? g.TenderId : g.TenderId
                                          ).Select(x => new TenderResponseTenderWiseChart()
                                          {
                                              OrgID = Convert.ToInt32(x.FirstOrDefault().DIUId),
                                              OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                        !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                              OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                        !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                              TenderId = x.Key,
                                              TenderName = x.FirstOrDefault().TenderName,
                                              TendersReceived = x.Sum(p => p.TendersReceived),
                                              TendersReceivedTenderCounts = x.Count(p => p.TendersReceived != null),
                                              QualifiedBidders = x.Sum(p => p.QualifiedBidders),
                                              QualifiedBiddersTenderCounts = x.Count(p => p.QualifiedBidders != null),
                                              TenderResponseWiseData = x.Select(s => new TenderResponseWiseData()
                                              {
                                                  TendersReceivedExcelData = x.Where(r => r.TendersReceived != null).Select(s => new TenderResponseExcelModel()
                                                  {
                                                      CBOName = s.CBOName,
                                                      PIU = s.PIU,
                                                      RIU = s.RIU,
                                                      DIU = s.DIU,
                                                      TenderName = s.TenderName,
                                                      TenderCost = s.TenderCost,
                                                      PlannedDate = s.PlannedDate,
                                                      ApprovedCost = s.ApprovedCost,
                                                      ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                      ParticipatedBidderCountR13 = s.ParticipatedBidderCountR13,
                                                      QualifiedBidderCountR16 = s.QualifiedBidderCountR16,
                                                      ActualAwardDateR28 = s.ActualAwardDateR28
                                                  }).ToList(),

                                                  QualifiedBiddersExcelData = x.Where(r => r.QualifiedBidders != null).Select(s => new TenderResponseExcelModel()
                                                  {
                                                      CBOName = s.CBOName,
                                                      PIU = s.PIU,
                                                      RIU = s.RIU,
                                                      DIU = s.DIU,
                                                      TenderName = s.TenderName,
                                                      TenderCost = s.TenderCost,
                                                      PlannedDate = s.PlannedDate,
                                                      ApprovedCost = s.ApprovedCost,
                                                      ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                                      ParticipatedBidderCountR13 = s.ParticipatedBidderCountR13,
                                                      QualifiedBidderCountR16 = s.QualifiedBidderCountR16,
                                                      ActualAwardDateR28 = s.ActualAwardDateR28
                                                  }).ToList()
                                              }).FirstOrDefault()

                                          }).ToList();

                resultList.Data.CostComplianceChartData = resultData.GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.DIUList) ? g.DIUId :
                                            !string.IsNullOrEmpty(obj.RIUList) ? g.DIUId : g.RIUId
                                      ).Select(x => new CostComplianceChart()
                                      {
                                          OrgID = Convert.ToInt32(x.Key),
                                          OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                          CostCompliancePercentage = Math.Round(
                                                   x.Where(r => r.CostCompliancePercentage != null)
                                                    .Select(r => Convert.ToDecimal(r.CostCompliancePercentage))
                                                    .DefaultIfEmpty(0)
                                                     .Average(), 4),
                                          CostComplianceExcelData = x.Select(s => new CostComplianceExcelModel()
                                          {
                                              CBOName = s.CBOName,
                                              PIU = s.PIU,
                                              RIU = s.RIU,
                                              DIU = s.DIU,
                                              TenderName = s.TenderName,
                                              TenderCost = s.TenderCost,
                                              ApprovedCost = s.ApprovedCost,
                                              ProposedCost = s.EstimatedCost,
                                              ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                              CostCompliancePercentage = s.CostCompliancePercentage,
                                              ActualAwardDateR28 = s.ActualAwardDateR28,
                                              TypeOfWorkName = s.TypeOfWorkName,
                                              NameOfBidderR22 = s.NameOfBidderR22,
                                              Components = s.Components
                                          }).ToList()
                                      }).ToList();

                resultList.Data.CostComplianceTenderWiseChartData = resultData.GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.CBOUserIds) ? g.TenderId : g.TenderId
                                      ).Select(x => new CostComplianceTenderWiseChart()
                                      {
                                          OrgID = Convert.ToInt32(x.FirstOrDefault().DIUId),
                                          OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                          TenderId = x.Key,
                                          TenderName = x.FirstOrDefault().TenderName,
                                          CostCompliancePercentage = Math.Round(
                                                   x.Where(r => r.CostCompliancePercentage != null)
                                                    .Select(r => Convert.ToDecimal(r.CostCompliancePercentage))
                                                    .DefaultIfEmpty(0)
                                                    .Average(), 4),
                                          CostComplianceExcelData = x.Select(s => new CostComplianceExcelModel()
                                          {
                                              CBOName = s.CBOName,
                                              PIU = s.PIU,
                                              RIU = s.RIU,
                                              DIU = s.DIU,
                                              TenderName = s.TenderName,
                                              TenderCost = s.TenderCost,
                                              ApprovedCost = s.ApprovedCost,
                                              ProposedCost = s.EstimatedCost,
                                              ApproveCostWithGSTR27 = s.ApproveCostWithGSTR27,
                                              CostCompliancePercentage = s.CostCompliancePercentage
                                          }).ToList()
                                      }).ToList();

                resultList.Data.TimeComplianceChartData = resultData.GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.DIUList) ? g.DIUId :
                                            !string.IsNullOrEmpty(obj.RIUList) ? g.DIUId : g.RIUId
                                      ).Select(x => new TimeComplianceChart()
                                      {
                                          OrgID = Convert.ToInt32(x.Key),
                                          OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                    !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                          WorkCompletionPlannedDateCount = x.Count(r => r.WorkCompletionPlannedDate != null),
                                          WorkCompletionActualDateCount = x.Count(r => r.WorkCompletionActualDate != null),

                                          TimeCompliancePlannedActualData = x.Select(s => new TimeCompliancePlannedActualData()
                                          {
                                              TimeCompliancePlannedExcelData = x.Where(r => r.WorkCompletionPlannedDate != null).Select(s => new TimeComplianceExcelModel()
                                              {
                                                  CBOName = s.CBOName,
                                                  PIU = s.PIU,
                                                  RIU = s.RIU,
                                                  DIU = s.DIU,
                                                  TenderName = s.TenderName,
                                                  TenderCost = s.TenderCost,
                                                  ApprovedCost = s.ApprovedCost,
                                                  ProposedCost = s.EstimatedCost,
                                                  WorkCompletionPlannedDate = s.WorkCompletionPlannedDate,
                                                  WorkCompletionActualDate = s.WorkCompletionActualDate
                                              }).ToList(),

                                              TimeComplianceActualExcelData = x.Where(r => r.WorkCompletionActualDate != null).Select(s => new TimeComplianceExcelModel()
                                              {
                                                  CBOName = s.CBOName,
                                                  PIU = s.PIU,
                                                  RIU = s.RIU,
                                                  DIU = s.DIU,
                                                  TenderName = s.TenderName,
                                                  TenderCost = s.TenderCost,
                                                  ApprovedCost = s.ApprovedCost,
                                                  ProposedCost = s.EstimatedCost,
                                                  WorkCompletionPlannedDate = s.WorkCompletionPlannedDate,
                                                  WorkCompletionActualDate = s.WorkCompletionActualDate
                                              }).ToList()
                                          }).FirstOrDefault()
                                      }).ToList();

                resultList.Data.TimeComplianceTenderWiseChartData = resultData.GroupBy(g =>
                                           !string.IsNullOrEmpty(obj.CBOUserIds) ? g.TenderId : g.TenderId
                                     ).Select(x => new TimeComplianceTenderWiseChart()
                                     {
                                         OrgID = Convert.ToInt32(x.Key),
                                         OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                   !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                         OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                   !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                         TenderId = x.Key,
                                         TenderName = x.FirstOrDefault().TenderName,
                                         WorkCompletionPlannedDate = x.FirstOrDefault().WorkCompletionPlannedDate,
                                         WorkCompletionActualDate = x.FirstOrDefault().WorkCompletionActualDate,

                                         TimeCompliancePlannedActualData = x.Select(s => new TimeCompliancePlannedActualData()
                                         {
                                             TimeCompliancePlannedExcelData = x.Where(r => r.WorkCompletionPlannedDate != null).Select(s => new TimeComplianceExcelModel()
                                             {
                                                 CBOName = s.CBOName,
                                                 PIU = s.PIU,
                                                 RIU = s.RIU,
                                                 DIU = s.DIU,
                                                 TenderName = s.TenderName,
                                                 TenderCost = s.TenderCost,
                                                 ApprovedCost = s.ApprovedCost,
                                                 ProposedCost = s.EstimatedCost,
                                                 WorkCompletionPlannedDate = s.WorkCompletionPlannedDate,
                                                 WorkCompletionActualDate = s.WorkCompletionActualDate
                                             }).ToList(),

                                             TimeComplianceActualExcelData = x.Where(r => r.WorkCompletionActualDate != null).Select(s => new TimeComplianceExcelModel()
                                             {
                                                 CBOName = s.CBOName,
                                                 PIU = s.PIU,
                                                 RIU = s.RIU,
                                                 DIU = s.DIU,
                                                 TenderName = s.TenderName,
                                                 TenderCost = s.TenderCost,
                                                 ApprovedCost = s.ApprovedCost,
                                                 ProposedCost = s.EstimatedCost,
                                                 WorkCompletionPlannedDate = s.WorkCompletionPlannedDate,
                                                 WorkCompletionActualDate = s.WorkCompletionActualDate
                                             }).ToList()
                                         }).FirstOrDefault()

                                     }).ToList();

                resultList.IsSuccess = true;
                return resultList;

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<CBOAuditDashboardChartsModel> GetCBOAuditDashboardDetails(CBOAuditDashboardParamsModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultData = new List<CBOAuditDataModel>();

            var resultList = new Result<CBOAuditDashboardChartsModel>
            {
                Data = new CBOAuditDashboardChartsModel() // Initialize the Data property
            };
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));

                if (!string.IsNullOrEmpty(obj.RIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIUList));
                if (!string.IsNullOrEmpty(obj.DIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIUList));
                if (!string.IsNullOrEmpty(obj.PIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIUList));

                var result = _resultListDI.SelectResult("cbo.fngetcboauditdashboarddetails", param);

                resultData = JsonConvert.DeserializeObject<List<CBOAuditDataModel>>(result.Data);

                var approvedCBO = resultData.Count(x => x.IsProposalSanctionApproved == 1 && x.UniqueCbo == 1);
                var tranche2ReleaseCBO = resultData.Count(x => x.IsTanche2Approved == 1 && x.UniqueCbo == 1);
                var Tranche2ReleaseCBOExcelData = resultData.Where(x => x.IsTanche2Approved == 1 && x.UniqueCbo == 1)
                                    .Select(s => new ApprovedCBOExcelDataModel()
                                    {
                                        CBOName = s.CboName,
                                        CBONumber = s.CboCode,
                                        PIU = s.PIU,
                                        RIU = s.RIU,
                                        DIU = s.DIU,
                                        ApprovedCost = s.ApprovedCost,
                                        Tranche1Date = s.Tranche1Date,
                                        Tranche2Date = s.Tranche2Date
                                    }).ToList();
                var approvedCBOExcelData = resultData.Where(x => x.IsProposalSanctionApproved == 1 && x.UniqueCbo == 1)
                                    .Select(s => new ApprovedCBOExcelDataModel()
                                    {
                                        CBOName = s.CboName,
                                        CBONumber = s.CboCode,
                                        PIU = s.PIU,
                                        RIU = s.RIU,
                                        DIU = s.DIU,
                                        ApprovedCost = s.ApprovedCost,
                                        Tranche1Date = s.Tranche1Date,
                                        Tranche2Date = s.Tranche2Date
                                    }).ToList();
                var auditPreparationCompletedCBOExcelData = resultData.Where(x => x.CboFormId == 11 && x.StatusId == 6 && x.IsTanche2Approved == 1)
                                    .DistinctBy(x => x.CboCode)
                                    .Select(s => new AuditPreparationCompletedCBOExcelDataModel()
                                    {
                                        CBOName = s.CboName,
                                        CBONumber = s.CboCode,
                                        PIU = s.PIU,
                                        RIU = s.RIU,
                                        DIU = s.DIU,
                                        ApprovedCost = s.ApprovedCost,
                                        Tranche2Date = s.Tranche2Date,
                                        AuditPreparationApprovedDate = s.AuditFormApprovedDate
                                    }).ToList();
                var auditCompletedCBOExcelData = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 12 && x.StatusId == 6)
                                    .DistinctBy(x => x.CboCode)
                                    .Select(s => new AuditOneCompletedCBOExcelDataModel()
                                    {
                                        CBOName = s.CboName,
                                        CBONumber = s.CboCode,
                                        PIU = s.PIU,
                                        RIU = s.RIU,
                                        DIU = s.DIU,
                                        ApprovedCost = s.ApprovedCost,
                                        Tranche2Date = s.Tranche2Date,
                                        AuditPreparationApprovedDate = resultData.Where(a => a.CboCode == s.CboCode && a.CboFormId == 11)
                                                                                                            .DistinctBy(r => r.CboCode)
                                                                                                            .FirstOrDefault().AuditFormApprovedDate,
                                        AuditOneApprovedDate = s.AuditFormApprovedDate,

                                    }).ToList();

                resultList.Data.CBOCountDetails = resultData.Select(r => new CBOCountDetailsModel()
                {
                    ApprovedCBO = approvedCBO,
                    Tranche2ReleaseCBO = tranche2ReleaseCBO,
                    AuditPreparationCompletedCBO = resultData.Where(x => x.CboFormId == 11 && x.StatusId == 6 && x.IsTanche2Approved == 1).DistinctBy(c => c.CboCode).Count(),
                    AuditCompletedCBO = resultData.Where(x => x.CboFormId == 12 && x.StatusId == 6).DistinctBy(x => x.CboCode).Count(),
                    ApprovedCBOExcelData = approvedCBOExcelData,
                    Tranche2ReleaseCBOExcelData = Tranche2ReleaseCBOExcelData,
                    AuditPreparationCompletedCBOExcelData = auditPreparationCompletedCBOExcelData,
                    AuditCompletedCBOExcelData = auditCompletedCBOExcelData
                }).FirstOrDefault();

                var auditPreparationCompleted = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 11 && x.StatusId == 6).DistinctBy(x => x.CboCode).Count();
                var auditPreparationInitiated = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 11 && x.StatusId != 6).DistinctBy(x => x.CboCode).Count();
                var auditPreparationPending  = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == null && x.UniqueCbo == 1).DistinctBy(x => x.CboCode).Count();
                //var auditPreparationPending  = resultData.Count(x => x.IsTanche2Approved == 1) - (auditPreparationCompleted + auditPreparationInitiated);
                var auditPreparationInitiatedCBOExcelData = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 11 && x.StatusId != 6)
                                    .DistinctBy(x => x.CboCode)
                                    .Select(s => new AuditPreparationPendingCBOExcelDataModel()
                                    {
                                        CBOName = s.CboName,
                                        CBONumber = s.CboCode,
                                        PIU = s.PIU,
                                        RIU = s.RIU,
                                        DIU = s.DIU,
                                        ApprovedCost = s.ApprovedCost,
                                        Tranche2Date = s.Tranche2Date,
                                        PendingAt = s.AssignedToUser
                                    }).ToList();
                var auditPreparationPendingCBOExcelData = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == null && x.UniqueCbo == 1)
                                    .DistinctBy(x => x.CboCode)
                                    .Select(s => new AuditPreparationPendingCBOExcelDataModel()
                                    {
                                        CBOName = s.CboName,
                                        CBONumber = s.CboCode,
                                        PIU = s.PIU,
                                        RIU = s.RIU,
                                        DIU = s.DIU,
                                        ApprovedCost = s.ApprovedCost,
                                        Tranche2Date = s.Tranche2Date,
                                        PendingAt = s.AssignedToUser
                                    }).ToList();

                resultList.Data.AuditPreparationChartData = resultData.Select(x => new AuditPreparationChartData()
                {
                    AuditPreparationCompletedCBO = auditPreparationCompleted,
                    AuditPreparationPendingCBO = auditPreparationPending,
                    AuditPreparationInitiatedCBO = auditPreparationInitiated,
                    AuditPreparationCompletedCBOExcelData = auditPreparationCompletedCBOExcelData,
                    AuditPreparationInitiatedCBOExcelData = auditPreparationInitiatedCBOExcelData,
                    AuditPreparationPendingCBOExcelData = auditPreparationPendingCBOExcelData
                }).FirstNonDefault();

                var auditOneCompleted = resultData.Where(x => x.CboFormId == 12 && x.StatusId == 6).DistinctBy(x => x.CboCode).Count();
                var auditOneInitiated = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 12 && x.StatusId != 6).DistinctBy(x => x.CboCode).Count();
                var auditOnePending = resultData.Count(x => x.IsTanche2Approved == 1 && x.CboFormId == 11 && x.StatusId == 6 && x.UniqueCbo == 1
                                                            && resultData.Where(r => r.CboCode == x.CboCode && r.CboFormId == 12)
                                                            .DistinctBy(x => x.CboCode).Count() == 0);
                //var auditOnePending = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 11
                //                                                         && x.StatusId == 6
                //                                                         && resultData.Count(r => r.CboCode == x.CboCode) < 2)
                //var auditOnePending = resultData.Count(x => x.IsTanche2Approved == 1 && x.CboFormId == 11 && x.StatusId == 6) - (auditOneCompleted + auditOneInitiated);
                var auditOneCompletedCBOExcelData = resultData.Where(x => x.CboFormId == 12 && x.StatusId == 6)
                                    .DistinctBy(x => x.CboCode)
                                    .Select(s => new AuditOneCompletedCBOExcelDataModel()
                                    {
                                        CBOName = s.CboName,
                                        CBONumber = s.CboCode,
                                        PIU = s.PIU,
                                        RIU = s.RIU,
                                        DIU = s.DIU,
                                        ApprovedCost = s.ApprovedCost,
                                        Tranche2Date = s.Tranche2Date,
                                        AuditPreparationApprovedDate = resultData.Where(a => a.CboCode == s.CboCode && a.CboFormId == 11)
                                                                                                            .DistinctBy(r => r.CboCode)
                                                                                                            .FirstOrDefault().AuditFormApprovedDate,
                                        AuditOneApprovedDate = s.AuditFormApprovedDate,

                                    }).ToList();
                var auditOneInitiatedCBOExcelData = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 12 && x.StatusId != 6)
                                    .DistinctBy(x => x.CboCode)
                                   .Select(s => new AuditOnePendingCBOExcelDataModel()
                                   {
                                       CBOName = s.CboName,
                                       CBONumber = s.CboCode,
                                       PIU = s.PIU,
                                       RIU = s.RIU,
                                       DIU = s.DIU,
                                       ApprovedCost = s.ApprovedCost,
                                       Tranche2Date = s.Tranche2Date,
                                       PendingAt = s.AssignedToUser,
                                       AuditPreparationApprovedDate = s.AuditFormApprovedDate
                                   }).ToList();
                //var auditOnePendingCBOExcelData = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 11
                //                                                         && x.StatusId == 6
                //                                                         && resultData.Count(r => r.CboCode == x.CboCode) < 2)
                var auditOnePendingCBOExcelData = resultData.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 11 && x.UniqueCbo == 1
                                                                         && x.StatusId == 6
                                                                         && resultData.Where(r => r.CboCode == x.CboCode && r.CboFormId == 12).DistinctBy(x => x.CboCode).Count() == 0)
                                    .Select(s => new AuditOnePendingCBOExcelDataModel()
                                    {
                                        CBOName = s.CboName,
                                        CBONumber = s.CboCode,
                                        PIU = s.PIU,
                                        RIU = s.RIU,
                                        DIU = s.DIU,
                                        ApprovedCost = s.ApprovedCost,
                                        Tranche2Date = s.Tranche2Date,
                                        PendingAt = s.AssignedToUser,
                                        AuditPreparationApprovedDate = s.AuditFormApprovedDate
                                    }).ToList();

                resultList.Data.AuditOneChartData = resultData.Select(x => new AuditOneChartData()
                {
                    AuditOneCompletedCBO = auditOneCompleted,
                    AuditOnePendingCBO = auditOnePending,
                    AuditOneInitiatedCBO = auditOneInitiated,
                    AuditOneCompletedCBOExcelData = auditOneCompletedCBOExcelData,
                    AuditOneInitiatedCBOExcelData = auditOneInitiatedCBOExcelData,
                    AuditOnePendingCBOExcelData = auditOnePendingCBOExcelData,

                }).FirstNonDefault();

                resultList.Data.CBOAuditChartData = resultData.GroupBy(g =>
                                                !string.IsNullOrEmpty(obj.DIUList) ? g.DIUId :
                                                !string.IsNullOrEmpty(obj.RIUList) ? g.DIUId : g.RIUId
                                            ).Select(x => new CBOAuditChartData()
                                            {
                                                OrgID = Convert.ToInt32(x.Key),
                                                OrgName = !string.IsNullOrEmpty(obj.DIUList) ? x.FirstNonDefault()?.DIU :
                                                          !string.IsNullOrEmpty(obj.RIUList) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                                OrgType = !string.IsNullOrEmpty(obj.DIUList) ? "DIU" :
                                                          !string.IsNullOrEmpty(obj.RIUList) ? "DIU" : "RIU",
                                                ApprovedCBO = x.Count(x => x.IsProposalSanctionApproved == 1 && x.UniqueCbo == 1),
                                                Tranche2ReleaseCBO = x.Count(x => x.IsTanche2Approved == 1 && x.UniqueCbo == 1),
                                                AuditPreparationCompletedCBO = x.Where(a => a.IsTanche2Approved == 1 && a.CboFormId == 11 && a.StatusId == 6).DistinctBy(b => b.CboCode).Count(),
                                                AuditOneCompletedCBO = x.Where(x => x.CboFormId == 12 && x.StatusId == 6).DistinctBy(x => x.CboCode).Count(),
                                                AuditPreparationPendingCBO = x.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == null && x.UniqueCbo == 1).DistinctBy(x => x.CboCode).Count(),
                                                AuditOnePendingCBO = x.Count(x => x.IsTanche2Approved == 1 && x.CboFormId == 11 && x.UniqueCbo == 1
                                                                         && x.StatusId == 6
                                                                         && resultData.Where(r => r.CboCode == x.CboCode && r.CboFormId == 12).DistinctBy(x => x.CboCode).Count() == 0),
                                                AuditPreparationInitiatedCBO = x.Where(a => a.IsTanche2Approved == 1 && a.CboFormId == 11 && a.StatusId != 6).DistinctBy(a => a.CboCode).Count(),
                                                AuditOneInitiatedCBO = x.Where(a => a.IsTanche2Approved == 1 && a.CboFormId == 12 && a.StatusId != 6).DistinctBy(a => a.CboCode).Count(),
                                                ApprovedCBOExcelData = x.Where(x => x.IsProposalSanctionApproved == 1 && x.UniqueCbo == 1)
                                                                       .Select(s => new ApprovedCBOExcelDataModel()
                                                                       {
                                                                           CBOName = s.CboName,
                                                                           CBONumber = s.CboCode,
                                                                           PIU = s.PIU,
                                                                           RIU = s.RIU,
                                                                           DIU = s.DIU,
                                                                           ApprovedCost = s.ApprovedCost,
                                                                           Tranche1Date = s.Tranche1Date,
                                                                           Tranche2Date = s.Tranche2Date
                                                                       }).ToList(),
                                                Tranche2ReleaseCBOExcelData = x.Where(x => x.IsTanche2Approved == 1 && x.UniqueCbo == 1)
                                                                        .Select(s => new ApprovedCBOExcelDataModel()
                                                                        {
                                                                            CBOName = s.CboName,
                                                                            CBONumber = s.CboCode,
                                                                            PIU = s.PIU,
                                                                            RIU = s.RIU,
                                                                            DIU = s.DIU,
                                                                            ApprovedCost = s.ApprovedCost,
                                                                            Tranche1Date = s.Tranche1Date,
                                                                            Tranche2Date = s.Tranche2Date
                                                                        }).ToList(),
                                                AuditPreparationCompletedCBOExcelData = x.Where(x => x.CboFormId == 11 && x.StatusId == 6)
                                                                        .DistinctBy(b => b.CboCode)
                                                                        .Select(s => new AuditPreparationCompletedCBOExcelDataModel()
                                                                        {
                                                                            CBOName = s.CboName,
                                                                            CBONumber = s.CboCode,
                                                                            PIU = s.PIU,
                                                                            RIU = s.RIU,
                                                                            DIU = s.DIU,
                                                                            ApprovedCost = s.ApprovedCost,
                                                                            Tranche2Date = s.Tranche2Date,
                                                                            AuditPreparationApprovedDate = s.AuditFormApprovedDate
                                                                        }).ToList(),
                                                
                                                AuditCompletedCBOExcelData = x.Where(x => x.IsProposalSanctionApproved == 1 && x.CboFormId == 12 && x.StatusId == 6)
                                                                        .DistinctBy(b => b.CboCode)
                                                                        .Select(s => new AuditOneCompletedCBOExcelDataModel()
                                                                        {
                                                                            CBOName = s.CboName,
                                                                            CBONumber = s.CboCode,
                                                                            PIU = s.PIU,
                                                                            RIU = s.RIU,
                                                                            DIU = s.DIU,
                                                                            ApprovedCost = s.ApprovedCost,
                                                                            Tranche2Date = s.Tranche2Date,
                                                                            AuditPreparationApprovedDate = x.Where(a => a.CboCode == s.CboCode && a.CboFormId == 11)
                                                                                                            .DistinctBy(r => r.CboCode)
                                                                                                            .FirstOrDefault().AuditFormApprovedDate,
                                                                            AuditOneApprovedDate = s.AuditFormApprovedDate,
                                                                        }).ToList(),

                                                AuditPreparationPendingCBOExcelData = x.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == null && x.UniqueCbo == 1)
                                                                        .DistinctBy(x => x.CboCode)
                                                                        .Select(s => new AuditPreparationPendingCBOExcelDataModel()
                                                                        {
                                                                            CBOName = s.CboName,
                                                                            CBONumber = s.CboCode,
                                                                            PIU = s.PIU,
                                                                            RIU = s.RIU,
                                                                            DIU = s.DIU,
                                                                            ApprovedCost = s.ApprovedCost,
                                                                            Tranche2Date = s.Tranche2Date,
                                                                            PendingAt = s.AssignedToUser
                                                                        }).ToList(),

                                                AuditPendingCBOExcelData = x.Where(a => a.IsTanche2Approved == 1 && a.CboFormId == 11 && a.UniqueCbo == 1
                                                                         && a.StatusId == 6 && x.Where(r => r.CboCode == a.CboCode && r.CboFormId == 12)
                                                                        .DistinctBy(a => a.CboCode).Count() == 0)
                                                                        .Select(s => new AuditOnePendingCBOExcelDataModel()
                                                                        {
                                                                            CBOName = s.CboName,
                                                                            CBONumber = s.CboCode,
                                                                            PIU = s.PIU,
                                                                            RIU = s.RIU,
                                                                            DIU = s.DIU,
                                                                            ApprovedCost = s.ApprovedCost,
                                                                            Tranche2Date = s.Tranche2Date,
                                                                            PendingAt = s.AssignedToUser,
                                                                            AuditPreparationApprovedDate = s.AuditFormApprovedDate
                                                                        }).ToList(),

                                                AuditPreparationInitiatedCBOExcelData = x.Where(x => x.IsTanche2Approved == 1 && x.CboFormId == 11 && x.StatusId != 6)
                                                                        .DistinctBy(x => x.CboCode)
                                                                        .Select(s => new AuditPreparationPendingCBOExcelDataModel()
                                                                        {
                                                                            CBOName = s.CboName,
                                                                            CBONumber = s.CboCode,
                                                                            PIU = s.PIU,
                                                                            RIU = s.RIU,
                                                                            DIU = s.DIU,
                                                                            ApprovedCost = s.ApprovedCost,
                                                                            Tranche2Date = s.Tranche2Date,
                                                                            PendingAt = s.AssignedToUser
                                                                        }).ToList(),

                                                AuditOneInitiatedCBOExcelData = x.Where(a => a.IsTanche2Approved == 1 && a.CboFormId == 12 && a.StatusId != 6)
                                                                        .Select(s => new AuditOnePendingCBOExcelDataModel()
                                                                        {
                                                                            CBOName = s.CboName,
                                                                            CBONumber = s.CboCode,
                                                                            PIU = s.PIU,
                                                                            RIU = s.RIU,
                                                                            DIU = s.DIU,
                                                                            ApprovedCost = s.ApprovedCost,
                                                                            Tranche2Date = s.Tranche2Date,
                                                                            PendingAt = s.AssignedToUser,
                                                                            AuditPreparationApprovedDate = s.AuditFormApprovedDate
                                                                        }).ToList(),
                                            }).ToList();

                resultList.IsSuccess = true;
                return resultList;

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        public Result<DataTable> GetProcurementDashboardReportAndCounts(ProcurementDashboardParamsModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));

                if (!string.IsNullOrEmpty(obj.RIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIUList));
                if (!string.IsNullOrEmpty(obj.DIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIUList));
                if (!string.IsNullOrEmpty(obj.PIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIUList));
                if (!string.IsNullOrEmpty(obj.typeofwork))
                    param.Add(_baseRepository.PrepareCommand("@p_worktype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.typeofwork));
                if (obj.tenderrange > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderrange", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderrange));
                if (obj.FromDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.FromDate));
                if (obj.ToDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.ToDate));
                if (!string.IsNullOrEmpty(obj.CBOUserIds))
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOUserIds));
                if (!string.IsNullOrEmpty(obj.CBOCodes))
                    param.Add(_baseRepository.PrepareCommand("@p_cbocodes", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOCodes));
                if (!string.IsNullOrEmpty(obj.yearid))
                    param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.yearid));
                if (obj.projecttype > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projecttype));
                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementdashboardreportandcounts", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetCBODetailsForProcurementDashboard(ProcurementDashboardParamsModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));

                if (!string.IsNullOrEmpty(obj.RIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIUList));
                if (!string.IsNullOrEmpty(obj.DIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIUList));
                if (!string.IsNullOrEmpty(obj.PIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIUList));
                if (!string.IsNullOrEmpty(obj.typeofwork))
                    param.Add(_baseRepository.PrepareCommand("@p_worktype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.typeofwork));
                if (obj.tenderrange > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderrange", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderrange));
                if (obj.FromDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.FromDate));
                if (obj.ToDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.ToDate));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetcbodetailsforprocurementdashboard", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetCBODetailsForStorageCapacityDashboard(ProcurementDashboardParamsModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));

                if (!string.IsNullOrEmpty(obj.RIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIUList));
                if (!string.IsNullOrEmpty(obj.DIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIUList));
                if (!string.IsNullOrEmpty(obj.PIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIUList));
                if (!string.IsNullOrEmpty(obj.typeofwork))
                    param.Add(_baseRepository.PrepareCommand("@p_worktype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.typeofwork));
                if (obj.tenderrange > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderrange", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderrange));
                if (obj.FromDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.FromDate));
                if (obj.ToDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.ToDate));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetcbodetailsforstoragecapacitydashboard", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetCBODetailsForStorageCapacityDashboardMobile(ProcurementDashboardParamsModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));

                if (!string.IsNullOrEmpty(obj.RIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIUList));
                if (!string.IsNullOrEmpty(obj.DIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIUList));
                if (!string.IsNullOrEmpty(obj.PIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIUList));
                if (!string.IsNullOrEmpty(obj.typeofwork))
                    param.Add(_baseRepository.PrepareCommand("@p_worktype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.typeofwork));
                if (obj.tenderrange > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderrange", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderrange));
                if (obj.FromDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.FromDate));
                if (obj.ToDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.ToDate));

                resultList = _resultListDI.SelectResult("cbo.fngetcbodetailsforstoragecapacitydashboard", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        public Result<ExpenditureAnalysisDashboardData> GetExpenditureAnalysisDashboardDetails(ExpenditureAnalysisDashboardModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<ExpenditureAnalysisDashboardData>
            {
                Data = new ExpenditureAnalysisDashboardData() // Initialize the Data property
            };
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.diuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));

                var webFormTallyResultList = _resultListDI.SelectResult("cbo.getwebformtallydashboarddetails", param);


                var webFormTallyResultData = JsonConvert.DeserializeObject<List<WebFormTallyChartDataModel>>(webFormTallyResultList.Data);

                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.diuid != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.diuid.ToString()));
                if (obj.riuid != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riuid.ToString()));
                if (obj.piuid != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piuid.ToString()));

                var expenditureResultList = _resultListDI.SelectResult("cbo.fngetexpenditureanalysischartdetails", param1);

                var expenditureResultData = JsonConvert.DeserializeObject<List<ExpenditureAnalysisChartDataModel>>(expenditureResultList.Data);

                resultList.Data.ComponentWiseExpenditureChartData = webFormTallyResultData.Where(x=>x.ComponentName != null).GroupBy(g => g.ComponentName).Select(x => new ComponentWiseExpenditureChartData()
                {
                    ComponentName = x.Key,
                    FinancialAchievementInLacs = x.Sum(s => s.FinancialAchievementInLacs)
                }).ToList();

                resultList.Data.ExpenditureAnalysisChartData = GetExpenditureAnalysisData(expenditureResultData);

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            resultList.IsSuccess = true;
            return resultList;
        }

        public List<ExpenditureSixMonthIntervalData> GetExpenditureAnalysisData(List<ExpenditureAnalysisChartDataModel> data)
        {
            var sixMonthIntervals = new List<ExpenditureSixMonthIntervalData>();
            DateTime baselineDate = new DateTime(2018, 1, 1);

            //var startDate1 = data.Min(d => d.Tranche1Date) ?? DateTime.Now;
            var startDate = data.Select(d => new DateTime?[] { d.Tranche1Date, d.AwardDate, d.EslipWorkStartDate, d.SanctionOrderDate }
                                            .Where(date => date.HasValue && date > baselineDate)
                                            .Min())
                            .Min() ?? DateTime.Now;
            startDate = new DateTime(startDate.Year, (startDate.Month - 1) / 6 * 6 + 1, 1); // Round down to nearest Jan or Jul

            while (startDate <= DateTime.Now)
            {
                var intervalEndDate = startDate.AddMonths(6).AddDays(-1);

                var tranche1Total = data
                    .Where(d => d.Tranche1Date >= startDate && d.Tranche1Date <= intervalEndDate && d.Tranche1Row == 1)
                    .Sum(d => d.Tranche1Amount) ?? 0;

                var awardCostTotal = data
                    .Where(d => d.AwardDate >= startDate && d.AwardDate <= intervalEndDate && d.AwardCostRow == 1)
                    .Sum(d => d.AwardCost) ?? 0;

                var eslipAmountTotal = data
                    .Where(d => d.EslipWorkStartDate >= startDate && d.EslipWorkStartDate <= intervalEndDate && d.EslipRow == 1)
                    .Sum(d => d.TotalEslipAmount) ?? 0;

                var approvalCostTotal = data
                    .Where(d => d.SanctionOrderDate >= startDate && d.SanctionOrderDate <= intervalEndDate && d.ApprovedProjectCostRow == 1)
                    .Sum(d => d.ApprovalCost) ?? 0;

                sixMonthIntervals.Add(new ExpenditureSixMonthIntervalData
                {
                    IntervalStartDate = startDate,
                    IntervalEndDate = intervalEndDate,
                    Tranche1Total = tranche1Total,
                    AwardCostTotal = awardCostTotal,
                    TotalEslipAmountTotal = eslipAmountTotal,
                    ApprovalCostTotal = approvalCostTotal
                });

                startDate = startDate.AddMonths(6);
            }

            return sixMonthIntervals;
        }


        public Result<string> GetInspectionReportDetails(InspectionReportObjectModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if(obj.check != null)
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.cbouserid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
                if (obj.userid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.districtid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                if (obj.inspectionreportobj != null)
                    param.Add(_baseRepository.PrepareCommand("@p_inspectionreportobj", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.inspectionreportobj));

                resultList = _resultListDI.SelectResult("cbo.fninspectionreportcrud", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetDIUWiseInspectionReport(InspectionReportObjectModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if(obj.check != null)
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.cbouserid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
                if (obj.userid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.districtid != null && obj.districtid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                if (obj.riuid != null && obj.riuid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.piuid != null && obj.piuid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                if (obj.role != null)
                    param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));

                resultList = _resultListDI.SelectResult("cbo.fngetdiuwiseinspectionreport", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public async Task<Result<StorageCapacityDashboardData>> GeStorageCapacityDashboardData(StorageCapacityParamsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();

            var result = new Result<string>();
            //var resultList = new Result<List<StorageCapacityDetailsModel>>();
            var resultList = new Result<StorageCapacityDashboardData>()
            {
                Data = new StorageCapacityDashboardData()
            };

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (obj.PIU != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIU));
                if (obj.RIU != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIU));
                if (obj.DIU != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIU));
                if (obj.Category != null)
                    param.Add(_baseRepository.PrepareCommand("@p_category", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Category));
                if (obj.Capacity != null)
                    param.Add(_baseRepository.PrepareCommand("@p_capacity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Capacity));
                if (obj.CboUserIds != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboUserIds));

                result = _resultListDI.SelectResult("cbo.fngetstoragecapacitydashboarddata", param);

                var resultData = JsonConvert.DeserializeObject<List<StorageCapacityDataModel>>(result.Data);


                var StorageCapacityDetails  = resultData.Where(r => r.UniqueCrop == 1).Select(p => new StorageCapacityDetailsModel()
                {
                    UniqueCBO = p.UniqueCBO,
                    UniqueCrop = p.UniqueCrop,
                    CboCode = p.CboCode,
                    PIUId = p.PIUId,
                    PIU = p.PIU,
                    RIUId = p.RIUId,
                    RIU = p.RIU,
                    DIUId = p.DIUId,
                    DIU = p.DIU,
                    TalukaName = p.TalukaName,
                    TalukaId = p.TalukaId,
                    Village = p.Village,
                    VillageId = p.VillageId,
                    CboName = p.CboName,
                    ComPincode = p.ComPincode,
                    VillageLatitude = p.VillageLatitude,
                    VillageLongitude = p.VillageLongitude,
                    CropDetails = resultData.Where(x => p.CboCode == x.CboCode).Select(r => new CropDetails()
                    {
                        CropId = r.CropId,
                        CropCategory = r.CropCategory,
                        CropName = r.CropName,
                        Quantity = r.Quantity
                    }).ToList(),
                    Address = p.Address,
                    ContactPerson = p.ContactPerson ,
                    ContactNumber = p.ContactNumber ,
                    TypeOfStorage = p.TypeOfStorage ,
                    Capacity = p.Capacity ,
                    Certification = p.Certification ,
                    TotalQuantityAvailable = p.TotalQuantityAvailable ,
                    StorageSpaceAvailable = p.StorageSpaceAvailable ,
                    LastUpdatedDate = p.LastUpdatedDate,
                    ComponentCategoryName = p.ComponentCategoryName,
                    Icon = p.Icon
                }).ToList();

                resultList.Data.StorageCapacityDetails = StorageCapacityDetails;

                resultList.Data.StorageCapacityLegendData = StorageCapacityDetails
                            .GroupBy(g =>
                                !string.IsNullOrEmpty(obj.DIU) ? g.DIUId : g.RIUId)
                            .Select(orgGroup => new StorageCapacityLegendData
                            {
                                OrgId = orgGroup.Key.Value,
                                OrgName = !string.IsNullOrEmpty(obj.DIU) ? orgGroup.FirstNonDefault()?.DIU : orgGroup.FirstNonDefault()?.RIU,
                                OrgType = !string.IsNullOrEmpty(obj.DIU) ? "District" : "RIU",
                                StorageTypesDetails = orgGroup
                                    .GroupBy(x => x.TypeOfStorage)
                                    .Select(typeGroup => new StorageTypesDetail
                                    {
                                        StorageTypeName = typeGroup.FirstOrDefault().ComponentCategoryName,
                                        Capacity = typeGroup.Sum(x => Convert.ToDecimal(x.Capacity ?? "0")).ToString(),
                                        Used = typeGroup.Sum(x => Convert.ToDecimal(x.TotalQuantityAvailable ?? "0")).ToString(),
                                        Available = typeGroup.Sum(x => Convert.ToDecimal(x.StorageSpaceAvailable ?? "0")).ToString()
                                    }).ToList()
                            }).ToList();

                resultList.Data.AvailableStorageTypes = StorageCapacityDetails
                                                        .GroupBy(c => new { c.TypeOfStorage, c.ComponentCategoryName, c.Icon })
                                                        //.DistinctBy(x => x.TypeOfStorage)                                                        
                                                        .Select(s => new StorageTypes()
                                                        {
                                                            StorageTypeId = s.Key.TypeOfStorage,
                                                            StorageTypeName = s.Key.ComponentCategoryName,
                                                            Icon = s.Key.Icon,
                                                            CboCount = s.Select(x => x.CboCode).Distinct().Count(),
                                                        }).ToList();

            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }
            resultList.IsSuccess = true;
            return resultList;
        }

        public async Task<Result<CBODashboardChartsModel>> GetPublicCBODashboardChartData(CBODashboardChartParamsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();

            var result = new Result<string>();
            var categoryResult = new Result<string>();
            //var resultList = new Result<CBODashboardChartsModel>();
            var resultList = new Result<CBODashboardChartsModel>
            {
                Data = new CBODashboardChartsModel() // Initialize the Data property
            };
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if(!string.IsNullOrEmpty(obj.PIU))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIU));
                if(obj.RIU != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIU));
                if(obj.DIU != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIU));
                if(obj.Taluka != null)
                    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Taluka));
                if(obj.Village != null)
                    param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Village));
                if(obj.Category != null)
                    param.Add(_baseRepository.PrepareCommand("@p_category", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Category));
                if(obj.Crop != null)
                    param.Add(_baseRepository.PrepareCommand("@p_crop", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Crop));
                if (obj.projecttype != null)
                    param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projecttype));

                result = _resultListDI.SelectResult("cbo.fngetpubliccbodashboardchartdata", param);

                var categoryParams = new List<NpgsqlParameter>();

                categoryParams.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                categoryParams.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (obj.PIU != null)
                    categoryParams.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIU));
                if (obj.RIU != null)
                    categoryParams.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIU));
                if (obj.DIU != null)
                    categoryParams.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIU));
                if (obj.Taluka != null)
                    categoryParams.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Taluka));
                if (obj.Village != null)
                    categoryParams.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Village));
                if (obj.Category != null)
                    categoryParams.Add(_baseRepository.PrepareCommand("@p_category", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Category));
                if (obj.Crop != null)
                    categoryParams.Add(_baseRepository.PrepareCommand("@p_crop", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Crop));
                if (obj.projecttype != null)
                    categoryParams.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projecttype));
                categoryResult = _resultListDI.SelectResult("cbo.fngetcbotendercategorydata", categoryParams);


                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (!string.IsNullOrEmpty(obj.DIU))
                    param1.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIU));
                if (!string.IsNullOrEmpty(obj.RIU))
                    param1.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIU));
                if (!string.IsNullOrEmpty(obj.PIU))
                    param1.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIU));
                if (obj.projecttype != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projecttype));
                var expenditureResultList = _resultListDI.SelectResult("cbo.fngetexpenditureanalysischartdetails", param1);

                var expenditureResultData = JsonConvert.DeserializeObject<List<ExpenditureAnalysisChartDataModel>>(expenditureResultList.Data);

                resultList.Data.ExpenditureAnalysisChartData = GetExpenditureAnalysisData(expenditureResultData);



                var categoryResultData = JsonConvert.DeserializeObject<List<CBOTenderCategoryDetailsModel>>(categoryResult.Data);


                var resultData = JsonConvert.DeserializeObject<List<CBODashboardChartDataModel>>(result.Data);

                resultList.Data.ProgressWorkStatusOfCivilWork = resultData.Where(r => r.worktype1 == 2 &&
                                                                                       r.ProgressReportWorkCompleteMasterId != null && (r.ProgressReportWorkCompleteMasterId == 1 || r.ProgressReportWorkCompleteMasterId == 3 || r.ProgressReportWorkCompleteMasterId == 4 || r.ProgressReportWorkCompleteMasterId == 5 || r.ProgressReportWorkCompleteMasterId == 6 || r.ProgressReportWorkCompleteMasterId == 8)
                                                                                       && r.PercentageWorkComplete != null)
                                                            .GroupBy(g => (g.ProgressReportWorkCompleteMasterId == 6 || g.ProgressReportWorkCompleteMasterId == 8) ? 6 : g.ProgressReportWorkCompleteMasterId)
                                                            .Select(x => new ProgressWorkStatusModel
                                                            {
                                                                ProgressReportWorkCompleteMasterId = Convert.ToInt32(x.Key),
                                                                ProgressReportWorkCompleteMasterCount = x.DistinctBy(x=>x.TenderId2).Count(),
                                                                PercentageWorkComplete = x.FirstOrDefault()?.PercentageWorkComplete ?? string.Empty,
                                                                ProgressWorkTenderCost = x.Sum(s => s.ProgressWorkTenderCost),
                                                                ProgressWorkStatusExcelModel = x.DistinctBy(x=>x.TenderId2).Select(s => new ProgressWorkStatusExcelModel()
                                                                {
                                                                    CBOName = s.CboName,
                                                                    PIU = s.PIU,
                                                                    DIU = s.DIU,
                                                                    TenderName = s.TenderName,
                                                                    WorkType = s.TypeofWorkName,
                                                                    Stage = s.PercentageWorkComplete,
                                                                    Photo = s.ProgressReportFileName
                                                                }).ToList()
                                                            })
                                                            .ToList();
     
                resultList.Data.ProgressWorkStatusOfMechanicalElectricalWork = resultData.Where(r => (r.worktype1 == 1) && 
                                                                                        r.ProgressReportWorkCompleteMasterId != null && (r.ProgressReportWorkCompleteMasterId == 2 || r.ProgressReportWorkCompleteMasterId == 7 ||  r.ProgressReportWorkCompleteMasterId == 8 || r.ProgressReportWorkCompleteMasterId == 6) &&
                                                                                        r.PercentageWorkComplete != null)
                                                            .GroupBy(g => (g.ProgressReportWorkCompleteMasterId == 6 || g.ProgressReportWorkCompleteMasterId == 8) ? 8 : g.ProgressReportWorkCompleteMasterId) //
                                                            .Select(x => new ProgressWorkStatusModel
                                                            {
                                                                ProgressReportWorkCompleteMasterId = Convert.ToInt32(x.Key),
                                                                ProgressReportWorkCompleteMasterCount =  x.DistinctBy(x=> new { x.TenderId2, x.ProgressReportWorkCompleteMasterId }).Count(),
                                                                PercentageWorkComplete = x.FirstOrDefault()?.PercentageWorkComplete ?? string.Empty,
                                                                ProgressWorkTenderCost = x.Sum(s => s.ProgressWorkTenderCost),
                                                                ProgressWorkStatusExcelModel = x.DistinctBy(x => new { x.TenderId2, x.ProgressReportWorkCompleteMasterId }).Select(s => new ProgressWorkStatusExcelModel()
                                                                {
                                                                    CBOName = s.CboName,
                                                                    PIU = s.PIU,
                                                                    DIU = s.DIU,
                                                                    TenderName = s.TenderName,
                                                                    WorkType = s.TypeofWorkName,
                                                                    Stage = s.PercentageWorkComplete,
                                                                    Photo = s.ProgressReportFileName
                                                                }).ToList()
                                                            })
                                                            .ToList();
                
                resultList.Data.WorkCompletionChart = resultData.Where(r => (r.worktypeid == 1 || r.worktypeid == 2) &&
                                                                                        r.ProgressReportWorkCompleteMasterId != null &&
                                                                                        r.PercentageWorkComplete != null)
                                                            .GroupBy(g => g.ProgressReportWorkCompleteMasterId)
                                                            .Select(x => new ProgressWorkStatusModel
                                                            {
                                                                ProgressReportWorkCompleteMasterId = Convert.ToInt32(x.Key),
                                                                ProgressReportWorkCompleteMasterCount = x.Count(),
                                                                PercentageWorkComplete = x.FirstOrDefault()?.PercentageWorkComplete ?? string.Empty
                                                            })
                                                            .ToList();

                resultList.Data.AmountOfLoanCase = resultData.Where(r => r.UniqueTender == 1 &&
                                                                        (r.CaseId == 1 || r.CaseId == 2) && r.TotalTranche != null)
                                                             .GroupBy(g => g.CaseId)
                                                             .Select(x => new AmountOfLoanCaseModel()
                                                             {
                                                                 CaseId = Convert.ToInt32(x.Key),
                                                                 CaseOfLoan = x.FirstOrDefault()?.CaseOfLoan ?? string.Empty,
                                                                 TotalTranche = x.Sum(s => s.TotalTranche)
                                                             }).ToList();

                resultList.Data.ShareholdersDetails =  new ShareholdersDetailsModel()
                {
                    Male = resultData.Where(r => r.UniqueTender == 1).Sum(s=> (int)s.Male),
                    Female = resultData.Where(r => r.UniqueTender == 1).Sum(s => (int)s.Female),
                    SC = resultData.Where(r => r.UniqueTender == 1).Sum(s => (int)s.ScheduledCastes),
                    ST = resultData.Where(r => r.UniqueTender == 1).Sum(s => (int)s.ScheduledTribes)
                };

                var aaa = resultData.Where(r => r.UniqueTender == 1).Count();

                resultList.Data.AmountDetails = new AmountDetailsModel()
                {
                    ProposedCost = Math.Round(Convert.ToDecimal(resultData.Where(r => r.UniqueTender == 1).Sum(s=>s.ProposalCost) / 100) , 2),
                    ProposedCostCBOCount = resultData.Where(r => r.UniqueTender == 1).Count(), //&& (r.ProposalCost != null && r.ProposalCost > 0)
                    ApprovedCost = Math.Round(Convert.ToDecimal(resultData.Where(r => r.UniqueTender == 1).Sum(s => s.ApprovalCost) / 100), 2),
                    ApprovedCostCBOCount = resultData.Where(r => r.UniqueTender == 1).Count(), //&& r.ApprovalCost != null && r.ApprovalCost > 0
                    GrantSanction = Math.Round(Convert.ToDecimal((resultData.Where(r => r.UniqueTender == 1).Sum(s => s.ApprovalCost) ?? 0) / 100m * 0.6m),2),
                    TotalTeanche = Math.Round(Convert.ToDecimal(resultData.Where(r => r.UniqueTender == 1).Sum(s => s.TotalTranche) / 10000000), 2),
                    Tranche1CBOCount = resultData.Where(r => r.UniqueTender == 1 && r.tranche1id > 0).Count(),
                    TotalGoodsTenderWorkIdCount = resultData.Where(r=>r.TypeofWorkId == 1).Count(),
                    TotalWorksTenderWorkIdCount = resultData.Where(r=>r.TypeofWorkId == 2).Count(),
                    ApprovedCostCBOExcelData = resultData.Where(r => r.UniqueTender == 1)
                                                                                         .Select(s => new CBOExcelDataModel()
                                                                                         {
                                                                                             CBOName = s.CboName,
                                                                                             PIU = s.PIU,
                                                                                             RIU = s.RIU,
                                                                                             DIU = s.DIU,
                                                                                             ProposalCost = s.ProposalCost,
                                                                                             ApprovalCost = s.ApprovalCost,
                                                                                             Tranche1Date = s.Tranche1Date,
                                                                                             Tranche1Amount = s.Tranche1Amount,
                                                                                             Tranche2Date = s.Tranche2Date,
                                                                                             Tranche2Amount = s.Tranche2Amount,
                                                                                             Tranche3Date = s.Tranche3Date,
                                                                                             Tranche3Amount = s.Tranche3Amount,
                                                                                             Tranche4Date = s.Tranche4Date,
                                                                                             Tranche4Amount = s.Tranche4Amount,
                                                                                             TotalTranche = s.TotalTranche,
                                                                                         }).ToList(),
                    ProposedCostCBOExcelData = resultData.Where(r => r.UniqueTender == 1)
                                                                                         .Select(s => new CBOExcelDataModel()
                                                                                         {
                                                                                             CBOName = s.CboName,
                                                                                             PIU = s.PIU,
                                                                                             RIU = s.RIU,
                                                                                             DIU = s.DIU,
                                                                                             ProposalCost = s.ProposalCost,
                                                                                             ApprovalCost = s.ApprovalCost,
                                                                                             Tranche1Date = s.Tranche1Date,
                                                                                             Tranche1Amount = s.Tranche1Amount,
                                                                                             Tranche2Date = s.Tranche2Date,
                                                                                             Tranche2Amount = s.Tranche2Amount,
                                                                                             Tranche3Date = s.Tranche3Date,
                                                                                             Tranche3Amount = s.Tranche3Amount,
                                                                                             Tranche4Date = s.Tranche4Date,
                                                                                             Tranche4Amount = s.Tranche4Amount,
                                                                                             TotalTranche = s.TotalTranche,
                                                                                         }).ToList(),
                    GrantSanctionCBOExcelData = resultData.Where(r => r.UniqueTender == 1)
                                                                                         .Select(s => new CBOExcelDataModel()
                                                                                         {
                                                                                             CBOName = s.CboName,
                                                                                             PIU = s.PIU,
                                                                                             RIU = s.RIU,
                                                                                             DIU = s.DIU,
                                                                                             ProposalCost = s.ProposalCost,
                                                                                             ApprovalCost = s.ApprovalCost,
                                                                                             Tranche1Date = s.Tranche1Date,
                                                                                             Tranche1Amount = s.Tranche1Amount,
                                                                                             Tranche2Date = s.Tranche2Date,
                                                                                             Tranche2Amount = s.Tranche2Amount,
                                                                                             Tranche3Date = s.Tranche3Date,
                                                                                             Tranche3Amount = s.Tranche3Amount,
                                                                                             Tranche4Date = s.Tranche4Date,
                                                                                             Tranche4Amount = s.Tranche4Amount,
                                                                                             TotalTranche = s.TotalTranche,
                                                                                         }).ToList(),
                    TotalTeancheCBOExcelData = resultData.Where(r => r.UniqueTender == 1 && r.tranche1id > 0)
                                                                                         .Select(s => new CBOExcelDataModel()
                                                                                         {
                                                                                             CBOName = s.CboName,
                                                                                             PIU = s.PIU,
                                                                                             RIU = s.RIU,
                                                                                             DIU = s.DIU,
                                                                                             ProposalCost = s.ProposalCost,
                                                                                             ApprovalCost = s.ApprovalCost,
                                                                                             Tranche1Date = s.Tranche1Date,
                                                                                             Tranche1Amount = s.Tranche1Amount,
                                                                                             Tranche2Date = s.Tranche2Date,
                                                                                             Tranche2Amount = s.Tranche2Amount,
                                                                                             Tranche3Date = s.Tranche3Date,
                                                                                             Tranche3Amount = s.Tranche3Amount,
                                                                                             Tranche4Date = s.Tranche4Date,
                                                                                             Tranche4Amount = s.Tranche4Amount,
                                                                                             TotalTranche = s.TotalTranche,
                                                                                         }).ToList()
                };

                // Set respective Id to group by to get data based on filter value
                resultList.Data.ProposedAndApprovedCostChart = resultData.Where(r=>r.UniqueTender == 1)
                                      .GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.Village) ? g.VillageId :
                                            !string.IsNullOrEmpty(obj.Taluka) ? g.TalukaId :
                                            !string.IsNullOrEmpty(obj.DIU) ? g.TalukaId :
                                            !string.IsNullOrEmpty(obj.RIU) ? g.DIUId : g.RIUId
                                      ).Select(x => new ProposedAndApprovedCostChartModel()
                                      {
                                          OrgID = Convert.ToInt32(x.Key),
                                          OrgName = !string.IsNullOrEmpty(obj.Village) ? x.FirstNonDefault()?.Village :
                                                    !string.IsNullOrEmpty(obj.Taluka) ? x.FirstNonDefault()?.TalukaName :
                                                    !string.IsNullOrEmpty(obj.DIU) ? x.FirstNonDefault()?.TalukaName :
                                                    !string.IsNullOrEmpty(obj.RIU) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          //OrgType = "DIU",
                                          OrgType = !string.IsNullOrEmpty(obj.Village) ? "Village" :
                                                    !string.IsNullOrEmpty(obj.Taluka) ? "Taluka" :
                                                    !string.IsNullOrEmpty(obj.DIU) ? "Taluka" :
                                                    !string.IsNullOrEmpty(obj.RIU) ? "DIU" : "RIU",
                                          TotalProposalCost = x.Sum(s=>s.ProposalCost),
                                          TotalApprovalCost = x.Sum(s=>s.ApprovalCost)
                                      }).ToList();


                // Set respective Id to group by to get data based on filter value
                resultList.Data.ApprovalOfCBOvsTrancheReleased = resultData.Where(r => r.UniqueTender == 1)
                                      .GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.Village) ? g.VillageId :
                                            !string.IsNullOrEmpty(obj.Taluka) ? g.TalukaId :
                                            !string.IsNullOrEmpty(obj.DIU) ? g.TalukaId :
                                            !string.IsNullOrEmpty(obj.RIU) ? g.DIUId : g.RIUId
                                      ).Select(x => new ApprovalOfCBOvsTrancheReleasedModel()
                                      {
                                          OrgID = Convert.ToInt32(x.Key),
                                          OrgName = !string.IsNullOrEmpty(obj.Village) ? x.FirstNonDefault()?.Village :
                                                    !string.IsNullOrEmpty(obj.Taluka) ? x.FirstNonDefault()?.TalukaName :
                                                    !string.IsNullOrEmpty(obj.DIU) ? x.FirstNonDefault()?.TalukaName :
                                                    !string.IsNullOrEmpty(obj.RIU) ? x.FirstNonDefault()?.DIU : x.FirstNonDefault()?.RIU,
                                          //OrgType = "DIU",
                                          OrgType = !string.IsNullOrEmpty(obj.Village) ? "Village" :
                                                    !string.IsNullOrEmpty(obj.Taluka) ? "Taluka" :
                                                    !string.IsNullOrEmpty(obj.DIU) ? "Taluka" :
                                                    !string.IsNullOrEmpty(obj.RIU) ? "DIU" : "RIU",
                                          CBOUserCount = x.Count(),
                                          Tranche1Count = x.Where(t => t.Tranche1Date.HasValue).Count(),
                                          Tranche2Count = x.Where(t => t.Tranche2Date.HasValue).Count(),
                                          Tranche3Count = x.Where(t => t.Tranche3Date.HasValue).Count(),
                                          Tranche4Count = x.Where(t => t.Tranche4Date.HasValue).Count(),
                                          Tranche1Total = x.Sum(s=>s.Tranche1Amount),
                                          Tranche2Total = x.Sum(s=>s.Tranche2Amount),
                                          Tranche3Total = x.Sum(s=>s.Tranche3Amount),
                                          Tranche4Total = x.Sum(s=>s.Tranche4Amount)
                                      }).ToList();

                resultList.Data.CategoryDetailsChart = categoryResultData.GroupBy(g => g.Categoryid)
                                                             .Select(x => new CategoryDetailsChartModel()
                                                             {
                                                                 CategoryId = Convert.ToInt32(x.Key),
                                                                 CategoryName = x.FirstOrDefault()?.ComponentCategoryName ?? string.Empty,
                                                                 Icon = x.FirstOrDefault()?.Icon ?? string.Empty,
                                                                 CategoryCount = x.Count()
                                                             }).ToList();



                resultList.Data.CBODashboardMapDetails = resultData.Where(r => r.UniqueTender == 1).Select(p=> new CBODashboardMapDetailsModel()
                {
                    UniqueCBO = p.UniqueCBO,
                    UniqueTender = p.UniqueTender,
                    CboCode = p.CboCode,
                    PIUId = p.PIUId,
                    PIU = p.PIU,
                    RIUId = p.RIUId,
                    RIU = p.RIU,
                    DIUId = p.DIUId,
                    DIU = p.DIU,
                    TalukaName = p.TalukaName,
                    TalukaId = p.TalukaId,
                    Village = p.Village,
                    VillageId = p.VillageId,
                    CboName = p.CboName,
                    VillageLatitude = p.VillageLatitude,
                    VillageLongitude = p.VillageLongitude,
                    ProposalCost = p.ProposalCost,
                    ApprovalCost = p.ApprovalCost,
                    TotalTranche = p.TotalTranche,

                }).ToList();

                resultList.Data.TrancheReleaseAfter30Days = resultData.Where(x => x.daysdiff > 30).GroupBy(g => !string.IsNullOrEmpty(obj.Village) ? g.VillageId :
                                                                                       !string.IsNullOrEmpty(obj.Taluka) ? g.TalukaId :
                                                                                       !string.IsNullOrEmpty(obj.DIU) ? g.TalukaId :
                                                                                       !string.IsNullOrEmpty(obj.RIU) ? g.DIUId : g.RIUId)
                                                                               .Select(td => new TrancheReleaseAfter30DaysModel()
                                                                               {
                                                                                   OrgID = Convert.ToInt32(td.Key),
                                                                                   OrgName = !string.IsNullOrEmpty(obj.Village) ? td.FirstNonDefault()?.Village :
                                                                                            !string.IsNullOrEmpty(obj.Taluka) ? td.FirstNonDefault()?.TalukaName :
                                                                                            !string.IsNullOrEmpty(obj.DIU) ? td.FirstNonDefault()?.TalukaName :
                                                                                            !string.IsNullOrEmpty(obj.RIU) ? td.FirstNonDefault()?.DIU : td.FirstNonDefault()?.RIU,
                                                                                   OrgType = !string.IsNullOrEmpty(obj.Village) ? "Village" :
                                                                                            !string.IsNullOrEmpty(obj.Taluka) ? "Taluka" :
                                                                                            !string.IsNullOrEmpty(obj.DIU) ? "Taluka" :
                                                                                            !string.IsNullOrEmpty(obj.RIU) ? "DIU" : "RIU",
                                                                                   tendercount = td.GroupBy(x => x.UniqueCBO).Count(),//td.FirstOrDefault()?.tendercount, //td.Count(),
                                                                                   TrancheReleaseExcelData = td.Select(s => new TrancheReleaseExcelModel()
                                                                                   {
                                                                                       CBOName = s.CboName,
                                                                                       PIU = s.PIU,
                                                                                       RIU = s.RIU,
                                                                                       DIU = s.DIU,
                                                                                       Tranche1Amount = s.Tranche1Amount,
                                                                                       Tranche1Date = s.Tranche1Date,
                                                                                       daysdiff = s.daysdiff,
                                                                                       cbocount = td.GroupBy(x => x.UniqueCBO).Count()
                                                                                   }).ToList()
                                                                               }).ToList();

                resultList.Data.TrancheReleaseAfter60Days = resultData.Where(x => x.daysdiff > 60).GroupBy(g => !string.IsNullOrEmpty(obj.Village) ? g.VillageId :
                                                                                         !string.IsNullOrEmpty(obj.Taluka) ? g.TalukaId :
                                                                                         !string.IsNullOrEmpty(obj.DIU) ? g.TalukaId :
                                                                                         !string.IsNullOrEmpty(obj.RIU) ? g.DIUId : g.RIUId)
                                                                                 .Select(td => new TrancheReleaseAfter30DaysModel()
                                                                                 {
                                                                                     OrgID = Convert.ToInt32(td.Key),
                                                                                     OrgName = !string.IsNullOrEmpty(obj.Village) ? td.FirstNonDefault()?.Village :
                                                                                            !string.IsNullOrEmpty(obj.Taluka) ? td.FirstNonDefault()?.TalukaName :
                                                                                            !string.IsNullOrEmpty(obj.DIU) ? td.FirstNonDefault()?.TalukaName :
                                                                                            !string.IsNullOrEmpty(obj.RIU) ? td.FirstNonDefault()?.DIU : td.FirstNonDefault()?.RIU,
                                                                                     OrgType = !string.IsNullOrEmpty(obj.Village) ? "Village" :
                                                                                            !string.IsNullOrEmpty(obj.Taluka) ? "Taluka" :
                                                                                            !string.IsNullOrEmpty(obj.DIU) ? "Taluka" :
                                                                                            !string.IsNullOrEmpty(obj.RIU) ? "DIU" : "RIU",
                                                                                     tendercount = td.GroupBy(x => x.UniqueCBO).Count(),//td.FirstOrDefault()?.tendercount,
                                                                                     TrancheReleaseExcelData = td.Select(s => new TrancheReleaseExcelModel()
                                                                                     {
                                                                                         CBOName = s.CboName,
                                                                                         PIU = s.PIU,
                                                                                         RIU = s.RIU,
                                                                                         DIU = s.DIU,
                                                                                         Tranche1Amount = s.Tranche1Amount,
                                                                                         Tranche1Date = s.Tranche1Date,
                                                                                         daysdiff = s.daysdiff,
                                                                                         cbocount = td.GroupBy(x => x.UniqueCBO).Count()
                                                                                     }).ToList()
                                                                                 }).ToList();
                resultList.Data.TrancheReleaseAfter90Days = resultData.Where(x => x.daysdiff > 90).GroupBy(g => !string.IsNullOrEmpty(obj.Village) ? g.VillageId :
                                                                                         !string.IsNullOrEmpty(obj.Taluka) ? g.TalukaId :
                                                                                         !string.IsNullOrEmpty(obj.DIU) ? g.TalukaId :
                                                                                         !string.IsNullOrEmpty(obj.RIU) ? g.DIUId : g.RIUId)
                                                                                 .Select(td => new TrancheReleaseAfter30DaysModel()
                                                                                 {
                                                                                     OrgID = Convert.ToInt32(td.Key),
                                                                                     OrgName = !string.IsNullOrEmpty(obj.Village) ? td.FirstNonDefault()?.Village :
                                                                                            !string.IsNullOrEmpty(obj.Taluka) ? td.FirstNonDefault()?.TalukaName :
                                                                                            !string.IsNullOrEmpty(obj.DIU) ? td.FirstNonDefault()?.TalukaName :
                                                                                            !string.IsNullOrEmpty(obj.RIU) ? td.FirstNonDefault()?.DIU : td.FirstNonDefault()?.RIU,
                                                                                     OrgType = !string.IsNullOrEmpty(obj.Village) ? "Village" :
                                                                                            !string.IsNullOrEmpty(obj.Taluka) ? "Taluka" :
                                                                                            !string.IsNullOrEmpty(obj.DIU) ? "Taluka" :
                                                                                            !string.IsNullOrEmpty(obj.RIU) ? "DIU" : "RIU",
                                                                                     tendercount = td.GroupBy(x => x.UniqueCBO).Count(),//td.FirstOrDefault()?.tendercount,
                                                                                     TrancheReleaseExcelData = td.Select(s => new TrancheReleaseExcelModel()
                                                                                     {
                                                                                         CBOName = s.CboName,
                                                                                         PIU = s.PIU,
                                                                                         RIU = s.RIU,
                                                                                         DIU = s.DIU,
                                                                                         Tranche1Amount = s.Tranche1Amount,
                                                                                         Tranche1Date = s.Tranche1Date,
                                                                                         daysdiff = s.daysdiff,
                                                                                         cbocount = td.GroupBy(x => x.UniqueCBO).Count()
                                                                                     }).ToList()
                                                                                 }).ToList();
                resultList.Data.TrancheNotReleaseAfter60Days = resultData.GroupBy(g => !string.IsNullOrEmpty(obj.Village) ? g.VillageId :
                                                                                       !string.IsNullOrEmpty(obj.Taluka) ? g.TalukaId :
                                                                                       !string.IsNullOrEmpty(obj.DIU) ? g.TalukaId :
                                                                                       !string.IsNullOrEmpty(obj.RIU) ? g.DIUId : g.RIUId)
                                                                               .Select(td => new TrancheNotReleaseAfter60DaysModel()
                                                                               {
                                                                                   OrgID = Convert.ToInt32(td.Key),
                                                                                   OrgName = !string.IsNullOrEmpty(obj.Village) ? td.FirstNonDefault()?.Village :
                                                                                            !string.IsNullOrEmpty(obj.Taluka) ? td.FirstNonDefault()?.TalukaName :
                                                                                            !string.IsNullOrEmpty(obj.DIU) ? td.FirstNonDefault()?.TalukaName :
                                                                                            !string.IsNullOrEmpty(obj.RIU) ? td.FirstNonDefault()?.DIU : td.FirstNonDefault()?.RIU,
                                                                                   OrgType = !string.IsNullOrEmpty(obj.Village) ? "Village" :
                                                                                            !string.IsNullOrEmpty(obj.Taluka) ? "Taluka" :
                                                                                            !string.IsNullOrEmpty(obj.DIU) ? "Taluka" :
                                                                                            !string.IsNullOrEmpty(obj.RIU) ? "DIU" : "RIU",
                                                                                   nooftrache2notreleasecbo = td.GroupBy(x => x.UniqueCBO).Count(),//td.FirstOrDefault()?.tendercount, //td.Count(),
                                                                                   TrancheReleaseExcelData =
                                                                                   td.DistinctBy(x=>x.CboName).Select(s => new TrancheReleaseExcelModel()
                                                                                   {
                                                                                       CBOName = s.CboName,
                                                                                       PIU = s.PIU,
                                                                                       RIU = s.RIU,
                                                                                       DIU = s.DIU,
                                                                                       Tranche1Amount = s.Tranche1Amount,
                                                                                       Tranche1Date = s.Tranche1Date,
                                                                                       daysdiff = s.tranchediff,
                                                                                       cbocount = td.GroupBy(x => x.UniqueCBO).Count()
                                                                                   }).ToList()
                                                                               }).ToList();

                var categoryCounts = categoryResultData.GroupBy(g =>
                                            !string.IsNullOrEmpty(obj.Village) ? g.VillageId :
                                            !string.IsNullOrEmpty(obj.Taluka) ? g.TalukaId :
                                            !string.IsNullOrEmpty(obj.DIU) ? g.TalukaId :
                                            !string.IsNullOrEmpty(obj.RIU) ? g.DIUId : g.DIUId)
                                            .Select(cr => new CategoryCounts()
                                            {
                                                OrgID = Convert.ToInt32(cr.Key),
                                                OrgName = !string.IsNullOrEmpty(obj.Village) ? cr.FirstNonDefault()?.Village :
                                                        !string.IsNullOrEmpty(obj.Taluka) ? cr.FirstNonDefault()?.TalukaName :
                                                        !string.IsNullOrEmpty(obj.DIU) ? cr.FirstNonDefault()?.TalukaName :
                                                        !string.IsNullOrEmpty(obj.RIU) ? cr.FirstNonDefault()?.DIU : cr.FirstNonDefault()?.DIU,
                                                OrgType = !string.IsNullOrEmpty(obj.Village) ? "Village" :
                                                        !string.IsNullOrEmpty(obj.Taluka) ? "Taluka" :
                                                        !string.IsNullOrEmpty(obj.DIU) ? "Taluka" :
                                                        !string.IsNullOrEmpty(obj.RIU) ? "DIU" : "DIU",
                                                CategoryCount = cr.Count()

                                            }).ToList();
                resultList.Data.CBOPerformanceData = resultData
                                                       .GroupBy(x => x.UniqueCBO) // group by DIUId
                                                        .Select(g => new CBOPerformanceData()
                                                        {
                                                            DIU = g.First().DIU,
                                                            PIU = g.First().PIU,
                                                            RIU = g.First().RIU,
                                                            DIUId = g.First().DIUId, // the DIUId
                                                            proposalsanctioncount = g.First().proposalsanctioncount,
                                                            proposalsanctiontarget = g.First().proposalsanctiontarget,
                                                            tranche1 = g.First().tranche1,
                                                            tranche2 = g.First().tranche2,
                                                            tranche3 = g.First().tranche3,
                                                            tranche4 = g.First().tranche4,
                                                            intrastructurecommencement = g.First().intrastructurecommencement,
                                                            machineryinstalled = g.First().machineryinstalled,
                                                            comoditytransit = g.First().comoditytransit,
                                                            incomeaccural = g.First().incomeaccural,
                                                            CboName = g.First().CboName,
                                                            CboCode = g.First().CboCode,
                                                            Tranche1Amount = g.First().Tranche1Amount,
                                                            Tranche2Amount = g.First().Tranche2Amount,
                                                            Tranche3Amount = g.First().Tranche3Amount,
                                                            Tranche4Amount = g.First().Tranche4Amount,
                                                            revenue = g.First().revenue,
                                                            ProposalCost = g.First().ProposalCost,
                                                            ApprovedCost = g.First().ApprovalCost,
                                                            buyerAgreementSigned = g.First().buyerAgreementSigned,
                                                            TenderName = g.First().TenderName,
                                                            InfraTenderCost = g.First().InfraTenderCost,
                                                            IntrastructureAwardCost = g.First().IntrastructureAwardCost,
                                                            MachineryTenderCost = g.First().MachineryTenderCost,
                                                            MachineryAwardCost = g.First().MachineryAwardCost,
                                                            FileName = g.First().ProgressReportFileName,
                                                            OperationStarted = g.First().OperationStarted
                                                        }).ToList();
                //var sortedCounts = categoryCounts.OrderBy(t => t.CategoryCount).ToList();

                //int groupSize = sortedCounts.Count / 4;

                var ColorShadesId = new List<int>
                {
                    1, //"#7b83e3",
                    2, //"#4953c9",
                    3, //"#2b389e",
                    4  //"#1e1475"
                };

                var distinctCategoryCountList = categoryCounts.DistinctBy(t => t.CategoryCount).Select(c => c.CategoryCount).OrderBy(c=>c.Value).ToList();

                var categoryCountGroupSize = distinctCategoryCountList.Count / 4;

                List<List<int>> categoryGroups = new List<List<int>>
                {
                    new List<int>(),
                    new List<int>(),
                    new List<int>(),
                    new List<int>()
                };

                if(categoryCountGroupSize == 0)
                {
                    for (int i = 0; i < distinctCategoryCountList.Count; i++)
                    {
                        categoryGroups[i].Add((int)distinctCategoryCountList[i]);
                    }
                }
                else
                {
                    for (int i = 0; i < distinctCategoryCountList.Count; i++)
                    {
                        if(i < categoryCountGroupSize)
                        {
                            categoryGroups[0].Add((int)distinctCategoryCountList[i]);
                        }
                        else if (i < 2 * categoryCountGroupSize)
                        {
                            categoryGroups[1].Add((int)distinctCategoryCountList[i]);
                        }
                        else if (i < 3 * categoryCountGroupSize)
                        {
                            categoryGroups[2].Add((int)distinctCategoryCountList[i]);
                        }
                        else
                        {
                            categoryGroups[3].Add((int)distinctCategoryCountList[i]);
                        }
                    }
                }


                for (int i = 0; i < categoryCounts.Count; i++)
                {
                    if (categoryGroups[0].Contains((int)categoryCounts[i].CategoryCount))
                    {
                        categoryCounts[i].ColorId = ColorShadesId[0];
                        categoryCounts[i].CategoryCountRange = $"0 - {categoryGroups[0].Max()}";
                    }
                    else if (categoryGroups[1].Contains((int)categoryCounts[i].CategoryCount))
                    {
                        categoryCounts[i].ColorId = ColorShadesId[1];
                        categoryCounts[i].CategoryCountRange = $"{categoryGroups[1].Min()} - {categoryGroups[1].Max()}";
                    }
                    else if (categoryGroups[2].Contains((int)categoryCounts[i].CategoryCount))
                    {
                        categoryCounts[i].ColorId = ColorShadesId[2];
                        categoryCounts[i].CategoryCountRange = $"{categoryGroups[2].Min()} - {categoryGroups[2].Max()}";
                    }
                    else
                    {
                        categoryCounts[i].ColorId = ColorShadesId[3];
                        categoryCounts[i].CategoryCountRange = $"{categoryGroups[3].Min()} - {categoryGroups[3].Max()}";
                    }
                }

                //for (int i = 0; i < 4; i++)
                //{
                //    var categoryGroup = distinctCategoryCountList.Skip(i * categoryCountGroupSize).Take(categoryCountGroupSize).ToList();
                //    categoryGroups.Add(categoryGroup);
                //}

                //for (int i = 0; i < categoryCounts.Count; i++)
                //{
                //    for (int j = 0; j < categoryGroups.Count; j++)
                //    {
                //        if (categoryGroups[j].Contains(categoryCounts[i].CategoryCount))
                //        {
                //            categoryCounts[i].ColorId = ColorShadesId[j];
                //            break;
                //        }
                //    }
                //}


                //for (int i = 0; i < sortedCounts.Count; i++)
                //{
                //    if (i < groupSize)
                //    {
                //        sortedCounts[i].ColorId = ColorShadesId[0];
                //        var groupedCategoryList = sortedCounts.Take(groupSize).ToList();
                //        sortedCounts[i].CategoryCountRange = $"{groupedCategoryList.Min(c => c.CategoryCount)}-{groupedCategoryList.Max(c => c.CategoryCount)}";
                //    }
                //    else if (i < 2 * groupSize)
                //    {
                //        sortedCounts[i].ColorId = ColorShadesId[1];
                //        var groupedCategoryList = sortedCounts.Skip(groupSize).Take(groupSize).ToList();
                //        sortedCounts[i].CategoryCountRange = $"{groupedCategoryList.Min(c => c.CategoryCount)}-{groupedCategoryList.Max(c => c.CategoryCount)}";
                //    }
                //    else if (i < 3 * groupSize)
                //    {
                //        sortedCounts[i].ColorId = ColorShadesId[2];
                //        var groupedCategoryList = sortedCounts.Skip(groupSize * 2).Take(groupSize).ToList();
                //        sortedCounts[i].CategoryCountRange = $"{groupedCategoryList.Min(c => c.CategoryCount)}-{groupedCategoryList.Max(c => c.CategoryCount)}";
                //    }
                //    else
                //    {
                //        sortedCounts[i].ColorId = ColorShadesId[3];
                //        var groupedCategoryList = sortedCounts.Skip(groupSize * 3).Take(groupSize).ToList();
                //        sortedCounts[i].CategoryCountRange = $"{groupedCategoryList.Min(c => c.CategoryCount)}-{groupedCategoryList.Max(c => c.CategoryCount)}";
                //    }
                //}
                resultList.Data.CategoryCountsColorDetails = categoryCounts;

                resultList.Data.CategoryLegendsDetails = categoryCounts.DistinctBy(x => x.ColorId).Select(c => new CategoryLegendsModel()
                {
                    ColorId = c.ColorId,
                    CategoryCountRange = c.CategoryCountRange
                }).OrderBy(o=>o.ColorId).ToList();


                resultList.Data.CBOTenderCategoryMapDetails = categoryResultData.Where(cr => cr.Srno == 1).Select(r => new TendorCBODetails()
                {
                    Srno = r.Srno,
                    Cbogroup = r.Cbogroup,
                    Cbonumber = r.Cbonumber,
                    Cboname = r.Cboname,
                    VillageLatitude = r.VillageLatitude,
                    VillageLongitude = r.VillageLongitude,
                    PIUId = r.PIUId,
                    PIU = r.PIU,
                    RIUId = r.RIUId,
                    RIU = r.RIU,
                    DIUId = r.DIUId,
                    DIU = r.DIU,
                    TalukaName = r.TalukaName,
                    TalukaId = r.TalukaId,
                    Village = r.Village,
                    VillageId = r.VillageId,
                    TendorCategories = categoryResultData.Where(cr => cr.Cbogroup == r.Cbogroup).AsEnumerable()
                                        .Select(tc => new TendorCategoryDetails()
                                        {
                                            Categoryid = tc.Categoryid,
                                            ComponentCategoryName = tc.ComponentCategoryName,
                                            Icon = tc.Icon,
                                            CategoryCount = categoryResultData.Where(cr => cr.Cbogroup == r.Cbogroup && cr.Categoryid == tc.Categoryid).Count()
                                            //.GroupBy(g=>g.Categoryid).Count()
                                        }).DistinctBy(z => z.Categoryid).ToList()
                }).ToList();
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }
            resultList.IsSuccess = true;
            return resultList;
        }

        public async Task<Result<List<ReportWizardDataModel>>> GetReportWizardData(ReportWizardParamsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var result = new Result<DataTable>();
            var resultList = new Result<List<ReportWizardDataModel>>
            {
                Data = new List<ReportWizardDataModel>() // Initialize the Data property
            };
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.PIU != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIU));
                if (obj.RIU != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIU));
                if (obj.DIU != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIU));

                if(obj.PageNumber != null)
                    param.Add(_baseRepository.PrepareCommand("@p_pagenumber",NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.PageNumber));

                if(obj.PageSize != null)
                    param.Add(_baseRepository.PrepareCommand("@p_pagesize",NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.PageSize));
                
                if (obj.Views != null && obj.Views.Any())
                    param.Add(_baseRepository.PrepareCommand("@p_views", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Views.ToArray()));

                result = _resultListDI.InsertUpdateResult("cbo.fngetreportwizarddata", param);
                //string jsonData = result.Data.Rows[0]["jsonb_agg"].ToString();

                string jsonData = result.Data.Rows[0]["records"].ToString();
                string totalCount = result.Data.Rows[0]["total_count"].ToString();


                var resultData = JsonConvert.DeserializeObject<List<ReportWizardDataModel>>(jsonData);
                resultList.Data = resultData;
                resultList.RowCount = Convert.ToInt32(totalCount);

            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }
            resultList.IsSuccess = true;
            return resultList;
        }

        public Result<string> GetGeometry(GeometryModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.Check != null)
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                if ( !string.IsNullOrEmpty(obj.RIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RIUList));
                if (!string.IsNullOrEmpty(obj.DIUList))
                    param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DIUList));
                if (!string.IsNullOrEmpty(obj.TalukaList))
                    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TalukaList));

                resultList = _resultListDI.SelectResult("cbo.fngetgeometrydetails", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetShareholderDetails(UserDetail obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if(!string.IsNullOrEmpty(obj.userId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

                resultList = _resultListDI.SelectResult("cbo.fngetshareholderdetails", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetBoardOfDirectorsDetails(UserDetail obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

                resultList = _resultListDI.SelectResult("cbo.fngetboardofdirectorsdetails", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> UploadExcelData(IFormCollection formCollection)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            #region Variable Declaration
            var resultList = new Result<DataTable>();
            DataSet dsexcelRecords = new DataSet();
            IExcelDataReader reader = null;
            #endregion

            try
            {
                DataTable csvdataTable = new DataTable();
                AttachmentDetails attachmentDetails = JsonConvert.DeserializeObject<AttachmentDetails>(formCollection["attachment"]);
                var file = formCollection.Files.First();
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "CBOAttachments/CBOUploadTemplates");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    if (formCollection.Files.Count > 0)
                    {
                        var Inputfile = formCollection.Files[0];
                        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                        FileStream FileStream = System.IO.File.Open(fullPath, FileMode.Open, FileAccess.Read);

                        if (Inputfile != null && FileStream != null)
                        {
                            if (Inputfile.FileName.EndsWith(".xls"))
                                reader = ExcelReaderFactory.CreateBinaryReader(FileStream);
                            else if (Inputfile.FileName.EndsWith(".xlsx"))
                                reader = ExcelReaderFactory.CreateOpenXmlReader(FileStream);

                            else if (Inputfile.FileName.EndsWith(".csv"))
                                reader = ExcelReaderFactory.CreateOpenXmlReader(FileStream);
                            else
                                resultList.Message = "The file format is not supported.";

                            dsexcelRecords = reader.AsDataSet();
                            reader.Close();

                            if (dsexcelRecords != null && dsexcelRecords.Tables.Count > 0)
                            {
                                DataTable dataTable = dsexcelRecords.Tables[0];

                                if (attachmentDetails.typeOfData.ToString().ToLower() == ExcelUploadType.ShareholdersData.ToString().ToLower())
                                {
                                    return UploadShareholderData(attachmentDetails,dataTable);
                                }

                                if (attachmentDetails.typeOfData.ToString().ToLower() == ExcelUploadType.BoardOfDirectorsData.ToString().ToLower())
                                {
                                    return UploadBoardOfDirectorsData(attachmentDetails, dataTable);
                                }

                                if (attachmentDetails.typeOfData.ToString().ToLower() == ExcelUploadType.BankStatementData.ToString().ToLower())
                                {
                                    return UploadBankStatementsData(attachmentDetails, dataTable);
                                }


                            }
                            else
                                resultList.Message = "Selected file is empty.";
                            resultList.IsSuccess = false;
                            return resultList;
                        }
                        else
                            resultList.Message = "Invalid File.";
                        resultList.IsSuccess = false;
                        return resultList;
                    }
                }
                resultList.IsSuccess = false;
                return resultList;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                resultList.IsSuccess = false;
                resultList.Message = ex.Message.ToString();
                return resultList;
            }
        }

        public Result<DataTable> UploadBankStatementsData(AttachmentDetails attachmentDetails, DataTable dtBankStatementsRecords)
        {
            var resultList = new Result<DataTable>();
            DataTable dataTable = dtBankStatementsRecords;
            DataRow row1 = dataTable.Rows[0];
            dataTable.Rows.Remove(row1);
            StringBuilder errors = new StringBuilder();
            var bankAccountStatementDetails = new List<CBOBankAccountStatementModel>();

            if (dataTable.Rows.Count > 1)
            {
                if (dataTable.Rows[0].ItemArray.Length < 15)
                {
                    resultList.Message = "Excel format is not valid";
                    resultList.IsSuccess = false;
                    return resultList;
                }
                for (var i = 0; i < dataTable.Rows.Count; i++)
                {
                    try
                    {
                        var isEmpty = dataTable.Rows[i].ItemArray.All(c => c is DBNull);
                        if (!isEmpty)
                        {
                            CBOBankAccountStatementModel cboBankAccountStatement = new CBOBankAccountStatementModel
                            {

                                // ItemArray[0] skipped as empty column
                                ActNo = Convert.ToString(dataTable.Rows[i].ItemArray[1]),
                                ActName = Convert.ToString(dataTable.Rows[i].ItemArray[2]),
                                ActTranDate = Convert.ToString(dataTable.Rows[i].ItemArray[4]),
                                Branch = Convert.ToString(dataTable.Rows[i].ItemArray[6]),
                                ChequeNo = Convert.ToString(dataTable.Rows[i].ItemArray[9]),
                                CrAmt = Convert.ToString(dataTable.Rows[i].ItemArray[10]),
                                DrAmt = Convert.ToString(dataTable.Rows[i].ItemArray[11]),
                                Balance = Convert.ToString(dataTable.Rows[i].ItemArray[12]),
                                BrName = Convert.ToString(dataTable.Rows[i].ItemArray[14]).Trim(),
                                //Zone = Convert.ToString(dataTable.Rows[i].ItemArray[]),
                                IsActive = true,
                                CreatedOn = DateTime.Now,
                                ModifiedOn = DateTime.Now
                            };
                            bankAccountStatementDetails.Add(cboBankAccountStatement);
                        }
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), null, null);
                        resultList.Message = ex.Message;
                        resultList.IsSuccess = false;
                        return resultList;
                    }
                }

                if (errors.Length == 0)
                {
                    var param = new List<NpgsqlParameter>();

                    try
                    {
                        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1)); // 1 fro insert
                        if(bankAccountStatementDetails != null)
                            param.Add(_baseRepository.PrepareCommand("@p_allcbobankaccountstatements", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, bankAccountStatementDetails));

                        resultList = _resultListDI.InsertUpdateResult("cbo.fncbobankaccountstatementcrud", param);
                    }
                    catch (Exception ex)
                    {
                        resultList.Message = ex.Message;
                        return resultList;
                    }

                    if (resultList.IsSuccess)
                    {
                        resultList.Message = "Docuement Uploaded Successfully";
                    }
                    else
                    {
                        resultList.Message = "Something went wrong !!";
                    }
                    return resultList;
                }
                else
                {
                    resultList.Message = errors.ToString();
                    resultList.IsSuccess = false;
                    return resultList;
                }
            }
            else
            {
                resultList.Message = "No data found to upload";
                resultList.IsSuccess = false;
                return resultList;
            }
        }

        public Result<DataTable> UploadShareholderData(AttachmentDetails attachmentDetails,DataTable dtShareholdersRecords)
        {
            var resultList = new Result<DataTable>();
            DataRow row1 = dtShareholdersRecords.Rows[0];
            DataRow row2 = dtShareholdersRecords.Rows[1];
            DataRow row3 = dtShareholdersRecords.Rows[2];
            dtShareholdersRecords.Rows.Remove(row1);
            dtShareholdersRecords.Rows.Remove(row2);
            dtShareholdersRecords.Rows.Remove(row3);
            List<ShareholderDetails> shareholderList = new List<ShareholderDetails>();
            StringBuilder errors = new StringBuilder();
            if (dtShareholdersRecords.Rows.Count > 1)
            {
                for (var i = 0; i < dtShareholdersRecords.Rows.Count; i++)
                {
                    try
                    {
                        var isEmpty = dtShareholdersRecords.Rows[i].ItemArray.All(c => c is DBNull);
                        if (!isEmpty)
                        {
                            ShareholderDetails shareholder = new ShareholderDetails
                            {
                                FpcName = dtShareholdersRecords.Rows[i].ItemArray[0].ToString(),
                                MemberName = dtShareholdersRecords.Rows[i].ItemArray[1].ToString(),
                                District = dtShareholdersRecords.Rows[i].ItemArray[2].ToString(),
                                Taluka = dtShareholdersRecords.Rows[i].ItemArray[3].ToString(),
                                Village = dtShareholdersRecords.Rows[i].ItemArray[4].ToString(),
                                Gender = dtShareholdersRecords.Rows[i].ItemArray[5].ToString(),
                                SmallOrMarginal = dtShareholdersRecords.Rows[i].ItemArray[6].ToString(),
                                Tenants = dtShareholdersRecords.Rows[i].ItemArray[7].ToString(),
                                LandLease = dtShareholdersRecords.Rows[i].ItemArray[8].ToString(),
                                SocialCategory = dtShareholdersRecords.Rows[i].ItemArray[9].ToString(),
                                MobileNo = dtShareholdersRecords.Rows[i].ItemArray[10].ToString(),
                                extractBelongsToWomen = dtShareholdersRecords.Rows[i].ItemArray[11].ToString(),
                                LandDetails = dtShareholdersRecords.Rows[i].ItemArray[12].ToString(),
                                IsActive = true,
                                CreatedBy = attachmentDetails.UserId,
                                CreatedOn = DateTime.Now,
                                ModifiedBy = attachmentDetails.UserId,
                                ModifiedOn = DateTime.Now
                            };
                            shareholderList.Add(shareholder);
                        }
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), null, null);
                        resultList.Message = ex.Message;
                        resultList.IsSuccess = false;
                        return resultList;
                    }
                }

                for (int i = 0; i < shareholderList.Count; i++)
                {
                    // mobile no validation remove as per 11-07-2025 requirement
                    //if (string.IsNullOrEmpty(shareholderList[i].MobileNo) || !shareholderList[i].MobileNo.All(char.IsDigit) || shareholderList[i].MobileNo.Length != 10)
                    //{
                    //    errors.Append("Please enter valid mobile number at line No. " + (i + 4) + "<br/>");
                    //}
                    if(string.IsNullOrEmpty(shareholderList[i].SmallOrMarginal) || !decimal.TryParse(shareholderList[i].SmallOrMarginal,out _))
                    {
                        errors.Append("Please enter valid small & marginal at line No. " + (i + 4) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(shareholderList[i].Tenants) || !decimal.TryParse(shareholderList[i].Tenants, out _))
                    {
                        errors.Append("Please enter valid Tenants at line No. " + (i + 4) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(shareholderList[i].LandLease) || !decimal.TryParse(shareholderList[i].LandLease, out _))
                    {
                        errors.Append("Please enter valid LandLease at line No. " + (i + 4) + "<br/>");
                    }
                }

                if (errors.Length == 0)
                {
                    var param = new List<NpgsqlParameter>();

                    try
                    {
                        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                        if (attachmentDetails.UserId != null)
                            param.Add(_baseRepository.PrepareCommand("@p_shareholderdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(shareholderList)));

                        if (attachmentDetails.UserId != null)
                            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, attachmentDetails.UserId));

                        resultList = _resultListDI.InsertUpdateResult("cbo.fninsertupdateshareholderdetails", param);
                    }
                    catch (Exception ex)
                    {
                        resultList.Message = ex.Message;
                        return resultList;
                    }

                    if (resultList.IsSuccess)
                    {
                        resultList.Message = "Docuement Uploaded Successfully";
                    }
                    else
                    {
                        resultList.Message = "Something went wrong !!";
                    }
                    return resultList;
                }
                else
                {
                    resultList.Message = errors.ToString();
                    resultList.IsSuccess = false;
                    return resultList;
                }
            }
            else
            {
                resultList.Message = "No data found to upload";
                resultList.IsSuccess = false;
                return resultList;
            }
        }


        public Result<DataTable> UploadBoardOfDirectorsData(AttachmentDetails attachmentDetails, DataTable dtBoardOfDirectorRecords)
        {
            var resultList = new Result<DataTable>();
            DataRow row1 = dtBoardOfDirectorRecords.Rows[0];
            DataRow row2 = dtBoardOfDirectorRecords.Rows[1];
            DataRow row3 = dtBoardOfDirectorRecords.Rows[2];
            dtBoardOfDirectorRecords.Rows.Remove(row1);
            dtBoardOfDirectorRecords.Rows.Remove(row2);
            dtBoardOfDirectorRecords.Rows.Remove(row3);
            List<BoardOfDirectorDetails> BoardOfDirectorDetailsList = new List<BoardOfDirectorDetails>();
            StringBuilder errors = new StringBuilder();

            if (dtBoardOfDirectorRecords.Rows.Count > 1)
            {
                for (var i = 0; i < dtBoardOfDirectorRecords.Rows.Count; i++)
                {
                    try
                    {
                        var isEmpty = dtBoardOfDirectorRecords.Rows[i].ItemArray.All(c => c is DBNull);
                        if (!isEmpty)
                        {
                            BoardOfDirectorDetails BoardOfDirector = new BoardOfDirectorDetails
                            {
                                BodName = dtBoardOfDirectorRecords.Rows[i].ItemArray[0].ToString(),
                                Gender = dtBoardOfDirectorRecords.Rows[i].ItemArray[1].ToString(),
                                SocialCategory = dtBoardOfDirectorRecords.Rows[i].ItemArray[2].ToString(),
                                LandHolding = dtBoardOfDirectorRecords.Rows[i].ItemArray[3].ToString(),
                                Tenants = dtBoardOfDirectorRecords.Rows[i].ItemArray[4].ToString(),
                                LandLease = dtBoardOfDirectorRecords.Rows[i].ItemArray[5].ToString(),
                                Designation = dtBoardOfDirectorRecords.Rows[i].ItemArray[6].ToString(),
                                Education = dtBoardOfDirectorRecords.Rows[i].ItemArray[7].ToString(),
                                PanNo = dtBoardOfDirectorRecords.Rows[i].ItemArray[8].ToString(),
                                AadharNo = dtBoardOfDirectorRecords.Rows[i].ItemArray[9].ToString(),
                                MobileNo = dtBoardOfDirectorRecords.Rows[i].ItemArray[10].ToString(),
                                Command = dtBoardOfDirectorRecords.Rows[i].ItemArray[11].ToString(),
                                NumberOfWomenBodsWithSignature = dtBoardOfDirectorRecords.Rows[i].ItemArray[12].ToString(),
                                extractBelongsToWomen = dtBoardOfDirectorRecords.Rows[i].ItemArray[13].ToString(),
                                LandDetails = dtBoardOfDirectorRecords.Rows[i].ItemArray[14].ToString(),
                                IsActive = true,
                                CreatedBy = attachmentDetails.UserId,
                                CreatedOn = DateTime.Now,
                                ModifiedBy = attachmentDetails.UserId,
                                ModifiedOn = DateTime.Now
                            };
                            BoardOfDirectorDetailsList.Add(BoardOfDirector);
                        }
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), null, null);
                        resultList.Message = ex.Message;
                        resultList.IsSuccess = false;
                        return resultList;
                    }
                }

                for (int i = 0; i < BoardOfDirectorDetailsList.Count; i++)
                {
                    if (string.IsNullOrEmpty(BoardOfDirectorDetailsList[i].MobileNo) || !BoardOfDirectorDetailsList[i].MobileNo.All(char.IsDigit) || BoardOfDirectorDetailsList[i].MobileNo.Length != 10)
                    {
                        errors.Append("Please enter valid mobile number at line No. " + (i + 4) + "<br/>");
                    }

                    if (string.IsNullOrEmpty(BoardOfDirectorDetailsList[i].AadharNo) || !BoardOfDirectorDetailsList[i].AadharNo.All(char.IsDigit) || BoardOfDirectorDetailsList[i].AadharNo.Length != 12)
                    {
                        errors.Append("Please enter a valid Aadhar number at line No. " + (i + 4) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(BoardOfDirectorDetailsList[i].PanNo) ||
                        BoardOfDirectorDetailsList[i].PanNo.Length != 10 ||
                        !BoardOfDirectorDetailsList[i].PanNo.Substring(0, 5).All(char.IsLetter) ||
                        !BoardOfDirectorDetailsList[i].PanNo.Substring(5, 4).All(char.IsDigit) ||
                        !char.IsLetter(BoardOfDirectorDetailsList[i].PanNo[9]))
                    {
                        errors.Append("Please enter a valid PAN number at line No. " + (i + 4) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(BoardOfDirectorDetailsList[i].LandHolding) || !decimal.TryParse(BoardOfDirectorDetailsList[i].LandHolding, out _))
                    {
                        errors.Append("Please enter valid LandHolding at line No. " + (i + 4) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(BoardOfDirectorDetailsList[i].Tenants) || !decimal.TryParse(BoardOfDirectorDetailsList[i].Tenants, out _))
                    {
                        errors.Append("Please enter valid Tenants at line No. " + (i + 4) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(BoardOfDirectorDetailsList[i].LandLease) || !decimal.TryParse(BoardOfDirectorDetailsList[i].LandLease, out _))
                    {
                        errors.Append("Please enter valid LandLease at line No. " + (i + 4) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(BoardOfDirectorDetailsList[i].NumberOfWomenBodsWithSignature) || !decimal.TryParse(BoardOfDirectorDetailsList[i].NumberOfWomenBodsWithSignature, out _))
                    {
                        errors.Append("Please enter valid Number Of Women Bods With Signature at line No. " + (i + 4) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(BoardOfDirectorDetailsList[i].LandDetails) || !decimal.TryParse(BoardOfDirectorDetailsList[i].LandDetails, out _))
                    {
                        errors.Append("Please enter valid Land Details at line No. " + (i + 4) + "<br/>");
                    }

                }

                if (errors.Length == 0)
                {
                    var param = new List<NpgsqlParameter>();

                    try
                    {
                        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                        if (attachmentDetails.UserId != null)
                            param.Add(_baseRepository.PrepareCommand("@p_boardofdirectordetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(BoardOfDirectorDetailsList)));

                        if (attachmentDetails.UserId != null)
                            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, attachmentDetails.UserId));

                        resultList = _resultListDI.InsertUpdateResult("cbo.fninsertupdateboardofdirectordetails", param);
                    }
                    catch (Exception ex)
                    {
                        resultList.Message = ex.Message;
                        return resultList;
                    }

                    if (resultList.IsSuccess)
                    {
                        resultList.Message = "Docuement Uploaded Successfully";
                    }
                    else
                    {
                        resultList.Message = "Something went wrong !!";
                    }
                    return resultList;
                }
                else
                {
                    resultList.Message = errors.ToString();
                    resultList.IsSuccess = false;
                    return resultList;
                }
            }
            else
            {
                resultList.Message = "No data found to upload";
                resultList.IsSuccess = false;
                return resultList;
            }
        }

        public Result<DataTable> DeleteShareholder(ShareholderOrBoDModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                if (obj.ModifiedBy != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ModifiedBy));
                param.Add(_baseRepository.PrepareCommand("@p_shareholderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("cbo.fninsertupdateshareholderdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteBoardOfDirector(ShareholderOrBoDModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                if (obj.ModifiedBy != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ModifiedBy));
                param.Add(_baseRepository.PrepareCommand("@p_boardofdirectorid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("cbo.fninsertupdateboardofdirectordetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetCboProposalsanctionDetails(string id)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_cbo_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, id));

                resultList = _resultListDI.SelectResult("cbo.fngetcboproposalsanctiondetails", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public async Task<Result<string>> ReadBankAccountStatementFiles()
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            MailMetadata mailMetadata = new MailMetadata();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                string email = Constant.EmailSettings.CBOSmartMisEmailId;
                string password = Constant.EmailSettings.CBOSmartMisPassword;
                string host = Constant.EmailSettings.ImapServer;
                int port = Convert.ToInt32(Constant.EmailSettings.ImapPort);
                var downloadFolder = Path.Combine(_hostingEnvironment.WebRootPath, "CBOAttachments/CBOBankAccountStatements");
                var newFolderPath = string.Empty;

                using (var client = new ImapClient())
                {
                    client.Connect(host, port, true);
                    client.Authenticate(email, password);

                    var inbox = client.Inbox;
                    inbox.Open(MailKit.FolderAccess.ReadOnly);

                    var query = SearchQuery.SubjectContains("Accounts Summary");
                    var results = inbox.Search(query);

                    var fifteenDaysAgo = DateTime.Now.AddDays(-15);
                    var metaDataListResult = await GetMailMetaDataList();

                    if (!metaDataListResult.IsSuccess)
                    {
                        resultList.Message = metaDataListResult.Message;
                        resultList.Exception = metaDataListResult.Exception;
                        resultList.IsSuccess = metaDataListResult.IsSuccess;
                        resultList.RowCount = 0; // Here RowCount is used as Mail Metadata Id
                        return resultList;
                    }

                    List<MailMetadata> mailMetaDataList = metaDataListResult.Data;

                    foreach (var uniqueId in results)
                    {
                        var message = inbox.GetMessage(uniqueId);

                        var hasExcelAttachment = message.Attachments.OfType<MimePart>()
                            .Any(attachment => attachment.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase) ||
                            attachment.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ||
                            attachment.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)
                        );
                        var senderEmail = message.From.Mailboxes.FirstOrDefault()?.Address ?? "unknown_sender";

                        var isExistingEmail = mailMetaDataList.Any(m=> m.MailUniqueId ==uniqueId.Id && m.MailDate.Date == message.Date.Date && m.SenderEmail == senderEmail);

                        if (hasExcelAttachment && (message.Date.DateTime >= fifteenDaysAgo) && !isExistingEmail)
                        {
                            #region InsertMailMetaData

                            var mailMetadataToInsert = new MailMetadata()
                            {
                                MailUniqueId = Convert.ToInt32(uniqueId.Id),
                                SenderEmail = senderEmail,
                                MailDate = Convert.ToDateTime(message.Date.DateTime),
                                Subject = message.Subject
                            };

                            var mailMetaDataResult = await InsertMailMetaData(mailMetadataToInsert); // returns MailMetaDataId of inserted record
                            if (!mailMetaDataResult.IsSuccess)
                            {
                                resultList.Message = mailMetaDataResult.Message;
                                resultList.Exception = mailMetaDataResult.Exception;
                                resultList.IsSuccess = mailMetaDataResult.IsSuccess;
                                resultList.RowCount = -1; // Here RowCount is used as Mail Metadata Id
                                return resultList;
                            }
                            var mapResult = await MapDataTableToMailMetadata(mailMetaDataResult.Data);

                            if (!mapResult.IsSuccess)
                            {
                                resultList.Message = mapResult.Message;
                                resultList.Exception = mapResult.Exception;
                                resultList.IsSuccess = mapResult.IsSuccess;
                                resultList.RowCount = mapResult.Data.Id; // Here RowCount is used as Mail Metadata Id
                                return resultList;
                            }
                            mailMetadata = mapResult.Data;
                            #endregion

                            var mailDate = message.Date.DateTime.ToString("dd_MM_yyyy");
                            var newFolderName = $"{mailDate}_{uniqueId.Id}_{senderEmail}";
                            newFolderPath = Path.Combine(downloadFolder, newFolderName);
                            Directory.CreateDirectory(newFolderPath);

                            // Process and save Excel file attachments
                            foreach (var attachment in message.Attachments.OfType<MimePart>())
                            {
                                if (attachment.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase) ||
                                    attachment.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ||
                                    attachment.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                                {
                                    var filePath = Path.Combine(newFolderPath, attachment.FileName);
                                    using (var stream = File.Create(filePath))
                                    {
                                        attachment.Content.DecodeTo(stream);
                                    }
                                }
                            }
                            var insertBankStatementResult = await InsertCBOBankAccountSatementDetails(newFolderPath, mailMetadata.Id); // It will insert cbo statements data from all Excel files of single mail 
                            if (!insertBankStatementResult.IsSuccess)
                            {
                                client.Disconnect(true);
                                resultList.Message = insertBankStatementResult.Message;
                                resultList.Exception = insertBankStatementResult.Exception;
                                resultList.IsSuccess = insertBankStatementResult.IsSuccess;
                                resultList.RowCount = mailMetadata.Id; // Here RowCount is used as Mail Metadata Id
                                return resultList;
                            }
                        }
                    }
                    client.Disconnect(true);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, string.Empty);
                resultList.Message = "Error occured while fetching Bank account statement files from email, " + ex.Message;
                resultList.Exception = ex.InnerException;
                resultList.IsSuccess = false;
                resultList.RowCount = mailMetadata.Id; // Here RowCount is used as Mail Metadata Id
                return resultList;
            }
            resultList.IsSuccess = true;
            resultList.RowCount = mailMetadata.Id;
            return resultList;
        }

        public async Task<Result<DataTable>> InsertCBOBankAccountSatementDetails(string folderPath, int mailMetadataId)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var allCBOBankAccountStatementDetails = new List<CBOBankAccountStatementModel>();
            try
            {
                var excelProcessResult = await ProcessExcelFiles(folderPath, mailMetadataId); // It will process Excel files of single mail 
                if (!excelProcessResult.IsSuccess)
                {
                    resultList.Message = excelProcessResult.Message;
                    resultList.Exception = excelProcessResult.Exception;
                    resultList.IsSuccess = excelProcessResult.IsSuccess;
                    return resultList;
                }
                allCBOBankAccountStatementDetails = excelProcessResult.Data;
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1)); // 1 fro insert
                param.Add(_baseRepository.PrepareCommand("@p_allcbobankaccountstatements", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, allCBOBankAccountStatementDetails));

                resultList = _resultListDI.InsertUpdateResult("cbo.fncbobankaccountstatementcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, string.Empty);
                resultList.Message = "Error occured while Insert CBO Bank account satements , " + ex.Message;
                resultList.Exception = ex.InnerException;
                resultList.IsSuccess = false;
                return resultList;
            }
            return resultList;
        }
        public async Task<Result<List<CBOBankAccountStatementModel>>> ProcessExcelFiles(string folderPath, int mailMetadataId)
        {
            var resultList = new Result<List<CBOBankAccountStatementModel>>();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var excelFiles = Directory.GetFiles(folderPath, "*.xls")
                                .Concat(Directory.GetFiles(folderPath, "*.xlsx"))
                                .Concat(Directory.GetFiles(folderPath, "*.csv"))
                                .ToList();

                var allCBOBankAccountStatementDetails = new List<CBOBankAccountStatementModel>();
                var cboBankStatementDetails = new List<CBOBankAccountStatementModel>();

                //var accountFilesDict = new Dictionary<string, string>();  // Dictionary<accountNumber, filePath>

                //foreach (var file in excelFiles)
                //{
                //    var accountNumber = await GetAccountNumberFromFileName(file);
                //    if (accountNumber != null)
                //    {
                //        accountFilesDict[accountNumber] = file;
                //    }
                //}
                //var temp = accountFilesDict.Keys.ToList();
                //var tempA = JSON.stringify(temp);

                //var CBOUserDetailsResult = await GetCBODetailsByBankAccountNumber(accountFilesDict.Keys.ToList());
                //List<CBOUserDetails> cboUserDetails = CBOUserDetailsResult.Data;


                //var userDetailsDict = cboUserDetails.ToDictionary(u => u.BankAccountNumber);
                //var userDetailsDict = cboUserDetails
                //                        .GroupBy(u => u.BankAccountNumber)
                //                        .ToDictionary(g => g.Key, g => g.First());

                //foreach (var accountFile in accountFilesDict)
                //{
                //    var accountNumber = accountFile.Key;
                //    var file = accountFile.Value;

                //    var cboUser1 = cboUserDetails.FirstOrDefault(u => u.BankAccountNumber == accountNumber);

                //    if (userDetailsDict.TryGetValue(accountNumber, out var cboUser))
                //    {
                //        var cboBankStatementDetails = await ReadExcelFile(file, cboUser.UserId, mailMetadataId);
                //        allCBOBankAccountStatementDetails.AddRange(cboBankStatementDetails);
                //    }
                //}

                foreach (var file in excelFiles)
                {
                    var cboBankStatementDetailsResult = await ReadExcelFile(file, mailMetadataId);
                    if (!cboBankStatementDetailsResult.IsSuccess)
                    {
                        resultList.Message = cboBankStatementDetailsResult.Message;
                        resultList.Exception = cboBankStatementDetailsResult.Exception;
                        resultList.IsSuccess = cboBankStatementDetailsResult.IsSuccess;
                        return resultList;
                    }

                    cboBankStatementDetails = cboBankStatementDetailsResult.Data;
                    allCBOBankAccountStatementDetails.AddRange(cboBankStatementDetails);
                }
                resultList.Data = allCBOBankAccountStatementDetails;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, string.Empty);
                resultList.Message = "Error occured while Processing Excel files, " + ex.Message;
                resultList.Exception = ex.InnerException;
                resultList.IsSuccess = false;
                return resultList;
            }
            resultList.IsSuccess = true;
            resultList.RowCount = mailMetadataId; // Here RowCount is used as Mail Metadata Id
            return resultList;
        }

        private async Task<Result<List<CBOBankAccountStatementModel>>> ReadExcelFile(string filePath, int mailMetaDataId)
        {
            var resultList = new Result<List<CBOBankAccountStatementModel>>();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var bankAccountStatementDetails = new List<CBOBankAccountStatementModel>();
            try
            {
                DataSet dsexcelRecords = new DataSet();
                IExcelDataReader reader = null;

                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                FileStream FileStream = System.IO.File.Open(filePath, FileMode.Open, FileAccess.Read);

                if (filePath.EndsWith(".xls") || filePath.EndsWith(".xlsx") || filePath.EndsWith(".csv"))
                {
                    try
                    {
                        reader = ExcelReaderFactory.CreateBinaryReader(FileStream); // Attempt to create binary reader
                    }
                    catch (ExcelDataReader.Exceptions.HeaderException) // If it fails, it might be an Open XML file
                    {
                        FileStream.Position = 0; // Reset stream position
                        reader = ExcelReaderFactory.CreateOpenXmlReader(FileStream);
                    }
                }
                dsexcelRecords = reader.AsDataSet();
                reader.Close();

                if (dsexcelRecords != null && dsexcelRecords.Tables.Count > 0)
                {
                    DataTable dataTable = dsexcelRecords.Tables[0];
                    DataRow row1 = dataTable.Rows[0];
                    dataTable.Rows.Remove(row1);
                    StringBuilder errors = new StringBuilder();

                    if (dataTable.Rows.Count > 1)
                    {
                        for (var i = 0; i < dataTable.Rows.Count; i++)
                        {
                            var isEmpty = dataTable.Rows[i].ItemArray.All(c => c is DBNull);
                            if (!isEmpty)
                            {
                                CBOBankAccountStatementModel cboBankAccountStatement = new CBOBankAccountStatementModel
                                {
                                    ActNo = Convert.ToString(dataTable.Rows[i].ItemArray[0]),
                                    ActName = Convert.ToString(dataTable.Rows[i].ItemArray[1]),
                                    ActTranDate = Convert.ToString(dataTable.Rows[i].ItemArray[2]),
                                    Branch = Convert.ToString(dataTable.Rows[i].ItemArray[3]),
                                    ChequeNo = Convert.ToString(dataTable.Rows[i].ItemArray[4]),
                                    CrAmt = Convert.ToString(dataTable.Rows[i].ItemArray[5]),
                                    DrAmt = Convert.ToString(dataTable.Rows[i].ItemArray[6]),
                                    Balance = Convert.ToString(dataTable.Rows[i].ItemArray[7]),
                                    BrName = Convert.ToString(dataTable.Rows[i].ItemArray[8]),
                                    Zone = Convert.ToString(dataTable.Rows[i].ItemArray[9]),
                                    MailMetaDataId = mailMetaDataId,
                                    IsActive = true,
                                    CreatedOn = DateTime.Now,
                                    ModifiedOn = DateTime.Now
                                };
                                bankAccountStatementDetails.Add(cboBankAccountStatement);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, string.Empty);
                resultList.Message = "Error occured while Reading Excel files, " + ex.Message;
                resultList.Exception = ex.InnerException;
                resultList.IsSuccess = false;
                return resultList;
            }
            resultList.Data = bankAccountStatementDetails;
            resultList.IsSuccess = true;
            return resultList;
        }

        public async Task<Result<DataTable>> InsertMailMetaData(MailMetadata mailMetadata)
        {
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(mailMetadata);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1)); // check 1 for insert
                param.Add(_baseRepository.PrepareCommand("@p_mailuniqueid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, mailMetadata.MailUniqueId));
                if (mailMetadata.SenderEmail != null)
                    param.Add(_baseRepository.PrepareCommand("@p_senderemail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, mailMetadata.SenderEmail));
                if (mailMetadata.MailDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_maildate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, mailMetadata.MailDate));
                if (mailMetadata.Subject != null)
                    param.Add(_baseRepository.PrepareCommand("@p_subject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, mailMetadata.Subject));
                resultList = _resultListDI.InsertUpdateResult("cbo.fnmailmetadatacrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }
            return resultList;
        }

        public async Task<Result<DataTable>> UpdateMailMetaData(MailMetadata mailMetadata)
        {
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(mailMetadata);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1)); // check 1 for insert
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, mailMetadata.Id));
                param.Add(_baseRepository.PrepareCommand("@p_mailuniqueid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, mailMetadata.MailUniqueId));
                if (mailMetadata.SenderEmail != null)
                    param.Add(_baseRepository.PrepareCommand("@p_senderemail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, mailMetadata.SenderEmail));
                if (mailMetadata.MailDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_maildate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, mailMetadata.MailDate));
                if (mailMetadata.Subject != null)
                    param.Add(_baseRepository.PrepareCommand("@p_subject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, mailMetadata.Subject));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, mailMetadata.IsActive));
                resultList = _resultListDI.InsertUpdateResult("cbo.fnmailmetadatacrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = "Error occured while Update Mail MetaData status, " + ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }
            resultList.Message = "Error occured while Update Mail MetaData status, " + resultList.Message;
            return resultList;
        }

        private async Task<string> GetAccountNumberFromFileName(string filePath)
        {
            var fileName = Path.GetFileNameWithoutExtension(filePath);
            return fileName.Trim().ToString();
        }

        private async Task<Result<List<CBOUserDetails>>> GetCBODetailsByBankAccountNumber(List<string> accountnumbers)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<List<CBOUserDetails>>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_accountnumbers", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, accountnumbers));

                resultList = _resultListDI.SelectResultToModel<CBOUserDetails>("cbo.fngetcbodetailsbybankaccountnumber", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }
            return resultList;
        }

        public async Task<Result<List<MailMetadata>>> GetMailMetaDataList()
        {
            var resultList = new Result<List<MailMetadata>>();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0)); // check 0 for Get

                resultList = _resultListDI.SelectResultToModel<MailMetadata>("cbo.fnmailmetadatacrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, string.Empty);
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }
            return resultList;
        }

        public async Task<Result<string>> GetCBOBankAccountSatementDetails(CBOBankStatementModel cboBankStatementModel)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0)); // 0 for select
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, cboBankStatementModel.UserId));
                if (cboBankStatementModel.FromDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, cboBankStatementModel.FromDate));
                if (cboBankStatementModel.ToDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, cboBankStatementModel.ToDate));

                resultList = await _resultListDI.SelectResultAsync("cbo.fncbobankaccountstatementcrud", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }
            return resultList;
        }

        public async Task<Result<MailMetadata>> MapDataTableToMailMetadata(DataTable dataTable)
        {
            var resultList = new Result<MailMetadata>();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    resultList.Message = "Error occured while mapping mail metadata";
                    resultList.IsSuccess = false;
                    return resultList;
                }

                var row = dataTable.Rows[0];
                var mailMetadata = new MailMetadata
                {
                    Id = Convert.ToInt32(row["id"]),
                    MailUniqueId = Convert.ToInt32(row["mailuniqueid"]),
                    SenderEmail = row["senderemail"].ToString(),
                    MailDate = Convert.ToDateTime(row["maildate"]),
                    Subject = row["subject"].ToString(),
                    IsActive = Convert.ToBoolean(row["isactive"]),
                    CreatedOn = Convert.ToDateTime(row["createdon"]),
                    ModifiedOn = Convert.ToDateTime(row["modifiedon"])
                };
                resultList.IsSuccess = true;
                resultList.Message = string.Empty;
                resultList.Data = mailMetadata;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, string.Empty);
                resultList.Message = "Error occured while mapping mail metadata, " + ex.Message;
                resultList.Exception = ex.InnerException;
                resultList.IsSuccess = false;
                return resultList;
            }
            resultList.IsSuccess = true;
            return resultList;
        }

        public Result<string> GetCBODetailsByCBONumberOrId(cbodetails obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (!string.IsNullOrEmpty(obj.cbonumber))
                {
                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                }
                if (!string.IsNullOrEmpty(obj.userid))
                {
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                }

                resultList = _resultListDI.SelectResult("cbo.fngetcbodetailsbycbonumberorid", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }


        public Result<string> GetProjectImplementationReportDetails(ProjectImplementationReportModel obj, string authToken)
        {
            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.districtid);
            }
            int diudistrictid = 0;
            if (obj.role.ToLower() == "diu")
            {
                diudistrictid = Convert.ToInt32(districts);
                obj.diuid = diudistrictid;
            }
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                //if (obj.districtid != null)
                //param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.startyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.startyear));
                if (obj.endyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_endyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.endyear));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.diuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));

                resultList = _resultListDI.SelectResult("cbo.fngetcboprojectimplementationplandetailsreport", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetProjectImplementationReportCBODetails(ProjectImplementationReportModel obj, string authToken)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.startyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.startyear));
                if (obj.endyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_endyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.endyear));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.diuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                if (obj.rowid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_rowid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.rowid));
                if(obj.columnname != null)
                    param.Add(_baseRepository.PrepareCommand("@p_columnname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.columnname));
                param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));

                resultList = _resultListDI.SelectResult("cbo.fngetcboprojectimplementationplandetailsreport_cbo", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<DataTable> getDIUListDetails(DIUDropdown obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.riuidlist != null && obj.riuidlist != string.Empty)
                    param.Add(_baseRepository.PrepareCommand("@p_riuidlist", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riuidlist));
                if (obj.role != null)
                    param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));
                if (obj.userid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                resultList = _resultListDI.InsertUpdateResult("cbo.fngetdiudetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetCBOLevelProjectImplementationReportDetails(ProjectImplementationReportModel obj, string authToken)
        {
            //string districts = Convert.ToString(obj.districtid);
            //if (string.IsNullOrEmpty(districts) || districts == "0")
            //{
            //    var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();
            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }
            //    districts = string.Join(",", districtList);
            //}
            //else
            //{
            //    districts = Convert.ToString(obj.districtid);
            //}
            //int diudistrictid = 0;
            //if (obj.role.ToLower() == "diu")
            //{
            //    diudistrictid = Convert.ToInt32(districts);
            //    obj.diuid = diudistrictid;
            //}
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.startyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.startyear));
                if (obj.endyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_endyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.endyear));
                //if (obj.riuid != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                //if (obj.diuid != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
                param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                resultList = _resultListDI.SelectResult("cbo.fngetcbolevelprojectimplementationplandetailsreport", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> GetProcurementTednerComponentDetails(ProcurementTenderComponentDetails obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            //var resultList = new Result<DataTable>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.checkid));
                param.Add(_baseRepository.PrepareCommand("@p_componentsid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.componentsid));
                if (obj.procurementheaderid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_procurementheaderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementheaderid));
                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                //resultList = _resultListDI.InsertUpdateResult("cbo.fngetkpireportdata", param);
                resultList = _resultListDI.SelectResult("cbo.fngetprocurementtendercomponentdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetProcurementCBOFormForwardDetaildata(CBOFormActionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_loginroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role_id));
            param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.level_id)));
            param.Add(_baseRepository.PrepareCommand("@p_procurementheaderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.procurementheaderid)));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.flag)));

            var resultList = _resultListDI.SelectResult("cbo.fngetprocurementcboformleveldetail", param);
            return resultList;
        }
        public Result<DataTable> GetProcurementDistrictWiseCBOReport(ProcurementDistrictWiseCBOReport obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                if (!string.IsNullOrEmpty(obj.riu))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu));
                if (!string.IsNullOrEmpty(obj.diu))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.diu));
                if (!string.IsNullOrEmpty(obj.piu))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
                resultList = _resultListDI.InsertUpdateResult("cbo.fngetprocurementdistrictwisecboreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetCboDetailsforTraining(cbodetails obj, string authToken)
        {
            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));

            if (obj.check == 0)
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));

            if (obj.cbonumber != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbodetailsfortraining", param);
            return resultList;
        }

        public Result<string> GetCboformlistDetails(cbodetails obj, string authToken)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            var resultList = _resultListDI.SelectResult("cbo.fngetcbodetailsfortraining", param);
            return resultList;
        }

        #region CBO application Checklist
        public Result<string> GetCBOApplicationCheckList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("cbo.fncrudcboapplicationchecklist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetTurnoverfrombusinessList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("cbo.fncrudturnoverfrombusiness", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> DeleteTurnoverfrombusinessList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("cbo.fncrudturnoverfrombusiness", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetCBOAgriculturalproducedetailsList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("cbo.fncrudcboagriculturalproducedetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> DeleteCBOAgriculturalproducedetailsList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("cbo.fncrudcboagriculturalproducedetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateCBOApplicationCheckList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_nameofcboaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.nameofcboaddress));
                param.Add(_baseRepository.PrepareCommand("@p_responsiblepersonname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.responsiblepersonname));
                param.Add(_baseRepository.PrepareCommand("@p_subprojecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subprojecttype));
                if (obj.legalregistrationact != null)
                    param.Add(_baseRepository.PrepareCommand("@p_legalregistrationact", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.legalregistrationact));
                param.Add(_baseRepository.PrepareCommand("@p_cboregistrationnumberanddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboregistrationnumberanddate));
                param.Add(_baseRepository.PrepareCommand("@p_isaspercriteria", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isaspercriteria));
                param.Add(_baseRepository.PrepareCommand("@p_personalfarmer", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.personalfarmer));
                param.Add(_baseRepository.PrepareCommand("@p_othersfarmermanufacturer", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.othersfarmermanufacturer));
                param.Add(_baseRepository.PrepareCommand("@p_savingsgroup", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.savingsgroup));
                param.Add(_baseRepository.PrepareCommand("@p_isaspercriteriacboshareholders", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isaspercriteriacboshareholders));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_rupes", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.rupes));
                param.Add(_baseRepository.PrepareCommand("@p_isaspercriteriaofcbsturnover", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isaspercriteriaofcbsturnover));
                if (obj.buyernameandcontactdetails != null)
                    param.Add(_baseRepository.PrepareCommand("@p_buyernameandcontactdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.buyernameandcontactdetails));
                param.Add(_baseRepository.PrepareCommand("@p_buyerregardingtrustworthiness", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.buyerregardingtrustworthiness));
                if (obj.isbuyeroftogethernessagreement != null)
                    param.Add(_baseRepository.PrepareCommand("@p_isbuyeroftogethernessagreement", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isbuyeroftogethernessagreement));
                if (obj.marketcontactgrowthcase1 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_marketcontactgrowthcase1", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.marketcontactgrowthcase1));
                if (obj.marketcontactgrowthcase2 != null)
                    param.Add(_baseRepository.PrepareCommand("@p_marketcontactgrowthcase2", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.marketcontactgrowthcase2));
                if (obj.marketcontactgrowthcase2details != null)
                    param.Add(_baseRepository.PrepareCommand("@p_marketcontactgrowthcase2details", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.marketcontactgrowthcase2details));
                param.Add(_baseRepository.PrepareCommand("@p_isinstitutiontrueinsenseallofshareholders", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isinstitutiontrueinsenseallofshareholders));
                param.Add(_baseRepository.PrepareCommand("@p_regionalvisitbygivingbycbo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.regionalvisitbygivingbycbo));
                param.Add(_baseRepository.PrepareCommand("@p_recommenddoneaccordingtocbo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.recommenddoneaccordingtocbo));
                if (obj.uploaddocument != null)
                    param.Add(_baseRepository.PrepareCommand("@p_uploaddocument", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.uploaddocument));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.turnoverfromBusinessModels != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_turnoverfrombusinessdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.turnoverfromBusinessModels)));
                }
                if (obj.cboAgriculturalProduceDetailsModels != null)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_cboagriculturalproducedetailsdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.cboAgriculturalProduceDetailsModels)));
                }
                if (obj.roccertificatedoc != null)
                    param.Add(_baseRepository.PrepareCommand("@p_roccertificatedoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roccertificatedoc));
                if (obj.cscertificatedoc != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cscertificatedoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cscertificatedoc));
                if (obj.auditreportdoc != null)
                    param.Add(_baseRepository.PrepareCommand("@p_auditreportdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditreportdoc));
                if (obj.moucopydoc != null)
                    param.Add(_baseRepository.PrepareCommand("@p_moucopydoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.moucopydoc));
                resultList = _resultListDI.InsertUpdateResult("cbo.fncrudcboapplicationchecklist", param);
                return resultList;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
        }

        public Result<string> GetTurnoverfromBusiness(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("cbo.fncrudturnoverfrombusiness", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        #endregion
        public Result<string> GetESlipDefaultCBODetails(CBOCommonDetails obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            var resultList = _resultListDI.SelectResult("cbo.fngeteslipdefaultcbodetails", param);
            return resultList;
        }
        public Result<string> getESlipPaymentofNature()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            var resultList = _resultListDI.SelectResult("cbo.fngetpaymentofnaturemaster", param);
            return resultList;
        }
        public Result<string> GetESlipTenderListData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                resultList = _resultListDI.SelectResult("CBO.fngetprocurementtenderdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> saveESlipDetails(EslipModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
                param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboname));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                if (obj.districtname != null)
                    param.Add(_baseRepository.PrepareCommand("@p_districtname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.districtname));
                param.Add(_baseRepository.PrepareCommand("@p_workstartdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, Convert.ToDateTime(obj.workstartdate)));
                if (obj.isloancase != null)
                    param.Add(_baseRepository.PrepareCommand("@p_isloancase", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isloancase));
                if (obj.bankname != null)
                    param.Add(_baseRepository.PrepareCommand("@p_bankname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bankname));
                if (obj.branchname != null)
                    param.Add(_baseRepository.PrepareCommand("@p_branchname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.branchname));
                if (obj.loanamount != null)
                    param.Add(_baseRepository.PrepareCommand("@p_loanamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.loanamount));
                if (obj.currentaccountnumber != null)
                    param.Add(_baseRepository.PrepareCommand("@p_currentaccountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.currentaccountnumber));
                if (obj.loanaccountnumber != null)
                    param.Add(_baseRepository.PrepareCommand("@p_loanaccountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loanaccountnumber));

                param.Add(_baseRepository.PrepareCommand("@p_paymentforid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.paymentforid));
                if (obj.vendorname != null)
                    param.Add(_baseRepository.PrepareCommand("@p_vendorname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.vendorname));
                if (obj.gstnumber != null)
                    param.Add(_baseRepository.PrepareCommand("@p_gstnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.gstnumber));
                if (obj.billno != null)
                    param.Add(_baseRepository.PrepareCommand("@p_billno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.billno));
                if (obj.billdate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_billdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.billdate));
                param.Add(_baseRepository.PrepareCommand("@p_basic", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.basic));
                param.Add(_baseRepository.PrepareCommand("@p_gst", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.gst));
                param.Add(_baseRepository.PrepareCommand("@p_cgst", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.cgst));
                param.Add(_baseRepository.PrepareCommand("@p_sgst", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.sgst));
                param.Add(_baseRepository.PrepareCommand("@p_totalbillamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.totalbillamount));
                param.Add(_baseRepository.PrepareCommand("@p_paymentnature", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.paymentnature));
                if (obj.otherpaymentdescription != null)
                    param.Add(_baseRepository.PrepareCommand("@p_otherpaymentdescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.otherpaymentdescription));
                param.Add(_baseRepository.PrepareCommand("@p_tenderid", NpgsqlTypes.NpgsqlDbType.Bigint, ParameterDirection.Input, obj.tenderid));
                param.Add(_baseRepository.PrepareCommand("@p_tendercost", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.tendercost));
                param.Add(_baseRepository.PrepareCommand("@p_totalcost", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.totalcost));
                param.Add(_baseRepository.PrepareCommand("@p_amountspent", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.amountspent));
                param.Add(_baseRepository.PrepareCommand("@p_balanceamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.balanceamount));
                if (obj.sec94j94c != null)
                    param.Add(_baseRepository.PrepareCommand("@p_sec94j94c", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sec94j94c));
                param.Add(_baseRepository.PrepareCommand("@p_tdsamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.tdsamount));
                param.Add(_baseRepository.PrepareCommand("@p_labourcess", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.labourcess));
                param.Add(_baseRepository.PrepareCommand("@p_royalty", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.royalty));
                param.Add(_baseRepository.PrepareCommand("@p_labourinsurance", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.labourinsurance));
                param.Add(_baseRepository.PrepareCommand("@p_retentions", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.retentions));
                if (obj.other != null)
                    param.Add(_baseRepository.PrepareCommand("@p_other", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.other));
                param.Add(_baseRepository.PrepareCommand("@p_otheramount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.otheramount));
                param.Add(_baseRepository.PrepareCommand("@p_netamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.netamount));
                param.Add(_baseRepository.PrepareCommand("@p_sharegrants", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.sharegrants));
                param.Add(_baseRepository.PrepareCommand("@p_sharebcloan", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.sharebcloan));
                if (obj.cbocontributionextraamount != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbocontributionextraamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.cbocontributionextraamount));
                param.Add(_baseRepository.PrepareCommand("@p_totalbreakupamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.totalbreakupamount));
                param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.statusid));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.createdby));
                if (obj.billdocattachment != null)
                    param.Add(_baseRepository.PrepareCommand("@p_billdocattachment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.billdocattachment));
                if (obj.quatationsdocattachment != null)
                    param.Add(_baseRepository.PrepareCommand("@p_quatationsdocattachment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.quatationsdocattachment));
                if (obj.senctiongrantamount != null)
                    param.Add(_baseRepository.PrepareCommand("@p_senctiongrantamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.senctiongrantamount));
                if (obj.expensesdetails != null)
                    param.Add(_baseRepository.PrepareCommand("@p_expensesdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.expensesdetails));
                if (obj.chequeno != null)
                    param.Add(_baseRepository.PrepareCommand("@p_chequeno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.chequeno));
                if (obj.vendorifsccode != null)
                    param.Add(_baseRepository.PrepareCommand("@p_vendorifsccode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.vendorifsccode));
                if (obj.vendorbankaccountnumber != null)
                    param.Add(_baseRepository.PrepareCommand("@p_vendorbankaccountnumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.vendorbankaccountnumber));
                if (obj.tenderappiedamountsharegrants != null)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderappiedamountsharegrants", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.tenderappiedamountsharegrants));
                if (obj.existingeslipnetamount != null)
                    param.Add(_baseRepository.PrepareCommand("@p_existingeslipnetamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.existingeslipnetamount));
                if (obj.sharegrantsdeductions != null)
                    param.Add(_baseRepository.PrepareCommand("@p_sharegrantsdeductions", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.sharegrantsdeductions));
                if (obj.sharebcloandeductions != null)  
                    param.Add(_baseRepository.PrepareCommand("@p_sharebcloandeductions", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.sharebcloandeductions));
                if (obj.cbocontributionextraamountdeductions != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbocontributionextraamountdeductions", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.cbocontributionextraamountdeductions));
                if (obj.totalbreakupamountdeductions != null)
                    param.Add(_baseRepository.PrepareCommand("@p_totalbreakupamountdeductions", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.totalbreakupamountdeductions));
                if (obj.isTranche4Eslip != null)
                    param.Add(_baseRepository.PrepareCommand("@p_istranche4eslip", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isTranche4Eslip));
                if(obj.isSuperUser != null)
                    param.Add(_baseRepository.PrepareCommand("@p_issuperuser", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isSuperUser));
                resultList = _resultListDI.InsertUpdateResult("cbo.fneslipmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> saveBankRealisationDate(EslipBankRealisationDateModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                if (obj.BankRealisationDate.HasValue)
                    param.Add(_baseRepository.PrepareCommand("@p_bankrealisationdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.BankRealisationDate));

                resultList = _resultListDI.InsertUpdateResult("cbo.fneslipmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }

            return resultList;
        }


        public Result<string> GetESlipDataList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                resultList = _resultListDI.SelectResult("cbo.fngetesliplistdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetEslipforView(EslipModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Bigint, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                resultList = _resultListDI.SelectResult("cbo.fneslipmastercrud", param);

                if (!string.IsNullOrEmpty(resultList.Data))
                {
                    var data = JsonConvert.DeserializeObject<List<EslipModel>>(resultList.Data);
                    var query = (from dr in data
                                 select new
                                 {
                                     id = dr.id,
                                     cbonumber = dr.cbonumber,
                                     cbouserid = dr.cbouserid,
                                     cboname = dr.cboname,
                                     districtid = dr.districtid,
                                     districtname = dr.districtname,
                                     workstartdate = dr.workstartdate,
                                     isloancase = dr.isloancase,
                                     bankname = dr.bankname,
                                     branchname = dr.branchname,
                                     loanamount = dr.loanamount,
                                     currentaccountnumber = dr.currentaccountnumber,
                                     loanaccountnumber = dr.loanaccountnumber,
                                     paymentforid = dr.paymentforid,
                                     paymentforname = dr.paymentforname,
                                     vendorname = dr.vendorname,
                                     vendorifsccode = dr.vendorifsccode,
                                     vendorbankaccountnumber = dr.vendorbankaccountnumber,
                                     gstnumber = dr.gstnumber,
                                     billno = dr.billno,
                                     billdate = dr.billdate,
                                     basic = dr.basic,
                                     gst = dr.gst,
                                     cgst = dr.cgst,
                                     sgst = dr.sgst,
                                     totalbillamount = dr.totalbillamount,
                                     paymentnature = dr.paymentnature,
                                     paymenttypename = dr.paymenttypename,
                                     otherpaymentdescription = dr.otherpaymentdescription,
                                     tenderid = dr.tenderid,
                                     tendername = dr.tendername,
                                     typeofworkid = dr.typeofworkid,
                                     typeofworkname = dr.typeofworkname,
                                     tendercost = dr.tendercost,
                                     totalcost = dr.totalcost,
                                     amountspent = dr.amountspent,
                                     balanceamount = dr.balanceamount,
                                     sec94j94c = dr.sec94j94c,
                                     tdsamount = dr.tdsamount,
                                     labourcess = dr.labourcess,
                                     royalty = dr.royalty,
                                     labourinsurance = dr.labourinsurance,
                                     retentions = dr.retentions,
                                     other = dr.other,
                                     otheramount = dr.otheramount,
                                     netamount = dr.netamount,
                                     sharegrants = dr.sharegrants,
                                     sharebcloan = dr.sharebcloan,
                                     cbocontributionextraamount = dr.cbocontributionextraamount,
                                     totalbreakupamount = dr.totalbreakupamount,
                                     statusid = dr.statusid,
                                     billdocattachment = dr.billdocattachment,
                                     quatationsdocattachment = dr.quatationsdocattachment,
                                     billdocattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(dr.billdocattachment.ToString()),
                                     quatationsdocattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(dr.quatationsdocattachment.ToString()),
                                     senctiongrantamount = dr.senctiongrantamount,
                                     barcode = BarCodeGenerator(dr.cbonumber),
                                     //barcode = "",
                                     eslipnumber = dr.eslipnumber,
                                     chequeno = dr.chequeno,
                                     expensesdetails = dr.expensesdetails,
                                     tenderappiedamountsharegrants = dr.tenderappiedamountsharegrants,
                                     existingeslipnetamount = dr.existingeslipnetamount,
                                     sharegrantsdeductions = dr.sharegrantsdeductions,
                                     sharebcloandeductions = dr.sharebcloandeductions,
                                     cbocontributionextraamountdeductions = dr.cbocontributionextraamountdeductions,
                                     totalbreakupamountdeductions = dr.totalbreakupamountdeductions,
                                     totaltranche = dr.totaltranche,
                                     totalsharegrants = dr.totalsharegrants,
                                     totaltranchecii = dr.totaltranchecii,
                                     trancheonetwoandthreetotal = dr.trancheonetwoandthreetotal,
                                     trancheoneandtwototal = dr.trancheoneandtwototal,
                                     totalsharegrantsdeductions = dr.totalsharegrantsdeductions,
                                     actualtotalsharegrants = dr.actualtotalsharegrants,
                                     actualtotalsharegrantsdeductions = dr.actualtotalsharegrantsdeductions,
                                     ispolicycompletedornot = dr.ispolicycompletedornot,
                                     reportdocument = dr.reportdocument,
                                     auditdate = dr.auditdate,
                                     auditreports = dr.auditreports,
                                     isauditbythecaappointedbytheproject = dr.isauditbythecaappointedbytheproject,
                                     eslipexpirationdate = dr.eslipexpirationdate,
                                     modifiedon = dr.modifiedon,
                                     basictotalbillamount = dr.basictotalbillamount,
                                     totalrabillamount = dr.totalrabillamount
                                 }).ToList();
                    var fd = JsonConvert.SerializeObject(query);
                    resultList.Data = fd;
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public static string BarCodeGenerator(string barcode)
        {
            int height = 40;
            int width = 80;
            string result = string.Empty;
            var barcodeWriterPixelData = new ZXing.BarcodeWriterPixelData
            {
                Format = ZXing.BarcodeFormat.CODE_39,
                Options = new QrCodeEncodingOptions
                {
                    Height = height,
                    Width = width,
                    Margin = 0
                }
            };
            var pixelData = barcodeWriterPixelData.Write(barcode);
            using (var bitmap = new Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb))
            {
                using (var memoryStream = new MemoryStream())
                {
                    var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
                    try
                    {
                        System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                    }
                    finally
                    {
                        bitmap.UnlockBits(bitmapData);
                    }
                    bitmap.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);

                    result = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(memoryStream.ToArray()));
                }
                return result;
            }
        }

        //public async Task<Result<string>> GetDownloadEslipforView(EslipModel obj)
        public async Task<string> GetDownloadEslipforView(EslipModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            var filenameurl = "";
            var filenameurlforprint = "test";
            try
            {
                filenameurlforprint = "test1";
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Bigint, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                resultList = _resultListDI.SelectResult("cbo.fneslipmastercrud", param);
                filenameurlforprint = "test2";
                if (!string.IsNullOrEmpty(resultList.Data))
                {
                    filenameurlforprint = "test3";
                    var data = JsonConvert.DeserializeObject<List<EslipModel>>(resultList.Data);
                    var query = (from dr in data
                                 select new
                                 {
                                     id = dr.id,
                                     cbonumber = dr.cbonumber,
                                     cbouserid = dr.cbouserid,
                                     cboname = dr.cboname,
                                     districtid = dr.districtid,
                                     districtname = dr.districtname,
                                     workstartdate = dr.workstartdate,
                                     isloancase = dr.isloancase,
                                     bankname = dr.bankname,
                                     branchname = dr.branchname,
                                     loanamount = dr.loanamount,
                                     currentaccountnumber = dr.currentaccountnumber,
                                     loanaccountnumber = dr.loanaccountnumber,
                                     paymentforid = dr.paymentforid,
                                     paymentforname = dr.paymentforname,
                                     vendorname = dr.vendorname,
                                     vendorifsccode = dr.vendorifsccode,
                                     vendorbankaccountnumber = dr.vendorbankaccountnumber,
                                     gstnumber = dr.gstnumber,
                                     billno = dr.billno,
                                     billdate = dr.billdate,
                                     basic = dr.basic,
                                     gst = dr.gst,
                                     cgst = dr.cgst,
                                     sgst = dr.sgst,
                                     totalbillamount = dr.totalbillamount,
                                     paymentnature = dr.paymentnature,
                                     paymenttypename = dr.paymenttypename,
                                     otherpaymentdescription = dr.otherpaymentdescription,
                                     tenderid = dr.tenderid,
                                     tendername = dr.tendername,
                                     tendercost = dr.tendercost,
                                     totalcost = dr.totalcost,
                                     amountspent = dr.amountspent,
                                     balanceamount = dr.balanceamount,
                                     sec94j94c = dr.sec94j94c,
                                     tdsamount = dr.tdsamount,
                                     labourcess = dr.labourcess,
                                     royalty = dr.royalty,
                                     labourinsurance = dr.labourinsurance,
                                     retentions = dr.retentions,
                                     other = dr.other,
                                     otheramount = dr.otheramount,
                                     netamount = dr.netamount,
                                     sharegrants = dr.sharegrants,
                                     sharebcloan = dr.sharebcloan,
                                     totalbreakupamount = dr.totalbreakupamount,
                                     statusid = dr.statusid,
                                     billdocattachment = dr.billdocattachment,
                                     quatationsdocattachment = dr.quatationsdocattachment,
                                     senctiongrantamount = dr.senctiongrantamount,
                                     barcode = BarCodeGenerator(dr.cbonumber),
                                     //barcode = "",
                                     expensesdetails = dr.expensesdetails
                                 }).ToList();
                    var fd = JsonConvert.SerializeObject(query);
                    resultList.Data = fd;

                    // read parameters from the webpage
                    //string htmlString = "<html><head><style> .textcolor{color:yellow;}</style></head><body><p class='textcolor'>Hello World from selectpdf.com.</p></body></html>";
                    //string baseUrl = "";
                    filenameurlforprint = "test31";
                    string baseUrl = Path.Combine(_hostingEnvironment.WebRootPath, "CBOAttachments");
                    filenameurlforprint = "test32";
                    StringBuilder htmlString = new StringBuilder();
                    htmlString.Append("<html>");
                    //htmlString.Append("<head> <style> .table { font-size: 13px; thead { th { background: #056839;font-size: 15px;color: #FFF;font-weight: 500;}} tbody{ th{ background: #EEF1F2; font-weight: 500; &.title{ color: #056839; background: #D4E5DC;}}}}   </style>");
                    htmlString.Append("<head> <style> .col-auto{flex:0 0 auto;width:auto} .ms-auto{margin-left:auto!important} .me-auto{margin-right:auto!important} .mx-0{margin-right:0!important;margin-left:0!important} .mb-5{margin-bottom:3rem!important} .justify-content-between{justify-content:space-between!important} .table thead th{background: #056839;font-size: 13px;color: #FFF;font-weight: 500;} .table tbody th{background: #EEF1F2;font-weight: 500; &.title{color: #056839;background: #D4E5DC;}} </style>");
                    //htmlString.Append("<style>");
                    htmlString.Append("<link rel='stylesheet' type='text/css' media='all' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>");
                    htmlString.Append("<link rel='stylesheet' type='text/css' media='all' href='https://stackpath.bootstrapcdn.com/bootstrap/4.3.1/css/bootstrap.min.css'>");
                    //htmlString.Append("</style>");
                    htmlString.Append("</head>");
                    htmlString.Append("<body>");
                    //htmlString.Append("<table class='table table-responsive table-bordered' style='margin-bottom:14%;width:100%;'> ");
                    htmlString.Append("<table class='table table-responsive table-bordered' style='width:100%;'> ");
                    htmlString.Append("<thead>");
                    htmlString.Append("<tr><th colspan='10' class='text-center'>Bank Payment Requisition Form</th></tr>");
                    htmlString.Append("</thead>");
                    htmlString.Append("<tbody>");
                    htmlString.Append("<tr style='width:50%;'>");
                    htmlString.Append("<th colspan='1' style='width:12%;'>Name of the CBO</th>");
                    htmlString.Append("<td colspan='4' style='width:13%;'>" + query[0].cboname + "</td>");
                    htmlString.Append("<th colspan='2' style='width:13%;'>District</th>");
                    htmlString.Append("<td colspan='3' style='width:12%;'>" + query[0].districtname + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr style='width:50%;'>");
                    htmlString.Append("<th colspan='1' style='width:12%;'>E-slip Generation</th>");
                    htmlString.Append("<td colspan='4' style='width:13%;'>" + query[0].workstartdate != null ? Convert.ToDateTime(query[0].workstartdate).ToString("dd/MM/yyyy") : "" + "</td>");
                    htmlString.Append("<th colspan='2' style='width:13%;'>Loan/ No Loan case</th>");
                    var isloancase = query[0].isloancase == true ? "Yes" : "No";
                    htmlString.Append("<td colspan='3' style='width:12%;'>" + isloancase + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='10' class='text-center title'>Loan taken from</th>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='1'>Bank Name</th>");
                    htmlString.Append("<td colspan='4'>" + query[0].bankname + "</td>");
                    htmlString.Append("<th colspan='2'>Branch Name</th>");
                    htmlString.Append("<td colspan='3'>" + query[0].branchname + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='1'>Loan Amount</th>");
                    htmlString.Append("<td colspan='4'>" + query[0].loanamount + "</td>");
                    htmlString.Append("<th colspan='2'>Curr Account No.</th>");
                    htmlString.Append("<td colspan='3'>" + query[0].currentaccountnumber + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='1'>Loan account No.</th>");
                    htmlString.Append("<td colspan='4'>" + query[0].loanaccountnumber + "</td>");
                    htmlString.Append("<th colspan='2'>Payment for</th>");
                    htmlString.Append("<td colspan='3'>" + query[0].paymentforname + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='10' class='text-center title'>Payment details(Optional) / Bill Details(Multi selection)</th>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th rowspan='2'>Name of the vendor</th>");
                    htmlString.Append("<th rowspan='2'>GST number (optional)</th>");
                    htmlString.Append("<th rowspan='2'>Bill No.</th>");
                    htmlString.Append("<th rowspan='2'>Bill Date</th>");
                    htmlString.Append("<th colspan='5'>Bill Amount</th>");
                    htmlString.Append("<th rowspan='2'>Nature of payment</th>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th>Basic</th>");
                    htmlString.Append("<th>IGST</th>");
                    htmlString.Append("<th>CGST</th>");
                    htmlString.Append("<th>SGST</th>");
                    htmlString.Append("<th>Total</th>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<td>" + query[0].vendorname + "</td>");
                    htmlString.Append("<td>" + query[0].gstnumber + "</td>");
                    htmlString.Append("<td>" + query[0].billno + "</td>");
                    htmlString.Append("<td>" + query[0].billdate?.ToString("dd/MM/yyyy") + "</td>");
                    htmlString.Append("<td>" + query[0].basic + "</td>");
                    htmlString.Append("<td>" + query[0].gst + "</td>");
                    htmlString.Append("<td>" + query[0].cgst + "</td>");
                    htmlString.Append("<td>" + query[0].sgst + "</td>");
                    htmlString.Append("<td>" + query[0].totalbillamount + "</td>");
                    htmlString.Append("<td>" + query[0].paymenttypename + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='10' class='text-center title'>Relates to which component of sub-project proposal</th>");
                    htmlString.Append("</tr>");

                    if (query[0].paymentforid == 1)
                    {
                        htmlString.Append("<tr>");
                        htmlString.Append("<th colspan='5' rowspan='2'>Tender Name</th>");
                        htmlString.Append("<th colspan='2' rowspan='2'>Tender Cost</th>");
                        htmlString.Append("<th colspan='3' class='text-center'>Total Sub-Project Amount</th>");
                        htmlString.Append("</tr>");
                        htmlString.Append("<tr>");
                        htmlString.Append("<th>Total cost</th>");
                        htmlString.Append("<th>Amount spent till date</th>");
                        htmlString.Append("<th>Balance amount as per the component</th>");
                        htmlString.Append("</tr>");
                        htmlString.Append("<tr>");
                        htmlString.Append("<td colspan='5'>" + query[0].tendername + "</td>");
                        htmlString.Append("<td colspan='2'>" + query[0].tendercost + "</td>");
                        htmlString.Append("<td>" + query[0].totalcost + "</td>");
                        htmlString.Append("<td>" + query[0].amountspent + "</td>");
                        htmlString.Append("<td>" + query[0].balanceamount + "</td>");
                        htmlString.Append("</tr>");
                    }
                    else
                    {
                        htmlString.Append("<tr>");
                        htmlString.Append("<th colspan='5' rowspan='2'>Expense Details</th>");
                        htmlString.Append("<th colspan='2' rowspan='2'>Sention Grant Amount</th>");
                        htmlString.Append("<th colspan='3' class='text-center'>Total Sub-Project Amount</th>");
                        htmlString.Append("</tr>");
                        htmlString.Append("<tr>");
                        htmlString.Append("<th>Total cost</th>");
                        htmlString.Append("<th>Amount spent till date</th>");
                        htmlString.Append("<th>Balance amount as per the component</th>");
                        htmlString.Append("</tr>");
                        htmlString.Append("<tr>");
                        htmlString.Append("<td colspan='5'>" + query[0].expensesdetails + "</td>");
                        htmlString.Append("<td colspan='2'>" + query[0].senctiongrantamount + "</td>");
                        htmlString.Append("<td>" + query[0].totalcost + "</td>");
                        htmlString.Append("<td>" + query[0].amountspent + "</td>");
                        htmlString.Append("<td>" + query[0].balanceamount + "</td>");
                        htmlString.Append("</tr>");
                    }

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='10' class='text-center title'>Deductions</th>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='10' class='title bg-white'>Income Tax</th>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='1'>Sec 94J/94C</th>");
                    htmlString.Append("<td colspan='4'>" + query[0].sec94j94c + "</td>");
                    htmlString.Append("<th colspan='2'>TDS amount</th>");
                    htmlString.Append("<td colspan='3'>" + query[0].tdsamount + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='10' class='title bg-white'>(If Construction work)</th>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='1'>Labour cess</th>");
                    htmlString.Append("<td colspan='4'>" + query[0].labourcess + "</td>");
                    htmlString.Append("<th colspan='2'>Royalty (optional)</th>");
                    htmlString.Append("<td colspan='3'>" + query[0].royalty + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    //htmlString.Append("<th colspan='1'>Labour Insurance (optional)</th>");
                    htmlString.Append("<th colspan='1'>Labour Insurance</th>");
                    htmlString.Append("<td colspan='4'>" + query[0].labourinsurance + "</td>");
                    htmlString.Append("<th colspan='2'>Retentions</th>");
                    htmlString.Append("<td colspan='3'>" + query[0].retentions + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    //htmlString.Append("<th colspan='1'>Other (Please specify)</th>");
                    htmlString.Append("<th colspan='1'>Other</th>");
                    htmlString.Append("<td colspan='4'>" + query[0].other + "</td>");
                    htmlString.Append("<th colspan='2'>Amount</th>");
                    htmlString.Append("<td colspan='3'>" + query[0].otheramount + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='1' class='title bg-white'>Net amount payable</th>");
                    htmlString.Append("<td colspan='8' class='title bg-white'>" + query[0].netamount + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='10'>Breakup of payment</th>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='1'>Share from Grants</th>");
                    htmlString.Append("<td colspan='4'>" + query[0].sharegrants + "</td>");
                    htmlString.Append("<th colspan='2'>Share from BC/Loan</th>");
                    htmlString.Append("<td colspan='3'>" + query[0].sharebcloan + "</td>");
                    htmlString.Append("</tr>");

                    htmlString.Append("<tr>");
                    htmlString.Append("<th colspan='1'>Total</th>");
                    htmlString.Append("<td colspan='8'>" + query[0].totalbreakupamount + "</td>");
                    htmlString.Append("</tr>");

                    //htmlString.Append("<tr>");
                    //htmlString.Append("<th colspan='10' class='title bg-white'>Document to be Uploaded</th>");
                    //htmlString.Append("</tr>");

                    htmlString.Append("</tbody>");
                    htmlString.Append("</table>");

                    //htmlString.Append("<span style='margin-top:10%;'><h5>Declaration</h5></span>");
                    htmlString.Append("<span><h5>Declaration</h5></span>");
                    htmlString.Append("<p>We declare that above information given and documents uploaded are true and correct. If any discrepancy found then we are responsible to refund the amount claimed due to this incorrect information and documents provided.</p>");

                    htmlString.Append("<div class='row justify-content-between mb-5 mx-0'>");
                    htmlString.Append("<div class='col-auto me-auto'>");
                    htmlString.Append("<h5>CBO Authorised Signatory 1</h5>");
                    htmlString.Append("</div>");
                    htmlString.Append("<div class='col-auto ms-auto'>");
                    htmlString.Append("<h5>CBO Authorised Signatory 2</h5>");
                    htmlString.Append("</div>");
                    htmlString.Append("</div>");

                    htmlString.Append("<div class='row justify-content-between mb-5 mx-0'>");
                    htmlString.Append("<img style='height:30%; width: 30%;' src=" + query[0].barcode + "/>");
                    htmlString.Append("</div>");
                    htmlString.Append("</body>");
                    htmlString.Append("</html>");
                    filenameurlforprint = "test33";
                    string pdf_page_size = "1";
                    PdfPageSize pageSize = (PdfPageSize)Enum.Parse(typeof(PdfPageSize), pdf_page_size, true);
                    //string pdf_orientation = DdlPageOrientation.SelectedValue;
                    //PdfPageOrientation pdfOrientation =
                    //    (PdfPageOrientation)Enum.Parse(typeof(PdfPageOrientation),
                    //    pdf_orientation, true);
                    int webPageWidth = 1024;
                    try
                    {
                        webPageWidth = Convert.ToInt32(webPageWidth);
                    }
                    catch { }

                    int webPageHeight = 0;
                    try
                    {
                        webPageHeight = Convert.ToInt32(webPageHeight);
                    }
                    catch { }
                    filenameurlforprint = "test34";
                    // instantiate a html to pdf converter object
                    HtmlToPdf converter = new HtmlToPdf();
                    // set converter options
                    converter.Options.PdfPageSize = pageSize;
                    //converter.Options.PdfPageOrientation = pdfOrientation;
                    converter.Options.WebPageWidth = webPageWidth;
                    converter.Options.WebPageHeight = webPageHeight;

                    StringReader htmlString1 = new StringReader(htmlString.ToString());

                    // create a new pdf document converting an url
                    //PdfDocument doc = converter.ConvertHtmlString(htmlString.ToString(), baseUrl);
                    // save pdf document
                    //doc.Save(Response, false, "Sample.pdf");
                    //doc.Save("Sample.pdf");
                    //doc.Save(baseUrl + "/"+ query[0].cbonumber + "_" + DateTime.Now +".pdf");
                    filenameurlforprint = "test35";
                    string fileName = new Random().Next(100000, 1000000).ToString() + ".pdf";
                    filenameurlforprint = query[0].cbonumber + "_" + fileName + "";
                    //filenameurl = baseUrl + "/" + query[0].cbonumber + "_" + fileName + "";
                    //doc.Save(filenameurl);
                    //unsafe
                    //{
                    var ptrChunk = Marshal.AllocHGlobal(new IntPtr(1024));
                    Marshal.FreeHGlobal(ptrChunk);
                    //}
                    var st = PdfSharpConvert(htmlString.ToString());
                    var destinationPath = Path.Combine(baseUrl, filenameurlforprint);
                    //await Task.Run(() => doc.Save(destinationPath));
                    //// close pdf document
                    ////doc.Close();
                    //await Task.Run(() => doc.Close());

                    //byte[] bytes = Encoding.ASCII.GetBytes(htmlString.ToString());
                    //var datastringhtml = htmlString.Replace("{<html>", "<html>").Replace("</html>}", "</html>");
                    //byte[] bytes = Encoding.ASCII.GetBytes(datastringhtml.ToString());
                    //var fileBytes = bytes.ToArray();
                    //System.IO.File.WriteAllBytes(destinationPath, fileBytes);

                    //byte[] byteStream = null;
                    //object objSave = null;
                    //objSave = htmlString.ToString();
                    //BinaryFormatter tmpBinF = new BinaryFormatter();
                    //MemoryStream tmpMemStrm = new MemoryStream();
                    //tmpBinF.Serialize(tmpMemStrm, objSave);
                    //byteStream = tmpMemStrm.ToArray();

                    ////byte[] file = htmlString;
                    //byte[] file = Encoding.ASCII.GetBytes(htmlString.ToString());

                    using (FileStream fs = File.Create(destinationPath))
                    {
                        fs.Write(st, 0, st.Length);
                        fs.Dispose();
                    }

                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                //throw ex;
            }
            //return filenameurlforprint;
            //return await Task.Run(() => filenameurlforprint);
            //Thread.Sleep(3000);
            return filenameurlforprint;
            //return await Task.Run(() => filenameurlforprint);
            //return resultList.Message;
        }
        public Result<DataTable> InsertProcurementStagesDetailsScrutityActivityLevel(ProcurementStagesModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var param2 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            var resultList2 = new Result<DataTable>();
            try
            {
                //param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                ////param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                //param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                //param1.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementcommonmasterid));
                //param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                ////param1.Add(_baseRepository.PrepareCommand("@p_subbusinessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.procurementstageid));
                ////param1.Add(_baseRepository.PrepareCommand("@p_subprojectactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.subbusinessactivityid));
                //param1.Add(_baseRepository.PrepareCommand("@p_subbusinessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                //param1.Add(_baseRepository.PrepareCommand("@p_subprojectactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                //param1.Add(_baseRepository.PrepareCommand("@p_planneddate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.planneddate));
                //param1.Add(_baseRepository.PrepareCommand("@p_approvedcost", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.approvedcost));
                //param1.Add(_baseRepository.PrepareCommand("@p_estimatedcost", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.estimatedcost));
                //param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                //param1.Add(_baseRepository.PrepareCommand("@p_subsidystatus", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.subsidystatus));
                //param1.Add(_baseRepository.PrepareCommand("@p_tendercost", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.tendercost));
                //param1.Add(_baseRepository.PrepareCommand("@p_typeofworkid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofworkid));
                //param1.Add(_baseRepository.PrepareCommand("@p_approvedsubcomponentsid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.approvedsubcomponentsid));
                //param1.Add(_baseRepository.PrepareCommand("@p_tendername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tendername));
                //resultList1 = _resultListDI.InsertUpdateResult("cbo.fnprocurementcommonmastermastercrud", param1);
                if (Convert.ToInt32(obj.procurementcommonmasterid) > 0 && obj.ProcurementStages != null)
                {
                    int procurementcommonmasterid = Convert.ToInt32(obj.procurementcommonmasterid);
                    var ProcurementStagesData = JsonConvert.SerializeObject(obj.ProcurementStages);
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));

                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param.Add(_baseRepository.PrepareCommand("@p_procurementstagesdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProcurementStagesData));
                    param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_procurementcommonmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, procurementcommonmasterid));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fninsertcboprocurementstagesdata", param);
                }
                if (Convert.ToInt32(obj.procurementcommonmasterid) > 0 && obj.ProcurementKeyComponentMappingMaster != null)
                {
                    int procurementcommonmasterid = Convert.ToInt32(Convert.ToInt32(obj.procurementcommonmasterid));
                    var Procurementtenderdata = JsonConvert.SerializeObject(obj.ProcurementKeyComponentMappingMaster);
                    param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                    param2.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param2.Add(_baseRepository.PrepareCommand("@p_procurementtenderdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, Procurementtenderdata));
                    param2.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param2.Add(_baseRepository.PrepareCommand("@p_procurementcommonmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, procurementcommonmasterid));

                    resultList2 = _resultListDI.InsertUpdateResult("cbo.fninsertcboprocurementtenderdata", param2);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> GetCropWiseReport(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if(obj.piu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
                if (obj.riu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                if (obj.diu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
                resultList = _resultListDI.SelectResult("cbo.cropwisereport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> GetCropWiseCBOList(CropwiseCBOListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if(obj.cropname != null && obj.cropname != "")
                    param.Add(_baseRepository.PrepareCommand("@p_cropname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cropname));
                if(obj.piu != null && obj.piu != "")
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
                if (obj.riu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                if (obj.diu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
                resultList = _resultListDI.SelectResult("cbo.cropwisecbolist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> GetComponentCategoryList()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 20));
            var resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            return resultList;
        }
        public Result<string> GetComponentcategoryWiseReport(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if(obj.piu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
                if (obj.riu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                if (obj.diu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
                resultList = _resultListDI.SelectResult("cbo.componentcategorywisereport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetComponentcategoryWiseReportCBOList(ComponentwiseCBOListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_componentcategoryname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.componentcategoryname));
                if(!string.IsNullOrEmpty(obj.piu))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
                if(obj.riu > 0 )
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                if(obj.diu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
                resultList = _resultListDI.SelectResult("cbo.componentcategorywisecbolist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetCBOProfileDetails(cbodetails obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                resultList = _resultListDI.SelectResult("cbo.fngetcboprofiledetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> GetCBOStatusList(cbodetails obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

                resultList = _resultListDI.SelectResult("cbo.fngetcbostatuslistdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<DataTable> GetCBODetailsForCBOProfile(CbodashboarddataModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.userid != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.districtid != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
            if (obj.taluka != null)
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
            if (obj.village != null)
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
            if (obj.agencyid != null)
                param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agencyid));
            resultList = _resultListDI.InsertUpdateResult("cbo.fngetcbodetailsforcboprofile", param);
            return resultList;
        }
        public Result<DataTable> UpdateLatLongFPPSectionThreePhase2Details(FPPSectionThreePhase2Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param1 = new List<NpgsqlParameter>();
            var resultList1 = new Result<DataTable>();
            try
            {
                ////infrastructure details
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param1.Add(_baseRepository.PrepareCommand("@p_villagelatitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Villagelatitude));
                param1.Add(_baseRepository.PrepareCommand("@p_villagelongitude", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InfrastructureDetails.Villagelongitude));
                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnproposedsubjectexistinginfrastructuredetailscrud", param1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList1.Message = ex.Message;
                return resultList1;
            }
            return resultList1;
        }
        public Result<string> GetProcurementStatusReport(ProcurementStatusRequestModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if(obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                if(obj.diuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
                if(obj.typeofworkid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_typeofworkid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofworkid));
                if(obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.tenderrange != null)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderrange", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderrange));

                resultList = _resultListDI.SelectResult("cbo.fngetprocurementstatusdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get procurement status");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetOrgStructureList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                resultList = _resultListDI.SelectResult("usermanagement.fngetorgstructurelist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get org structure list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> InsertProgressReportDetailApp(ProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                var workfilenameformat = String.Empty;
                var latlongformat = String.Empty;
                var imagesizeformat = String.Empty;
                var workingdrawing = string.Empty;
                var sanctionestimatecopy = string.Empty;
                var l1contractboq = string.Empty;
                var workingdrawingfilesize = string.Empty;
                var sanctionestimatecopyfilesize = string.Empty;
                var l1contractboqfilesize = string.Empty;
                var vilagename = string.Empty;
                var dateandtime = string.Empty;
                if (obj.workfilename != null || obj.workfilename != "")
                {
                    var file = obj.workfilename.ToString();
                    //workfilenameformat = obj.workfilename.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                    workfilenameformat = obj.workfilename.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                    //workfilenameformat = file.Replace("\"['", "['");
                    //workfilenameformat = file.Replace("['", "");
                    //workfilenameformat = obj.workfilename.Replace("\"", "\\\"");
                    var data = workfilenameformat;
                }
                if (obj.latlong != null || obj.latlong != "")
                {
                    latlongformat = obj.latlong.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.imagesize != null || obj.imagesize != "")
                {
                    imagesizeformat = obj.imagesize.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.workingdrawing != null || obj.workingdrawing != "")
                {
                    workingdrawing = obj.workingdrawing.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.sanctionestimatecopy != null || obj.sanctionestimatecopy != "")
                {
                    sanctionestimatecopy = obj.sanctionestimatecopy.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.l1contractBOQ != null || obj.l1contractBOQ != "")
                {
                    l1contractboq = obj.l1contractBOQ.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.workingdrawingfilesize != null || obj.workingdrawingfilesize != "")
                {
                    workingdrawingfilesize = obj.workingdrawingfilesize.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.sanctionestimatecopyfilesize != null || obj.sanctionestimatecopyfilesize != "")
                {
                    sanctionestimatecopyfilesize = obj.sanctionestimatecopyfilesize.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.l1contractboqfilesize != null || obj.l1contractboqfilesize != "")
                {
                    l1contractboqfilesize = obj.l1contractboqfilesize.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.vilagename != null || obj.vilagename != "")
                {
                    vilagename = obj.vilagename.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                if (obj.dateandtime != null || obj.dateandtime != "")
                {
                    dateandtime = obj.dateandtime.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                }
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
                if (obj.id != null && obj.id != 0)
                    param1.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                if (obj.cboNumber != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboNumber));
                param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param1.Add(_baseRepository.PrepareCommand("@p_tenderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderid));
                param1.Add(_baseRepository.PrepareCommand("@p_worktypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktypeid));
                param1.Add(_baseRepository.PrepareCommand("@p_progressdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.progressdate));
                param1.Add(_baseRepository.PrepareCommand("@p_workcompleteid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.workcompleteid)));
                //param1.Add(_baseRepository.PrepareCommand("@p_workfilename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.workfilename));
                param1.Add(_baseRepository.PrepareCommand("@p_workfilename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, workfilenameformat));
                param1.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
                param1.Add(_baseRepository.PrepareCommand("@p_latlong", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, latlongformat));
                param1.Add(_baseRepository.PrepareCommand("@p_imagesize", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, imagesizeformat));
                param1.Add(_baseRepository.PrepareCommand("@p_workingdrawing", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, workingdrawing));
                param1.Add(_baseRepository.PrepareCommand("@p_sanctionestimatecopy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, sanctionestimatecopy));
                param1.Add(_baseRepository.PrepareCommand("@p_l1contractboq", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, l1contractboq));
                param1.Add(_baseRepository.PrepareCommand("@p_workingdrawingfilesize", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, workingdrawingfilesize));
                param1.Add(_baseRepository.PrepareCommand("@p_sanctionestimatecopyfilesize", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, sanctionestimatecopyfilesize));
                param1.Add(_baseRepository.PrepareCommand("@p_l1contractboqfilesize", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, l1contractboqfilesize));
                if (vilagename != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_vilagename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, vilagename));
                if (dateandtime != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_dateandtime", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dateandtime));

                resultList1 = _resultListDI.InsertUpdateResult("cbo.fnprogressmonitoringreportmastercrud", param1);

                ProgressReportModel obj1 = new ProgressReportModel();
                obj1.ProgressReportBillDetail = new List<ProgressReportBillDetailModel>();
                ProgressReportBillDetailModel request1 = new ProgressReportBillDetailModel();
                ProgressReportBillDetailModel request2 = new ProgressReportBillDetailModel();
                ProgressReportBillDetailModel request3 = new ProgressReportBillDetailModel();
                ProgressReportBillDetailModel request4 = new ProgressReportBillDetailModel();
                for (int i = 0; i < obj.ProgressReportBillDetail.Count; i++)
                {
                    //if (obj.ProgressReportBillDetail[i].id == 1)
                    //{
                    //request1.id = 1;
                    if (obj.ProgressReportBillDetail[i].firstamount != null)
                        request1.firstamount = obj.ProgressReportBillDetail[i].firstamount;
                    if (obj.ProgressReportBillDetail[i].secondamount != null)
                        request1.secondamount = obj.ProgressReportBillDetail[i].secondamount;
                    if (obj.ProgressReportBillDetail[i].thirdamount != null)
                        request1.thirdamount = obj.ProgressReportBillDetail[i].thirdamount;
                    if (obj.ProgressReportBillDetail[i].fourthamount != null)
                        request1.fourthamount = obj.ProgressReportBillDetail[i].fourthamount;
                    if (obj.ProgressReportBillDetail[i].finalamount != null)
                        request1.finalamount = obj.ProgressReportBillDetail[i].finalamount;
                    if (obj.ProgressReportBillDetail[i].totalexpediture != null)
                        request1.totalexpediture = obj.ProgressReportBillDetail[i].totalexpediture;
                    //}
                    //if (obj.ProgressReportBillDetail[i].id == 2)
                    //{
                    //request2.id = 2;
                    if (obj.ProgressReportBillDetail[i].firstdate != null)
                        request2.firstdate = obj.ProgressReportBillDetail[i].firstdate;
                    if (obj.ProgressReportBillDetail[i].seconddate != null)
                        request2.seconddate = obj.ProgressReportBillDetail[i].seconddate;
                    if (obj.ProgressReportBillDetail[i].thirddate != null)
                        request2.thirddate = obj.ProgressReportBillDetail[i].thirddate;
                    if (obj.ProgressReportBillDetail[i].fourthdate != null)
                        request2.fourthdate = obj.ProgressReportBillDetail[i].fourthdate;
                    if (obj.ProgressReportBillDetail[i].finaldate != null)
                        request2.finaldate = obj.ProgressReportBillDetail[i].finaldate;
                    //}
                    //if (obj.ProgressReportBillDetail[i].id == 3)
                    //{
                    //request3.id = 3;
                    if (obj.ProgressReportBillDetail[i].firstremark != null)
                        request3.firstremark = obj.ProgressReportBillDetail[i].firstremark;
                    if (obj.ProgressReportBillDetail[i].secondremark != null)
                        request3.secondremark = obj.ProgressReportBillDetail[i].secondremark;
                    if (obj.ProgressReportBillDetail[i].thirdremark != null)
                        request3.thirdremark = obj.ProgressReportBillDetail[i].thirdremark;
                    if (obj.ProgressReportBillDetail[i].fourthremark != null)
                        request3.fourthremark = obj.ProgressReportBillDetail[i].fourthremark;
                    if (obj.ProgressReportBillDetail[i].finalremark != null)
                        request3.finalremark = obj.ProgressReportBillDetail[i].finalremark;
                    //}
                    //if (obj.ProgressReportBillDetail[i].id == 4)
                    //{
                    //request4.id = 4;
                    if (obj.ProgressReportBillDetail[i].firstfilename != null)
                        request4.firstfilename = obj.ProgressReportBillDetail[i].firstfilename;
                    if (obj.ProgressReportBillDetail[i].secondfilename != null)
                        request4.secondfilename = obj.ProgressReportBillDetail[i].secondfilename;
                    if (obj.ProgressReportBillDetail[i].thirdfilename != null)
                        request4.thirdfilename = obj.ProgressReportBillDetail[i].thirdfilename;
                    if (obj.ProgressReportBillDetail[i].fourthfilename != null)
                        request4.fourthfilename = obj.ProgressReportBillDetail[i].fourthfilename;
                    if (obj.ProgressReportBillDetail[i].finalfilename != null)
                        request4.finalfilename = obj.ProgressReportBillDetail[i].finalfilename;
                    if (obj.ProgressReportBillDetail[i].mbrecordfilename != null)
                        request4.mbrecordfilename = obj.ProgressReportBillDetail[i].mbrecordfilename;

                    if (obj.ProgressReportBillDetail[i].firstfilesize != null)
                        request4.firstfilesize = obj.ProgressReportBillDetail[i].firstfilesize;
                    if (obj.ProgressReportBillDetail[i].secondfilesize != null)
                        request4.secondfilesize = obj.ProgressReportBillDetail[i].secondfilesize;
                    if (obj.ProgressReportBillDetail[i].thirdfilesize != null)
                        request4.thirdfilesize = obj.ProgressReportBillDetail[i].thirdfilesize;
                    if (obj.ProgressReportBillDetail[i].fourthfilesize != null)
                        request4.fourthfilesize = obj.ProgressReportBillDetail[i].fourthfilesize;
                    if (obj.ProgressReportBillDetail[i].mbrecordfilesize != null)
                        request4.mbrecordfilesize = obj.ProgressReportBillDetail[i].mbrecordfilesize;
                    if (obj.ProgressReportBillDetail[i].finalfilesize != null)
                        request4.finalfilesize = obj.ProgressReportBillDetail[i].finalfilesize;

                    //if (obj.ProgressReportBillDetail[i].firstlatitude != null)
                    //    request4.firstlatitude = obj.ProgressReportBillDetail[i].firstlatitude;
                    //if (obj.ProgressReportBillDetail[i].firstlongitude != null)
                    //    request4.firstlongitude = obj.ProgressReportBillDetail[i].firstlongitude;
                    //if (obj.ProgressReportBillDetail[i].secondlatitude != null)
                    //    request4.secondlatitude = obj.ProgressReportBillDetail[i].secondlatitude;
                    //if (obj.ProgressReportBillDetail[i].secondlongitude != null)
                    //    request4.secondlongitude = obj.ProgressReportBillDetail[i].secondlongitude;
                    //if (obj.ProgressReportBillDetail[i].thirdlatitude != null)
                    //    request4.thirdlatitude = obj.ProgressReportBillDetail[i].thirdlatitude;
                    //if (obj.ProgressReportBillDetail[i].thirdlongitude != null)
                    //    request4.thirdlongitude = obj.ProgressReportBillDetail[i].thirdlongitude;
                    //if (obj.ProgressReportBillDetail[i].fourthlatitude != null)
                    //    request4.fourthlatitude = obj.ProgressReportBillDetail[i].fourthlatitude;
                    //if (obj.ProgressReportBillDetail[i].fourthlongitude != null)
                    //    request4.fourthlongitude = obj.ProgressReportBillDetail[i].fourthlongitude;
                    //if (obj.ProgressReportBillDetail[i].finallatitude != null)
                    //    request4.finallatitude = obj.ProgressReportBillDetail[i].finallatitude;
                    //if (obj.ProgressReportBillDetail[i].finallatitude != null)
                    //    request4.finallatitude = obj.ProgressReportBillDetail[i].finallatitude;
                    //if (obj.ProgressReportBillDetail[i].finallatitude != null)
                    //    request4.finallatitude = obj.ProgressReportBillDetail[i].finallatitude;
                    //if (obj.ProgressReportBillDetail[i].finallatitude != null)
                    //    request4.finallatitude = obj.ProgressReportBillDetail[i].finallatitude;
                    //}
                }
                request1.id = 1;
                obj1.ProgressReportBillDetail.Add(request1);
                request2.id = 2;
                obj1.ProgressReportBillDetail.Add(request2);
                request3.id = 3;
                obj1.ProgressReportBillDetail.Add(request3);
                request4.id = 4;
                obj1.ProgressReportBillDetail.Add(request4);

                if (Convert.ToInt32(resultList1.Data.Rows[0][0]) > 0 && obj1.ProgressReportBillDetail != null)
                {
                    int procurementcommonmasterid = Convert.ToInt32(resultList1.Data.Rows[0][0]);
                    //var ProgressReportBillData = JsonConvert.SerializeObject(obj.ProgressReportBillDetail);
                    var ProgressReportBillData = JsonConvert.SerializeObject(obj1.ProgressReportBillDetail);
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));
                    param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboNumber));
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_progressreportbilldata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, ProgressReportBillData));
                    //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_progressreportworkcompletemasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, procurementcommonmasterid));

                    resultList = _resultListDI.InsertUpdateResult("cbo.fnprogressmonitoringreportmastercrud", param);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList1;
        }

        public Result<string> GetProcurementReportData(ProcurementReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if(!string.IsNullOrEmpty(obj.riu))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu));
                if (!string.IsNullOrEmpty(obj.diu))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.diu));
                if (!string.IsNullOrEmpty(obj.piu))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
                if (obj.typeofworkid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_typeofworkid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofworkid));
                if (obj.tenderrange > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_tenderrange", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderrange));
                if (obj.FromDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.FromDate));
                if (obj.ToDate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.ToDate));

                resultList = _resultListDI.SelectResult("cbo.fngetprocurementtenderprocessreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetCBOListForSuperUser(CBOListFilter obj, string authToken)
        {
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            //string districts = Convert.ToString(obj.districtid);
            //if (string.IsNullOrEmpty(districts) || districts == "0")
            //{
            //    var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }

            //    districts = string.Join(",", districtList);
            //}

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            //string district = Convert.ToString(obj.districtid);
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            //param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.FormId));
            //param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StatusId));
            if (obj.districtid != null)
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
            if (obj.riuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
            if (obj.piuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));


            resultList = _resultListDI.SelectResult("cbo.fngetcbolist", param);
            var resultDta = JsonConvert.DeserializeObject<List<CBOUserSectionDetail>>(resultList.Data);
            var userList = new List<string>();
            var userDetail = GetActiveUserRoles(authToken);
            //foreach (var item in resultDta)
            //{
            //    var activeUserRoleList = JsonConvert.DeserializeObject<List<CBOUserModel>>(userDetail);//= Conversion.JsonToObject<List<string>>(userDetail);
            //    if (item.ResponsibleDesignatedOfficer != null)
            //    {
            //        var user = activeUserRoleList.Where(x => x.Id == item.ResponsibleDesignatedOfficer).Select(x => x).FirstOrDefault();
            //        var clientRoles = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(user.ClientRoles);
            //        string roleName = clientRoles["Smart_Maharashtra"][0];
            //        item.ResponsibleDesignatedOfficerName = string.Format("{0} {1}", user.FirstName, user.LastName);
            //        item.ResponsibleDesignatedOfficer = roleName;
            //    }
            //}
            var activeUserRoleList = JsonConvert.DeserializeObject<List<CBOUserModel>>(userDetail);
            var clientRolesDict = new Dictionary<string, Dictionary<string, List<string>>>();

            foreach (var user in activeUserRoleList)
            {
                if (!clientRolesDict.ContainsKey(user.Id))
                {
                    clientRolesDict[user.Id] = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(user.ClientRoles);
                }
            }

            foreach (var item in resultDta)
            {
                if (item.ResponsibleDesignatedOfficer != null && clientRolesDict.TryGetValue(item.ResponsibleDesignatedOfficer, out var clientRoles))
                {
                    if (clientRoles.TryGetValue("Smart_Maharashtra", out var roles))
                    {
                        item.ResponsibleDesignatedOfficer = roles[0];
                        var user = activeUserRoleList.FirstOrDefault(x => x.Id == item.ResponsibleDesignatedOfficer);
                        if (user != null)
                            item.ResponsibleDesignatedOfficerName = user.FirstName + " " + user.LastName;
                    }
                }
            }

            string gg = JsonConvert.SerializeObject(resultDta);
            resultList.Data = gg;
            return resultList;
        }

        public static Byte[] PdfSharpConvert(String html)
        {
            Byte[] res = null;
            using (MemoryStream ms = new MemoryStream())
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                var pdf = TheArtOfDev.HtmlRenderer.PdfSharp.PdfGenerator.GeneratePdf(html, PdfSharp.PageSize.A4);
                pdf.Save(ms);
                res = ms.ToArray();
            }
            return res;
        }
        public Result<string> GetLoginUserDetails(UserDetails obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if(!string.IsNullOrEmpty(obj.usertype))
                param.Add(_baseRepository.PrepareCommand("@p_usertype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.usertype));
            var resultList = _resultListDI.SelectResult("cbo.getloginuserdetails", param);
            return resultList;
        }
        public Result<string> GetEslipReportData(EslipReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (!string.IsNullOrEmpty(obj.riu))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu));
                if (!string.IsNullOrEmpty(obj.diu))
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.diu));
                if (!string.IsNullOrEmpty(obj.piu))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));

                resultList = _resultListDI.SelectResult("cbo.fngeteslipreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetDashboardURL(string dashboardName)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_dashboardname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dashboardName));
            var resultList = _resultListDI.SelectResult("masterms.dashboardmastercrud", param);
            return resultList;
        }
        public Result<DataTable> GetCBODetails(CbodashboarddataMobileModel obj, string authToken)
        {
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string district = Convert.ToString(obj.districtid);
            //if (string.IsNullOrEmpty(district))
            //{
            //    var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();
            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }
            //    district = string.Join(",", districtList);
            //}
            //else
            //{
            //    district = Convert.ToString(obj.districtid);
            //}
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.talukaid != null)
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.talukaid));
            if (obj.villageid != null)
                param.Add(_baseRepository.PrepareCommand("@p_villageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.villageid));
            if (obj.cboname != null)
                param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboname));
            if (obj.userid != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            //if (district != null)
            //    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, district));
            if (obj.pagenumber != null)
                param.Add(_baseRepository.PrepareCommand("@p_pagenumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pagenumber));
            if (obj.piuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
            if (obj.diuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
            if (obj.riuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));

            resultList = _resultListDI.InsertUpdateResult("cbo.fncbodetailsmobile", param);
            return resultList;
        }

        public Result<string> GetProcurementTenderDetail(ProcurementReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input,obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input,obj.status));

                resultList = _resultListDI.SelectResult("cbo.fngetprocurementtenderprocessreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> InsertInspectionReportDetail(InspectionReportModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            var photoname = String.Empty;
            var photosize = String.Empty;
            var photolatlong = String.Empty;
            var photoname1 = String.Empty;
            var photosize1 = String.Empty;
            var photolatlong1 = String.Empty;
            var inspectedby = String.Empty;
            var approvedsubproject = String.Empty;
            var inspectionuserrole = String.Empty;

            if (obj.photoname != null && obj.photoname != "")
            {
                photoname = obj.photoname.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photosize != null && obj.photosize != "")
            {
                photosize = obj.photosize.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photolatlong != null && obj.photolatlong != "")
            {
                photolatlong = obj.photolatlong.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photoname2 != null && obj.photoname2 != "")
            {
                photoname1 = obj.photoname2.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photosize2 != null && obj.photosize2 != "")
            {
                photosize1 = obj.photosize2.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photolatlong2 != null && obj.photolatlong2 != "")
            {
                photolatlong1 = obj.photolatlong2.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.inspectedby != null && obj.inspectedby != "")
            {
                inspectedby = obj.inspectedby.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.approvedsubproject != null && obj.approvedsubproject != "")
            {
                approvedsubproject = obj.approvedsubproject.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.inspectionuserrole != null && obj.inspectionuserrole != "")
            {
                inspectionuserrole = obj.inspectionuserrole.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            if(obj.id > 0)
            {
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            }
            else
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            param.Add(_baseRepository.PrepareCommand("@p_cboid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cboid));
            param.Add(_baseRepository.PrepareCommand("@p_photoname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photoname));
            param.Add(_baseRepository.PrepareCommand("@p_photosize", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photosize));
            param.Add(_baseRepository.PrepareCommand("@p_photolatlong", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photolatlong));
            if (obj.inspectedby != null)
                param.Add(_baseRepository.PrepareCommand("@p_inspectedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, inspectedby));

            if (obj.remarks != null)
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));
            if(obj.userid != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid",NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isdraft", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isdraft));
            if(obj.inspectedbyname != null)
                param.Add(_baseRepository.PrepareCommand("@p_inspectedbyname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.inspectedbyname));
            param.Add(_baseRepository.PrepareCommand("@p_noofmemberpresent", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.noofmemberpresent));

            param.Add(_baseRepository.PrepareCommand("@p_inspectionuserrole", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, inspectionuserrole));
            param.Add(_baseRepository.PrepareCommand("@p_inspectionofficername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.inspectionofficername));
            param.Add(_baseRepository.PrepareCommand("@p_inspectiondatetime", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.inspectiondatetime));
            param.Add(_baseRepository.PrepareCommand("@p_approvedsubproject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, approvedsubproject));
            param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.address));
            param.Add(_baseRepository.PrepareCommand("@p_photoname2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photoname1));
            param.Add(_baseRepository.PrepareCommand("@p_photosize2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photosize1));
            param.Add(_baseRepository.PrepareCommand("@p_photolatlong2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photolatlong1));
            if (obj.inspectionreportcomments != null)
                param.Add(_baseRepository.PrepareCommand("@p_inspectionreportcomments", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.inspectionreportcomments));

            resultList = _resultListDI.InsertUpdateResult("cbo.fninspectionreportdetailscrud", param);
            return resultList;
        }

        public Result<DataTable> AddCommentsOnInspectionReport(InspectionReportModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

          
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
           
            if (obj.inspectionreportcomments != null)
                param.Add(_baseRepository.PrepareCommand("@p_inspectionreportcomments", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.inspectionreportcomments));

            resultList = _resultListDI.InsertUpdateResult("cbo.fninspectionreportdetailscrud", param);
            return resultList;
        }

        public Result<DataTable> OtherInsertInspectionReportDetail(OtherInspectionReportModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            var photoname = String.Empty;
            var photosize = String.Empty;
            var photolatlong = String.Empty;
            var photoname1 = String.Empty;
            var photosize1 = String.Empty;
            var photolatlong1 = String.Empty;
            var inspectedby = String.Empty;
            var inspectionuserrole = String.Empty;

            if (obj.photoname != null && obj.photoname != "")
            {
                photoname = obj.photoname.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photosize != null && obj.photosize != "")
            {
                photosize = obj.photosize.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photolatlong != null && obj.photolatlong != "")
            {
                photolatlong = obj.photolatlong.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photoname2 != null && obj.photoname2 != "")
            {
                photoname1 = obj.photoname2.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photosize2 != null && obj.photosize2 != "")
            {
                photosize1 = obj.photosize2.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.photolatlong2 != null && obj.photolatlong2 != "")
            {
                photolatlong1 = obj.photolatlong2.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.inspectedby != null && obj.inspectedby != "")
            {
                inspectedby = obj.inspectedby.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            if (obj.inspectionuserrole != null && obj.inspectionuserrole != "")
            {
                inspectionuserrole = obj.inspectionuserrole.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
            }
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            if (obj.id > 0)
            {
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            }
            else
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            param.Add(_baseRepository.PrepareCommand("@p_cboid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cboid));
            param.Add(_baseRepository.PrepareCommand("@p_photoname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photoname));
            param.Add(_baseRepository.PrepareCommand("@p_photosize", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photosize));
            param.Add(_baseRepository.PrepareCommand("@p_photolatlong", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photolatlong));
            if (obj.inspectedby != null)
                param.Add(_baseRepository.PrepareCommand("@p_inspectedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, inspectedby));

            if (obj.remarks != null)
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));
            if (obj.userid != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isdraft", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isdraft));
            if (obj.inspectedbyname != null)
                param.Add(_baseRepository.PrepareCommand("@p_inspectedbyname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.inspectedbyname));
            param.Add(_baseRepository.PrepareCommand("@p_noofmemberpresent", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.noofmemberpresent));

            param.Add(_baseRepository.PrepareCommand("@p_inspectionuserrole", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, inspectionuserrole));
            param.Add(_baseRepository.PrepareCommand("@p_inspectionofficername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.inspectionofficername));
            param.Add(_baseRepository.PrepareCommand("@p_inspectiondatetime", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.inspectiondatetime));
            param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.address));
            param.Add(_baseRepository.PrepareCommand("@p_photoname2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photoname1));
            param.Add(_baseRepository.PrepareCommand("@p_photosize2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photosize1));
            param.Add(_baseRepository.PrepareCommand("@p_photolatlong2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, photolatlong1));

            param.Add(_baseRepository.PrepareCommand("@p_activityname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.activityname));
            param.Add(_baseRepository.PrepareCommand("@p_visitpurpose", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.visitpurpose));
            param.Add(_baseRepository.PrepareCommand("@p_visitreport", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.visitreport));

            resultList = _resultListDI.InsertUpdateResult("cbo.fnotherinspectionreportcrud", param);
            return resultList;
        }

        public Result<string> GetInspectionReportDetailList(InspectionReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_cboid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboid));
                resultList = _resultListDI.SelectResult("CBO.fninspectionreportdetailscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetOtherInspectionReportDetailList(OtherInspectionReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                resultList = _resultListDI.SelectResult("CBO.fnotherinspectionreportcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        public Result<string> GetInspectedByList(string ImplementationUnit)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_implementationunit", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ImplementationUnit.ToLower()));

                resultList = _resultListDI.SelectResult("CBO.fninspectionmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetInspectionReportTenderList(InspectionReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_cboid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboid));

                resultList = _resultListDI.SelectResult("CBO.fninspectionmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public List<InspectionUserRole> GetInspectionReportUserRole()
        {
            List<InspectionUserRole> userRoleList = new List<InspectionUserRole>();
            userRoleList = ((userrole[])Enum.GetValues(typeof(userrole))).Select(c => new InspectionUserRole() { id = (int)c, name = c.ToString() }).ToList();
            return userRoleList;
        }
        public Result<DataTable> DeleteEslipDetails(long id)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            var jString = id;
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, id));
                resultList = _resultListDI.InsertUpdateResult("cbo.fneslipmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> CheckEslipExists(long id)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            var jString = id;
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_procurementcommonmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, id));
                resultList = _resultListDI.SelectResult("CBO.fngetprocurementtenderdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public pendingListModel ApplicationsPendingListCount(string userId)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            pendingListModel pendingListModel = new pendingListModel();
            try
            {
                var ScrutinyFormList = GetScrutinyFormList();

                pendingListModel.pendingScrutinyFormLists = JsonConvert.DeserializeObject<List<PendingScrutinyFormList>>(ScrutinyFormList.Data);

                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input,0));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, userId));

                var resultList = _resultListDI.SelectResult("cbo.fngetpendinglistdata", param);

                var result = JsonConvert.DeserializeObject<List<ScrutinyFormName>>(resultList.Data);

                for (int j = 0; j< pendingListModel.pendingScrutinyFormLists.Count; j++)
                {
                    if(pendingListModel.pendingScrutinyFormLists[j].name == "Primary Section")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].PrimarySection;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Screening")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].Screening;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Proposal Submission")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].ProposalSubmission;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Procurement")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].Procurement;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Progress Report")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].ProgressReport;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Tranche 1")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].Tranche1;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Tranche 2")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].Tranche2;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Tranche 3")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].Tranche3;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Tranche 4")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].Tranche4;
                    if (pendingListModel.pendingScrutinyFormLists[j].name == "Product Gallery")
                        pendingListModel.pendingScrutinyFormLists[j].pendinglistcount = result[0].ProductGallery;

                    pendingListModel.totalpendinglistcount = pendingListModel.totalpendinglistcount + pendingListModel.pendingScrutinyFormLists[j].pendinglistcount;
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
            }
            return pendingListModel;
        }


        public List<SectionWiseScrutinyActivityModel> GetSectionWiseScrutinyActivityApp(CBOFormActionModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<SectionWiseScrutinyActivityModel> sectionWiseScrutinyActivityModels = new List<SectionWiseScrutinyActivityModel>();

            try
            {
                var resultList = GetSectionWiseScrutinyActivity(obj, authToken);

                sectionWiseScrutinyActivityModels = JsonConvert.DeserializeObject<List<SectionWiseScrutinyActivityModel>>(resultList.Data);

                sectionWiseScrutinyActivityModels = sectionWiseScrutinyActivityModels.Where(x => x.assigneduserid == obj.user_id && (x.ActionTaken == "Forwarded" || x.ActionTaken == "Reverted")).ToList();
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
            }

            return sectionWiseScrutinyActivityModels;
        }

        public Result<string> LastUpdatedReport(LastUpdatedRequestModel lastUpdatedObj)
        {
            var jString = JsonConvert.SerializeObject(lastUpdatedObj);
            //var jString = lastUpdatedObj.userId;
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, lastUpdatedObj.userId));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, lastUpdatedObj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_duration", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, lastUpdatedObj.duration));
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, lastUpdatedObj.diu));
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, lastUpdatedObj.riu));
                resultList = _resultListDI.SelectResult("CBO.fngetlastupdatedreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetDocumentPendencyFormRoles(DocumentPendencyRequestModel documentPendencyModel)
        {
            var jString = JsonConvert.SerializeObject(documentPendencyModel);
            //var jString = documentPendencyModel.formId;
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, documentPendencyModel.chk));
                param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, documentPendencyModel.formId));

                resultList = _resultListDI.SelectResult("cbo.fngetcboformroles", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        public Result<string> GetDocumentPendencyData(DocumentPendencyRequestModel obj, string authToken)
        {
            var resultList = new Result<string>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;


            string userDetail = string.Empty;
            if (!string.IsNullOrEmpty(obj.roleName))
            {
                userDetail = GetUserList(obj.roleName, authToken, 0);

            }

            var cboUserFormMasterParam = new List<NpgsqlParameter>();
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userDetail));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formId));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_duration", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.duration));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_rolename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleName));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.diu));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
            cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_pcmu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.pcmu));

            resultList = _resultListDI.SelectResult("cbo.fndocumentpendencylastupdated", cboUserFormMasterParam);

            return resultList;
        }

        public Result<DataTable> DeletecboCropproductionDetails(CBOCropProductionShareholdersDetailModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

                resultList = _resultListDI.InsertUpdateResult("cbo.fndeletecboCropProductiondetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetCBOWiseMnEIndicators(CbodashboarddataModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            //var resultList = new Result<DataTable>();
            var resultList = new Result<string>();
            string districts = Convert.ToString(obj.district);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();


                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.district);
            }
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.checkid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.riuid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (!string.IsNullOrEmpty(obj.form))
                    param.Add(_baseRepository.PrepareCommand("@p_type", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.form));
                if(!string.IsNullOrEmpty(obj.piuname))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piuname));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
                if (obj.taluka != null)
                    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
                if (obj.village != null)
                    param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
                if (!string.IsNullOrEmpty(obj.implementingagencyid))
                    param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagencyid));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.fromyear)));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.toyear)));
                if (obj.frommonth != null)
                    param.Add(_baseRepository.PrepareCommand("@p_frommonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.frommonth)));
                if (obj.tomonth != null)
                    param.Add(_baseRepository.PrepareCommand("@p_tomonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.tomonth)));
                if (obj.projecttype != null)
                    param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input,obj.projecttype));
                if (obj.statusid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.statusid));


                //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                //resultList = _resultListDI.InsertUpdateResult("cbo.fngetkpireportdata", param);
                resultList = _resultListDI.SelectResult("cbo.fngetcbowisemneindicatordetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSectionWiseScrutinyActivity_new(CBOFormActionModel obj, string authToken)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_ispiu", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.role_name.ToLower().Contains("piu") ? true : false));
            if(obj.role_name.ToLower().Contains("piu"))
                param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agencyid));
            if(obj.district != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbologsdetail_new", param);

            return resultList;
        }

        public Result<string> GetDatsList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

            var resultList = _resultListDI.SelectResult("cbo.fngetdatsmasterdata", param);

            return resultList;
            
        }

        public Result<string> GetCIIAmonutDetails(Tranche1Model obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fntranche1detailscrud", param);
            return resultList;
        }

        public Result<string> GetSocialInclusionReportDetails(SocialInclusionReportObjectModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.check != null)
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.cbouserid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
                if (obj.userid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.districtid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                if (obj.riuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));

                resultList = _resultListDI.SelectResult("cbo.fnsocialinclusioncrud", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        public Result<string> GetMnEFinanceMasterDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
            param.Add(_baseRepository.PrepareCommand("@p_isfinancedetailavailable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isfinancedetailavailable));

            var resultList = _resultListDI.SelectResult("cbo.fnfinancecrud_new", param);
            return resultList;
        }

        public Result<DataTable> SaveFinanceDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_financedetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.FinanceDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfinancecrud_new", param);
            return resultList;
        }
        public Result<string> GetFinanceListNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnfinancecrud_new", param);
            return resultList;
        }

        public Result<DataTable> DeleteFinanceDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnfinancecrud_new", param);
            return resultList;
        }
        public Result<string> GetFinanceBankMasterDetail()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));

            var resultList = _resultListDI.SelectResult("cbo.fnfinancecrud_new", param);
            return resultList;
        }

        public Result<string> GetCSATechnologyDetailNew(CSATechnologyDetail obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            //param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            }
            if (obj.year != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            }

            var resultList = _resultListDI.SelectResult("cbo.fncsatechnologycrud_new", param);
            return resultList;
        }

        public Result<string> GetCSATechnologyadoptedDetailNew(CSATechnologyDetail obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.month != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            }
            if (obj.year != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            }
            var resultList = _resultListDI.SelectResult("cbo.fncsatechnologyadoptedcrud_new", param);
            return resultList;
        }

        public Result<string> DeleteCSATechnologyadoptedDetailNew(CSATechnologyDetail obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.month != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            }
            if (obj.year != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            }
            var resultList = _resultListDI.SelectResult("cbo.fncsatechnologyadoptedcrud_new", param);
            return resultList;
        }
        public Result<DataTable> SaveCSATechnologyDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_loginuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginuserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_csatechnologydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.CSATechnologyDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fncsatechnologycrud_new", param);
            SaveCSATechnologyadoptedDetailNew(obj);
            return resultList;
        }

        public Result<DataTable> SaveCSATechnologyadoptedDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_loginuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginuserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_csatechnologyadopteddetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.csaTechnologyAdoptedDetails)));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fncsatechnologyadoptedcrud_new", param);
            return resultList;
        }

        public Result<string> GetCSATechnologyListNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fncsatechnologycrud_new", param);
            return resultList;
        }

        public Result<DataTable> DeleteCSATechnologyDetailNew(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fncsatechnologycrud_new", param);
            return resultList;
        }


        public Result<string> GetDecentralizedWarehousingDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if(obj.cbouserid != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.SelectResult("cbo.fndecentralizedwarehousingcrud", param);
            return resultList;
        }

        public Result<DataTable> SaveDecentralizedWarehousingDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_decentralizedwarehousingdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.DecentralizedWarehousingDetails)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fndecentralizedwarehousingcrud", param);
            return resultList;
        }

        public Result<string> GetDecentralizedWarehousingList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fndecentralizedwarehousingcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteDecentralizedWarehousingDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fndecentralizedwarehousingcrud", param);
            return resultList;
        }
        public Result<string> GetPPWarehouseDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            if (obj.month != null)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.SelectResult("cbo.fnppwarehousecrud", param);
            return resultList;
        }
        public Result<DataTable> SavePPWarehouseDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_ppwarehousedetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.pPWarehouseDetails)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnppwarehousecrud", param);
            return resultList;
        }

        public Result<string> GetPPWarehouseList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnppwarehousecrud", param);
            return resultList;
        }

        public Result<DataTable> DeletePPWarehouseDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnppwarehousecrud", param);
            return resultList;
        }

        public Result<string> GetCIIFormDetail(CIIFormDetail obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            //param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.month != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            }
            if (obj.year != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            }

            var resultList = _resultListDI.SelectResult("cbo.fnciiformcrud", param);
            return resultList;
        }

        public Result<DataTable> SaveCIIFormDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_loginuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginuserid));
            param.Add(_baseRepository.PrepareCommand("@datajson_ciiformdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.CIIFormDetails)));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fnciiformcrud", param);
            return resultList;
        }

        public Result<string> GetCIIFormList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnciiformcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteCIIFormDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.year)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnciiformcrud", param);
            return resultList;
        }

        public Result<string> GetApprovedCBOList(CBOWiseProgressModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input,obj.diu));

            var resultList = _resultListDI.SelectResult("cbo.cbowisecurrentprogressdetail", param);
            return resultList;
        }

        public Result<DataTable> SaveCBoWiseCurrentProgressDetail(CBOWiseProgressModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_cbowiseprogressdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.CBOWiseProgressDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.cbowisecurrentprogressdetail", param);
            return resultList;
        }

        public Result<string> GetCBoWiseCurrentProgressDetail(CBOWiseProgressModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.diu));
            if(!string.IsNullOrEmpty(obj.userid))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.cbowisecurrentprogressdetail", param);
            return resultList;
        }

        public Result<DataTable> DeleteCBOCurrentProgressData(CBOWiseProgressDetail obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input,obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.cbowisecurrentprogressdetail", param);
            return resultList;
        }

        public Result<string> GetOverallShareHolderCBODetail(CBOReportFilterDetail obj, string authToken)
        {
            string districts = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(districts) || districts == "0")
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.districtid);
            }
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.agencyid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, Convert.ToString(obj.agencyid)));
                //if (obj.districtid != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (obj.riu != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                if (obj.cbouserid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
                resultList = _resultListDI.SelectResult("CBO.fngetcbouserregisteredformdetailfinal", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> SaveAvailabilityOfStorageDetails(CBOStorageAvailability obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbocode));
            param.Add(_baseRepository.PrepareCommand("@datajson_storageavailabilitydetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.storageavailabilityinfo)));
            param.Add(_baseRepository.PrepareCommand("@datajson_storageavailabilitycropdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.productQuantityAvailibilities)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.storageavailabilitydetailscrud", param);
            return resultList;
        }

        public Result<string> GetStorageAvailabilityDetails(CBOStorageAvailability obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbocode));

            var resultList = _resultListDI.SelectResult("cbo.storageavailabilitydetailscrud", param);
            return resultList;
        }

        public Result<string> GetStorageAvailabilityCropDetails(CBOStorageAvailability obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbocode));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

            var resultList = _resultListDI.SelectResult("cbo.storageavailabilitydetailscrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteStorageAvailabilityCrop(CBOStorageAvailability obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.storageavailabilitydetailscrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteStorageAvailabilityDetails(CBOStorageAvailability obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.storageavailabilitydetailscrud", param);
            return resultList;
        }

        public Result<string> GetCertificateList()
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));

            resultList = _resultListDI.SelectResult("cbo.storageavailabilitydetailscrud", param);
            return resultList;
        }

        public Result<string> GetTenderEslipVSRABillReportData(CboAndDistrictDetails obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (obj.districtid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                if (obj.riuid != null && obj.riuid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
                if (obj.piuid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
                if (obj.eslipstatus != null)
                    param.Add(_baseRepository.PrepareCommand("@p_eslipstatus", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eslipstatus));
                if (obj.worktypeid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_worktypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktypeid));
                resultList = _resultListDI.SelectResult("cbo.fngettendereslipvsrabillreportdata", param);

                var result = JsonConvert.DeserializeObject<List<EslipTenderVSRABillDetailsList>>(resultList.Data);

                var projectMonitoringDetails = result.Where(p => p.UniqueTender == 1).Select(p => new EslipTenderVSRABillCBODetails()
                {
                    UniqueCBO = p.UniqueCBO,
                    UniqueTender = p.UniqueTender,
                    CboCode = p.CboCode,
                    PIU = p.PIU,
                    RIU = p.RIU,
                    DIU = p.DIU,
                    CboName = p.CboName,
                    ProposalCost = p.ProposalCost,
                    ApprovedCost = p.ApprovedCost,
                    CBOWiseTenderProgressReportANDEslipDetails = result.Where(r => r.UniqueCBO == p.UniqueCBO).AsEnumerable().
                    Select(t => new CBOWiseTenderProgressReportANDEslipDetails()
                    {
                        PIU = p.PIU,
                        RIU = p.RIU,
                        DIU = p.DIU,
                        CboName = t.CboName,
                        TenderName = t.TenderName,
                        AwardCost = t.AwardCost,
                        AwardDate = t.AwardDate,
                        EslipPerRABill = t.EslipPerRABill,
                        EslipTotalAmount = t.EslipTotalAmount,

                        RABillAmount = t.RABillAmount,
                        PercentageWorkComplete = t.PercentageWorkComplete,
                        RABillDate = t.RABillDate,
                        WorkStartDate = t.WorkStartDate,

                        FirstRABillAmount = t.FirstRABillAmount,
                        FirstRABillDate = t.FirstRABillDate,
                        SecondRABillAmount = t.SecondRABillAmount,
                        SecondRABillDate = t.SecondRABillDate,
                        ThirdRABillAmount = t.ThirdRABillAmount,
                        ThirdRABillDate = t.ThirdRABillDate,
                        FourthRABillAmount = t.FourthRABillAmount,
                        FourthRABillDate = t.FourthRABillDate,
                        FinalRABillAmount = t.FinalRABillAmount,
                        FinalRABillDate = t.FinalRABillDate,
                        eslipnumber = t.eslipnumber,
                        worktypename = t.worktypename,
                        modifiedon = t.modifiedon,
                        CboCode = t.CboCode,
                        ProposalCost = t.ProposalCost,
                        ApprovedCost = t.ApprovedCost,
                        noofdays = t.noofdays
                    }).ToList()
                }).ToList();

                var TempResult = new Result<string>();
                TempResult.Data = JsonConvert.SerializeObject(projectMonitoringDetails);
                TempResult.IsSuccess = true;
                return TempResult;

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> SaveTechnicalServiceAgencyDetails(TechnicalServiceAgency obj)
        {
             var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_technicalserviceagency", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.technicalserviceagencyinfo)));
            param.Add(_baseRepository.PrepareCommand("@datajson_contractdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.contractdetails)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.technicalserviceagencydetailscrud", param);
            return resultList;
        }

        public Result<string> GetTechnicalServiceAgencyDetailsList(TechnicalServiceAgency obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.technicalserviceagencydetailscrud", param);
            return resultList;
        }

        public Result<string> GetContractDetails(TechnicalServiceAgency obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

            var resultList = _resultListDI.SelectResult("cbo.technicalserviceagencydetailscrud", param);
            var result = JsonConvert.DeserializeObject<List<DeliverableActualWorkCompletionDetail>>(resultList.Data);

            var contractDetails = result.Where(p => p.uniquedeliverables == 1).Select(p => new ContractDetails()
            {
                uniquedeliverables = p.uniquedeliverables,
                deliverabledetails = p.deliverabledetails,
                deliverablecompletionfromdate = p.deliverablecompletionfromdate,
                deliverablecompletiontodate = p.deliverablecompletiontodate,
                deliverablecompletionperiod = p.deliverablecompletionperiod,
                paymenttype = p.paymenttype,
                DeliverableActualWorkCompletionDetails = result.Where(r => r.uniquepaymenttype == p.uniquepaymenttype).AsEnumerable().
                    Select(t => new DeliverableActualWorkCompletionDetail()
                    {
                        workcompletedfromdate = p.workcompletedfromdate,
                        workcompletedtodate = p.workcompletedtodate,
                        deliverablecompletionmonth = p.deliverablecompletionmonth,
                        delayreason = p.delayreason,
                        contractpayment = p.contractpayment,
                        paymentamount = p.paymentamount,
                        reportdate = p.reportdate,
                        reportfile = p.reportfile,
                        contractdonepayment = p.contractdonepayment,
                        Paymentmadeagainstdeliverable = p.Paymentmadeagainstdeliverable,
                        paymentdate = p.paymentdate,
                        remark = p.remark
                    }).ToList()
            }).ToList();
            var TempResult = new Result<string>();
            TempResult.Data = JsonConvert.SerializeObject(contractDetails);
            TempResult.IsSuccess = true;
            //return TempResult;
            return resultList;
        }

        public Result<DataTable> DeleteContractDetails(TechnicalServiceAgency obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

            var resultList = _resultListDI.InsertUpdateResult("cbo.technicalserviceagencydetailscrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteTechnicalServiceDetails(TechnicalServiceAgency obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

            var resultList = _resultListDI.InsertUpdateResult("cbo.technicalserviceagencydetailscrud", param);
            return resultList;
        }

        public Result<string> GetTechnicalServiceAgencyReportData(TechnicalServiceAgency obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if(obj.piuid != 0 && obj.piuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
            if (obj.assessmentid > 0 && obj.assessmentid != null)
                param.Add(_baseRepository.PrepareCommand("@p_assessmentid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.assessmentid));

            var resultList = _resultListDI.SelectResult("cbo.technicalserviceagencydetailscrud", param);

            var result = JsonConvert.DeserializeObject<List<TechnicalServiceAgencyDetailsList>>(resultList.Data);

            /* var TechnicalServiceAgencyReporDetails = result.Where(p => p.UniqueNumber == 1).Select(p => new TechnicalServiceAgencyReportData()
             {
                 UniqueNumber = p.UniqueNumber,
                 techid = p.techid,
                 piuname = p.piuname,
                 assismentname = p.assismentname,
                 technicalserviceprovidername = p.technicalserviceprovidername,
                 contractamount = p.contractamount,
                 contractsigndate = p.contractsigndate,
                 technicalServiceAgencyReportContractDetails = result.Where(r => r.UniqueDeliverabledetails == p.UniqueDeliverabledetails && r.piuname == p.piuname && r.uniquecontract == p.uniquecontract).AsEnumerable().
                 Select(t => new TechnicalServiceAgencyReportContractDetails()
                 {
                     deliverabledetails = t.deliverabledetails,
                     deliverablecompletionperiod = t.deliverablecompletionperiod,
                     paymenttype = t.paymenttype,
                     partpaymenttype = t.partpaymenttype,
                     paymentWiseTSAReportData = result.Where(x=>x.UniquedeliverabledetailsNumber == t.UniquedeliverabledetailsNumber).AsEnumerable().
                     Select(pt => new TechnicalServiceAgencyReportContractDetails()
                     {
                         actualperiod = pt.actualperiod,
                         delayreason = pt.delayreason,
                         contractpayment = pt.contractpayment,
                         reportdate = pt.reportdate,
                         billamount = pt.billamount,
                         paymentmadeagainstdeliverable = pt.paymentmadeagainstdeliverable,
                         pendingbill = pt.pendingbill,
                         paymentdate = pt.paymentdate,
                         actualworkdescription = pt.actualworkdescription,
                         reportfile = pt.reportfile,
                         paymenttype = pt.paymenttype,
                         partpaymenttype = pt.partpaymenttype
                     }).ToList()
                 }).ToList()
             }).ToList();*/



            var TechnicalServiceAgencyReporDetails =
            result
            //.Where(x => x.techid == 11)
            .GroupBy(x => x.techid)
            .Select(techGroup => new TechnicalServiceAgencyReportData
            {
                techid = techGroup.Key,
                UniqueNumber = techGroup.First().UniqueNumber,
                //techid = techGroup.First().techid,
                piuname = techGroup.First().piuname,
                assismentname = techGroup.First().assismentname,
                technicalserviceprovidername = techGroup.First().technicalserviceprovidername,
                contractamount = techGroup.First().contractamount,
                contractsigndate = techGroup.First().contractsigndate,
                technicalServiceAgencyReportContractDetails =
                    techGroup
                    .GroupBy(d => d.UniquedeliverabledetailsNumber) 
                    .Select(deliverableGroup => new TechnicalServiceAgencyReportContractDetails
                    {
                        //uniquedeliverabledetailsnumber = deliverableGroup.Key,
                        //deliverabledetails = deliverableGroup.First().deliverabledetails,

                        deliverabledetails = deliverableGroup.First().deliverabledetails,
                        deliverablecompletionperiod = deliverableGroup.First().deliverablecompletionperiod,
                        paymenttype = deliverableGroup.First().paymenttype,
                        partpaymenttype = deliverableGroup.First().partpaymenttype,
                        //deliverablecompletionperiod = deliverableGroup.First().deliverablecompletionperiod,

                        paymentWiseTSAReportData =
                            deliverableGroup.Select(c => new TechnicalServiceAgencyReportContractDetails
                            {
                                //uniquecontract = c.uniquecontract,
                                paymenttype = c.paymenttype,
                                partpaymenttype = c.partpaymenttype,
                                actualperiod = c.actualperiod,
                                delayreason = c.delayreason,
                                contractpayment = c.contractpayment,
                                reportdate = c.reportdate,
                                billamount = c.billamount,
                                paymentmadeagainstdeliverable = c.paymentmadeagainstdeliverable,
                                pendingbill = c.pendingbill,
                                paymentdate = c.paymentdate,
                                actualworkdescription = c.actualworkdescription,
                                reportfile = c.reportfile
                            }).ToList()
                    }).ToList()
            }).ToList();

            var TempResult = new Result<string>();
            TempResult.Data = JsonConvert.SerializeObject(TechnicalServiceAgencyReporDetails);
            TempResult.IsSuccess = true;
            return TempResult;
            //return resultList;
        }

        public Result<string> GetAssessmentList(TechnicalServiceAgency obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.piuid != 0 && obj.piuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));

            var resultList = _resultListDI.SelectResult("cbo.technicalserviceagencydetailscrud", param);

            return resultList;

        }

        public Result<string> GetCboFinanceDetailsReportData(cboFinanceDetailsReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.piuid > 0 && obj.piuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_piuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piuid));
            if (obj.diuid > 0 && obj.diuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_diuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
            if (obj.riuid > 0 && obj.riuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_riuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riuid));
            if (obj.loancasetypeid > 0 && obj.loancasetypeid != null)
                param.Add(_baseRepository.PrepareCommand("@p_loancasetypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.loancasetypeid));

            var resultList = _resultListDI.SelectResult("cbo.cbofinancedetailsreport", param);

            return resultList;

        }

        public Result<string> GetCBODetailType(DropdownModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);

            return resultList;
            
        }

        public Result<string> GetMarketSurplusMajoCropDetail(MrketSurPlusMajoCropData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            if(obj.piu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
            if(obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if(obj.diu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
            if (!string.IsNullOrEmpty(obj.crop))
                param.Add(_baseRepository.PrepareCommand("@p_crop", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.crop));
            var resultList = ResultList.SelectResult("cbo.fngetmarketsurplusmajorcropdetail", param);

            return resultList;
        }

        public Result<DataTable> SaveLoanProcessTrackingDetail(LoanProcessTrackingData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_loanprocesstrackdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnloanprocesstrackingdetailcrud", param);
            return resultList;
        }

        public Result<string> GetCBOWiseLoanProcessTrackingDetail(LoanProcessTrackingData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if (obj.id > 0)
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            if (!string.IsNullOrEmpty(obj.cbonumber))
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            if (!string.IsNullOrEmpty(obj.userid))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            
            var resultList = ResultList.SelectResult("cbo.fnloanprocesstrackingdetailcrud", param);

            return resultList;
        }

        public Result<string> GetLoanProcessTrackingReportData(LoanProcessTrackingData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            if (obj.piu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
            if (obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (obj.diu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));

            var resultList = ResultList.SelectResult("cbo.fnloanprocesstrackingdetailcrud", param);

            return resultList;
        }

        public Result<string> GetCBOReviewDashboardData(CBOReviewDashboardModel obj, string authToken)
        {
            string districts = Convert.ToString(obj.diu);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();


                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.diu);
            }
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (!string.IsNullOrEmpty(obj.piu))
                param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
            if (obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (!string.IsNullOrEmpty(districts))
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
            if(!string.IsNullOrEmpty(obj.userid))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.formid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formid));
            if(obj.worktype > 0)
                param.Add(_baseRepository.PrepareCommand("@p_worktype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktype));
            if (obj.workcomplete > 0)
                param.Add(_baseRepository.PrepareCommand("@p_workcomplete", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.workcomplete));
            if (obj.projecttype > 0)
                param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projecttype));
            var resultList = ResultList.SelectResult("cbo.fngetcboreviewdashboarddata", param);

            return resultList;
        }

        public Result<string> GetInfrastructureList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            var resultList = ResultList.SelectResult("cbo.fnppmapmonthlydetails", param);

            return resultList;
        }

        public Result<string> GetFinancialMonthdetails()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));

            var resultList = ResultList.SelectResult("cbo.fnppmapmonthlydetails", param);

            return resultList;
        }

        public Result<DataTable> SavePPMapMonthlyDetails(PPMapMonthlyDetails obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));

            param.Add(_baseRepository.PrepareCommand("@datajson_ppmapmonthlydetail", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnppmapmonthlydetails", param);
            return resultList;
        }

        public Result<string> GetPPMapMonthlyDetailsList(PPMapMonthlyDetails obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = ResultList.SelectResult("cbo.fnppmapmonthlydetails", param);

            return resultList;
        }

        public Result<DataTable> DeletePPMapMonthlyDetails(PPMapMonthlyDetails obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.id > 0)
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

            var resultList = ResultList.InsertUpdateResult("cbo.fnppmapmonthlydetails", param);

            return resultList;
        }

        public Result<string> GetPPMapMonthlyReportCropDetails(PPMapMonthlyReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if(obj.crop != null)
                param.Add(_baseRepository.PrepareCommand("@p_crop", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.crop));
            if (obj.diu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
            if (obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (obj.piu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
            if (obj.yearid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));


            var resultList = ResultList.SelectResult("cbo.fnppmapmonthlydetails", param);

            return resultList;
        }

        public Result<string> GetCropWiseCBODetails(PPMapMonthlyReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.crop != null)
                param.Add(_baseRepository.PrepareCommand("@p_crop", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.crop));
            if (obj.diu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
            if (obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (obj.piu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
            if (obj.yearid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));

            var resultList = ResultList.SelectResult("cbo.fnppmapmonthlydetails", param);

            return resultList;
        }

        public Result<string> PPMapDistrictWiseCBOCount(PPMapMonthlyReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            
            if (obj.diu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
            
            var resultList = ResultList.SelectResult("cbo.fnppmapmonthlydetails", param);

            return resultList;
        }

        public Result<string> GetPublicPPMapMonthlyChartData()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 10));

            var resultList = ResultList.SelectResult("cbo.fnppmapmonthlydetails", param);

            return resultList;
        }

        public Result<string> GetBidderReport(BidderReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.riu > 0 && obj.riu != null)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                if (obj.diu > 0 && obj.diu != null)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
                if (obj.state > 0 && obj.state != null)
                    param.Add(_baseRepository.PrepareCommand("@p_state", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.state));
                resultList = _resultListDI.SelectResult("cbo.fnbidderreport", param);

                var result = JsonConvert.DeserializeObject<List<BidderReportDetailsList>>(resultList.Data);

                var TechnicalServiceAgencyReporDetails = result.Where(p => p.UniqueNumber == 1).Select(p => new BidderReportData()
                {
                    UniqueNumber = p.UniqueNumber,
                    diu = p.diu,
                    riu = p.riu,
                    compnaystate = p.compnaystate,
                    organizationtype = p.organizationtype,
                    companyname = p.companyname,
                    registrationno = p.registrationno,
                    firmregistrationdate = p.firmregistrationdate,
                    contractpersonname = p.contractpersonname,
                    mobileno = p.mobileno,
                    alternatemobileno = p.alternatemobileno,
                    emailid = p.emailid,
                    companyaddress = p.companyaddress,
                    compnaypincode = p.compnaypincode,
                    businessnature = p.businessnature,
                    ismachinemanufactureservice = p.ismachinemanufactureservice,
                    manufacturedistrict = p.manufacturedistrict,
                    BidderMachineDetails = result.Where(r => r.Uniquemachinedetails == p.Uniquemachinedetails && r.uniqueregistration == p.uniqueregistration).AsEnumerable().
                    Select(pt => new BidderMachineDetails()
                    {
                        machineryname = pt.machineryname,
                        machinetype = pt.machinetype,
                        capacityname = pt.capacityname
                       
                    }).ToList()
                }).ToList();

                var TempResult = new Result<string>();
                TempResult.Data = JsonConvert.SerializeObject(TechnicalServiceAgencyReporDetails);
                TempResult.IsSuccess = true;
                return TempResult;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
        }

        public Result<DataTable> GetCIIApprovedSubProjectList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 23));

                resultList = _resultListDI.InsertUpdateResult("cbo.fngetalldropdownlist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get financial year list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetDIUWiseCBOStatusReportData(DIUWiseCBOStatusModel obj,string authToken)
        {
            string districts = Convert.ToString(obj.diu);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();


                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.diu);
            }
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (!string.IsNullOrEmpty(obj.piu))
                param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
            if (obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (!string.IsNullOrEmpty(districts))
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
            if (!string.IsNullOrEmpty(obj.userid))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.worktype > 0)
                param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.worktype));
           
            var resultList = ResultList.SelectResult("cbo.fngetdiuwisecbostatusreportdata", param);

            return resultList;
        }

        public Result<DataTable> SaveExitPolicyDetails(CBOExitPolicyModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@datajson_exitpolicydetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.cboexitpolicymobilecrud", param);
            return resultList;
        }

        public Result<string> GetExitPolicyDetails(CBOExitPolicyModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                resultList = _resultListDI.SelectResult("CBO.cboexitpolicymobilecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
    }
}