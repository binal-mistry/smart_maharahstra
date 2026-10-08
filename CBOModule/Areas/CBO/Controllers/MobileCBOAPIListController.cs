using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using CBOModule.Areas.Shared.Models;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http.Results;
using TheArtOfDev.HtmlRenderer.Core;
using ZXing;
using static CBOModule.Areas.CBO.Models.EslipModel;
//using Telerik.Web.Spreadsheet;
//using Telerik.Web;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileCBOAPIListController : ControllerBase
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICBOAPIList _ICBOAPIList;
        private readonly ICBOFPPAPIList _ICBOFPPAPIList;
        private readonly ICBOregistration _ICBOregistration;
        ICustomLogger _customLogger;
        string page = "CBO API List";
        private IHostingEnvironment _hostingEnvironment;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private string UserManagementUrl = string.Empty;
        private readonly IConfiguration Configuration;
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        public MobileCBOAPIListController(ICustomLogger customLogger, ICBOAPIList icboapiList, IHostingEnvironment environment, IConfiguration Configuration, ICBOFPPAPIList icboFPPAPIList, ICBOregistration icboRegistration)
        {
            var AppConfig = new AppSettings();
            Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);
            _customLogger = customLogger;
            _ICBOAPIList = icboapiList;
            _hostingEnvironment = environment;
            UserManagementUrl = AppConfig.UserManagementAPIUrl;
            _ICBOFPPAPIList = icboFPPAPIList;
            _ICBOregistration = icboRegistration;
        }
        [HttpPost, Route("GetPrimarySanctionDetails")]
        public IActionResult GetPrimarySanctionDetails(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            PrimarySanctionDetails result = new PrimarySanctionDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GenerateUniqueCBOCOde(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //var data = JsonConvert.SerializeObject(resultList.Data);
                    var output = JsonConvert.DeserializeObject<List<dynamic>>(resultList.Data);
                    if (output[0].v_isnewcbo == false)
                    {
                        result.cbotypemastername = output[0].cbotypemastername;
                        result.Format1Details = new Format1Details();
                        result.Format1Details.basicdetailid = output[0].basicdetailid;
                        result.Format1Details.masterid = output[0].masterid;
                        result.Format1Details.cbonumber = output[0].cbonumber;
                        result.Format1Details.cboname = output[0].cboname;
                        result.Format1Details.cbofinancialdetails = new List<Cbofinancialdetails>();
                        //result.Format1Details.cbofinancialdetails = new List<AuditReportBalanceSheetDetails>();
                        //var rpc = output[0].cbofinancialdetails.AuditReportBalanceSheet.ToString()
                        result.Format1Details.cbofinancialdetails = JsonConvert.DeserializeObject<List<Cbofinancialdetails>>(output[0].cbofinancialdetails.ToString());
                        if (result?.Format1Details?.cbofinancialdetails != null)
                        {
                            for (int i = 0; i < result.Format1Details.cbofinancialdetails.Count; i++)
                            {
                                result.Format1Details.cbofinancialdetails[i].AuditReportBalanceSheetDetails = new List<dynamic>();
                                if (result.Format1Details.cbofinancialdetails[i].AuditReportBalanceSheet != null)
                                {
                                    result.Format1Details.cbofinancialdetails[i].AuditReportBalanceSheetDetails = JsonConvert.DeserializeObject<List<dynamic>>(result.Format1Details.cbofinancialdetails[i].AuditReportBalanceSheet.ToString());
                                }
                            }
                        }
                        result.Format1Details.cbotypename = output[0].cbotypename;
                        result.Format1Details.promotedbyname = output[0].promotedbyname;
                        result.Format1Details.communicationaddress = output[0].communicationaddress;
                        result.Format1Details.districtname = output[0].districtname;
                        result.Format1Details.talukaname = output[0].talukaname;
                        result.Format1Details.villagename = output[0].villagename;
                        result.Format1Details.compincode = output[0].compincode;
                        result.Format1Details.regpincode = output[0].regpincode;
                        result.Format1Details.rdfirstname = output[0].rdfirstname;
                        result.Format1Details.rdmiddlename = output[0].rdmiddlename;
                        result.Format1Details.rdlastname = output[0].rdlastname;
                        result.Format1Details.rdaddress = output[0].rdaddress;
                        result.Format1Details.rdpincode = output[0].rdpincode;
                        result.Format1Details.rdmobileno = output[0].rdmobileno;
                        result.Format1Details.rdemailid = output[0].rdemailid;
                        result.Format1Details.communityname = output[0].communityname;
                        result.Format1Details.registrationdate = output[0].registrationdate;
                        result.Format1Details.registrationno = output[0].registrationno;
                        result.Format1Details.sharecapital = output[0].sharecapital;
                        result.Format1Details.noofshareholders = Convert.ToInt32(output[0].noofshareholders);
                        result.Format1Details.cbocropproductionshareholdersdetail = new List<Cbocropproductionshareholdersdetail>();
                        result.Format1Details.cbocropproductionshareholdersdetail = JsonConvert.DeserializeObject<List<Cbocropproductionshareholdersdetail>>(output[0].cbocropproductionshareholdersdetail.ToString());
                        //result.Format1Details = (new Format1Details()
                        //{
                        //    basicdetailid = output[0].basicdetailid,
                        //    masterid = output[0].masterid,
                        //    cbonumber = output[0].cbonumber,
                        //    cboname = output[0].cboname,
                        //    cbotypename = output[0].cbotypename,
                        //    promotedbyname = output[0].promotedbyname,
                        //    communicationaddress = output[0].communicationaddress,
                        //    districtname = output[0].districtname,
                        //    talukaname = output[0].talukaname,
                        //    villagename = output[0].villagename,
                        //    compincode = output[0].compincode,
                        //    regpincode = output[0].regpincode,
                        //    rdfirstname = output[0].rdfirstname,
                        //    rdmiddlename = output[0].rdmiddlename,
                        //    rdlastname = output[0].rdlastname,
                        //    rdaddress = output[0].rdaddress,
                        //    rdpincode = output[0].rdpincode,
                        //    rdmobileno = output[0].rdmobileno,
                        //    rdemailid = output[0].rdemailid,
                        //    communityname = output[0].communityname,
                        //    registrationdate = output[0].registrationdate,
                        //    registrationno = output[0].registrationno,
                        //    sharecapital = output[0].sharecapital,
                        //    noofshareholders = Convert.ToInt32(output[0].noofshareholders),
                        //    cbofinancialdetails = JsonConvert.DeserializeObject<List<Cbofinancialdetails>>(output[0].cbofinancialdetails.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "").ToString()),
                        //    cbocropproductionshareholdersdetail = JsonConvert.DeserializeObject<List<Cbocropproductionshareholdersdetail>>(output[0].cbocropproductionshareholdersdetail.ToString()),
                        //});
                        //var someType = JsonConvert.DeserializeObject<List<dynamic>>(output[0].cbofinancialdetails.ToString());
                        result.Format2Details = (new Format2Details()
                        {
                            f2detailid = output[0].f2detailid,
                            buyername = output[0].buyername,
                            regunderact = output[0].regunderact,
                            f2registrationno = output[0].f2registrationno,
                            responsibleperson = output[0].responsibleperson,
                            mobileno = output[0].mobileno,
                            address = output[0].address,
                            aboutbuyer = output[0].aboutbuyer,
                            infrastructuredetails = JsonConvert.DeserializeObject<List<Infrastructuredetails>>(output[0].infrastructuredetails.ToString()),
                        });
                        result.Format3Details = (new Format3Details()
                        {
                            f4detailid = output[0].f4detailid,
                            subprojectobjectives = output[0].subprojectobjectives,
                            proposedinterventionssubproject = JsonConvert.DeserializeObject<List<Proposedinterventionssubproject>>(output[0].proposedinterventionssubproject.ToString()),
                        });

                        //return Ok(JsonConvert.SerializeObject(resultList));
                        //return Ok(result);
                        result1.data = result;
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Record Not Found!";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        //return BadRequest(JsonConvert.SerializeObject(resultList));
                        return NotFound(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetFPPSectionDetails")]
        public IActionResult GetFPPSectionDetails(cbodetails obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            FPPSectionDetailsResponse result = new FPPSectionDetailsResponse();
            FPPSection1DetailsResponse result2 = new FPPSection1DetailsResponse();
            FPPSection2DetailsResponse result3 = new FPPSection2DetailsResponse();
            FPPSection3DetailsResponse result4 = new FPPSection3DetailsResponse();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                GeneralinformationModel obj1 = new GeneralinformationModel();
                obj1.userId = obj.userid;
                obj1.cbonumber = obj.cbonumber;
                var resultList = _ICBOFPPAPIList.GetGeneralinformationMasterData(obj1);
                result.fppsection1detailsresponse = new FPPSection1DetailsResponse();
                result.fppsection2detailsresponse = new FPPSection2DetailsResponse();
                result.fppsection3detailsresponse = new FPPSection3DetailsResponse();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //var data = JsonConvert.SerializeObject(resultList.Data);
                    var output = JsonConvert.DeserializeObject<List<GeneralinformationModel>>(resultList.Data);
                    result.fppsection1detailsresponse.generalinformation = new GeneralinformationModel();
                    if (output.Count > 0)
                    {
                        result2.generalinformation = output[0];

                        result.fppsection1detailsresponse.generalinformation = result2.generalinformation;
                    }

                    //result2.generalinformation = (new GeneralinformationModel()
                    //{
                    //    id = output[0].id,
                    //    cbonumber = output[0].cbonumber,
                    //    communitybasedorganizationname = output[0].communitybasedorganizationname,
                    //    address = output[0].address,
                    //    name = output[0].name,
                    //    designation = output[0].designation,
                    //    mobilenumber = output[0].mobilenumber,
                    //    email = output[0].email,
                    //    isactive = output[0].isactive,
                    //    userId = "test",
                    //    createdon = "test"
                    //});
                    //result1.data = result;
                    //result1.ReturnStatus = true;
                    //result1.ReturnMessage = "Success";
                    //result1.ResponseCode = (int)HttpStatusCode.OK;
                    //return Ok(result1);
                }

                AboutRegistrationOrganizationModel obj2 = new AboutRegistrationOrganizationModel();
                obj2.userid = obj.userid;
                obj2.cbonumber = obj.cbonumber;
                var resultList1 = _ICBOFPPAPIList.GetAboutRegistrationOrganizationMasterData(obj2);
                if (resultList1.IsSuccess && resultList1.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<AboutRegistrationOrganizationModel>>(resultList1.Data);
                    result.fppsection1detailsresponse.aboutregistrationorganizationmodel = new AboutRegistrationOrganizationModel();
                    if (output.Count > 0)
                    {
                        result2.aboutregistrationorganizationmodel = output[0];
                        result.fppsection1detailsresponse.aboutregistrationorganizationmodel = result2.aboutregistrationorganizationmodel;
                    }
                }

                ShareholdersDetailsCBOModel obj3 = new ShareholdersDetailsCBOModel();
                obj3.userid = obj.userid;
                obj3.cbonumber = obj.cbonumber;
                var resultList2 = _ICBOFPPAPIList.GetShareholdersDetailsCBOMasterData(obj3);
                if (resultList2.IsSuccess && resultList2.Data != null)
                {
                    result2.shareholdersdetailscbomodel = new List<shareholdersdetailscbomaster>();
                    result2.shareholdersdetailscbomodel = JsonConvert.DeserializeObject<List<shareholdersdetailscbomaster>>(resultList2.Data);
                    result.fppsection1detailsresponse.shareholdersdetailscbomodel = new List<shareholdersdetailscbomaster>();
                    result.fppsection1detailsresponse.shareholdersdetailscbomodel = result2.shareholdersdetailscbomodel;
                }

                DetailsBoardMemebersModel obj4 = new DetailsBoardMemebersModel();
                obj4.userid = obj.userid;
                obj4.cbonumber = obj.cbonumber;
                var resultList3 = _ICBOFPPAPIList.GetDetailsBoardMemebersMasterData(obj4);
                if (resultList3.IsSuccess && resultList3.Data != null)
                {
                    result2.detailsBoardMemebersdatalists = new List<DetailsBoardMemebersdatalist>();
                    result2.detailsBoardMemebersdatalists = JsonConvert.DeserializeObject<List<DetailsBoardMemebersdatalist>>(resultList3.Data);
                    result.fppsection1detailsresponse.detailsBoardMemebersdatalists = new List<DetailsBoardMemebersdatalist>();
                    result.fppsection1detailsresponse.detailsBoardMemebersdatalists = result2.detailsBoardMemebersdatalists;
                }

                LicensesObtainedCBODetailsModel obj5 = new LicensesObtainedCBODetailsModel();
                obj5.userid = obj.userid;
                obj5.cbonumber = obj.cbonumber;
                var resultList4 = _ICBOFPPAPIList.GetLicensesObtainedCBODetailsMasterData(obj5);
                if (resultList4.IsSuccess && resultList4.Data != null)
                {
                    result2.licensesObtainedCBODetailslists = new List<LicensesObtainedCBODetailslist>();
                    result2.licensesObtainedCBODetailslists = JsonConvert.DeserializeObject<List<LicensesObtainedCBODetailslist>>(resultList4.Data);
                    result.fppsection1detailsresponse.licensesObtainedCBODetailslists = new List<LicensesObtainedCBODetailslist>();
                    result.fppsection1detailsresponse.licensesObtainedCBODetailslists = result2.licensesObtainedCBODetailslists;
                }

                MajorCropsDetailsSelectedsubProjectModel obj6 = new MajorCropsDetailsSelectedsubProjectModel();
                obj6.userid = obj.userid;
                obj6.cbonumber = obj.cbonumber;
                var resultList5 = _ICBOFPPAPIList.GetMajorCropsDetailsSelectedsubProjectMasterData(obj6);
                if (resultList5.IsSuccess && resultList5.Data != null)
                {
                    result3.majorcropsdetailsselectedsubprojectmodellist = new List<MajorCropsDetailsSelectedsubProjectModellist>();
                    result3.majorcropsdetailsselectedsubprojectmodellist = JsonConvert.DeserializeObject<List<MajorCropsDetailsSelectedsubProjectModellist>>(resultList5.Data);
                    result.fppsection2detailsresponse.majorcropsdetailsselectedsubprojectmodellist = new List<MajorCropsDetailsSelectedsubProjectModellist>();
                    result.fppsection2detailsresponse.majorcropsdetailsselectedsubprojectmodellist = result3.majorcropsdetailsselectedsubprojectmodellist;
                }

                FPPSectionThree obj7 = new FPPSectionThree();
                obj7.UserId = obj.userid;
                obj7.CBONumber = obj.cbonumber;
                var resultList6 = _ICBOAPIList.getFPPSectionThreeDetails(obj7);
                if (resultList6.IsSuccess && resultList6.Data != null)
                {
                    //result4.majorcropsdetailsselectedsubprojectmodel = new List<MajorCropsDetailsSelectedsubProjectModel>();
                    var resultdata = JsonConvert.DeserializeObject<List<FPPSection3DetailsResponse>>(resultList6.Data);
                    if (resultdata.Count > 0)
                    {
                        result.fppsection3detailsresponse.proposedsubprojectname = resultdata[0].proposedsubprojectname;
                        result.fppsection3detailsresponse.decidedpriceofcommodity = resultdata[0].decidedpriceofcommodity;
                        result.fppsection3detailsresponse.proposedsubjecttypeid = resultdata[0].proposedsubjecttypeid;
                        result.fppsection3detailsresponse.proposedsubjecttypename = resultdata[0].proposedsubjecttypename;
                        result.fppsection3detailsresponse.fincancialyearid = resultdata[0].fincancialyearid;
                        result.fppsection3detailsresponse.financialyear = resultdata[0].financialyear;
                    }
                    //result.fppsection3detailsresponse.majorcropsdetailsselectedsubprojectmodel = result3.majorcropsdetailsselectedsubprojectmodel;
                }

                var resultList7 = _ICBOAPIList.getFPPSectionThreeInfraStrtuctureDetails(obj7);
                if (resultList7.IsSuccess && resultList7.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<InfrastructureDetails>>(resultList7.Data);
                    result4.InfrastructureDetails = new InfrastructureDetails();
                    if (output.Count > 0)
                    {
                        result4.InfrastructureDetails = output[0];
                    }
                    //result4.InfrastructureDetails = JsonConvert.DeserializeObject<InfrastructureDetails>(resultList7.Data);
                    result.fppsection3detailsresponse.InfrastructureDetails = new InfrastructureDetails();
                    result.fppsection3detailsresponse.InfrastructureDetails = result4.InfrastructureDetails;
                }

                var resultList8 = _ICBOAPIList.getFPPSectionThreeBuyerDetails(obj7);
                if (resultList8.IsSuccess && resultList8.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<BuyersDetails>>(resultList8.Data);
                    result4.BuyersDetails = new BuyersDetails();
                    if (output.Count > 0)
                    {
                        result4.BuyersDetails = output[0];
                    }
                    //result4.InfrastructureDetails = JsonConvert.DeserializeObject<InfrastructureDetails>(resultList7.Data);
                    result.fppsection3detailsresponse.BuyersDetails = new BuyersDetails();
                    result.fppsection3detailsresponse.BuyersDetails = result4.BuyersDetails;
                }

                var resultList9 = _ICBOAPIList.getFPPSectionThreeQualityofAgriProduceDetails(obj7);
                if (resultList9.IsSuccess && resultList9.Data != null)
                {
                    result4.QualityofAgriProduceModel = new List<QualityofAgriProduceModel>();
                    result4.QualityofAgriProduceModel = JsonConvert.DeserializeObject<List<QualityofAgriProduceModel>>(resultList9.Data);
                    result.fppsection3detailsresponse.QualityofAgriProduceModel = new List<QualityofAgriProduceModel>();
                    result.fppsection3detailsresponse.QualityofAgriProduceModel = result4.QualityofAgriProduceModel;
                }

                var resultList10 = _ICBOAPIList.getFPPSectionThreeProposedObjectivesDetails(obj7);
                if (resultList10.IsSuccess && resultList10.Data != null)
                {
                    result4.ProposedobjectiveModel = new List<ProposedobjectiveModel>();
                    result4.ProposedobjectiveModel = JsonConvert.DeserializeObject<List<ProposedobjectiveModel>>(resultList10.Data);
                    result.fppsection3detailsresponse.ProposedobjectiveModel = new List<ProposedobjectiveModel>();
                    result.fppsection3detailsresponse.ProposedobjectiveModel = result4.ProposedobjectiveModel;
                }

                var resultList11 = _ICBOAPIList.getFPPSectionThreeAgriProduceAggregationsDetails(obj7);
                if (resultList11.IsSuccess && resultList11.Data != null)
                {
                    result4.AgriProduceAggregationModel = new List<AgriProduceAggregationModel>();
                    result4.AgriProduceAggregationModel = JsonConvert.DeserializeObject<List<AgriProduceAggregationModel>>(resultList11.Data);
                    result.fppsection3detailsresponse.AgriProduceAggregationModel = new List<AgriProduceAggregationModel>();
                    result.fppsection3detailsresponse.AgriProduceAggregationModel = result4.AgriProduceAggregationModel;
                }

                var resultList12 = _ICBOAPIList.getFPPSectionThreeKeyComponenetsDetails(obj7);
                if (resultList12.IsSuccess && resultList12.Data != null)
                {
                    result4.BusinessActivitiesComponenets = new List<BusinessActivitiesComponenetsModel>();
                    result4.BusinessActivitiesComponenets = JsonConvert.DeserializeObject<List<BusinessActivitiesComponenetsModel>>(resultList12.Data);
                    result.fppsection3detailsresponse.BusinessActivitiesComponenets = new List<BusinessActivitiesComponenetsModel>();
                    result.fppsection3detailsresponse.BusinessActivitiesComponenets = result4.BusinessActivitiesComponenets;
                }

                result1.data = result;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("UpdateLatLongFPPSectionThreePhase2Details")]
        public IActionResult UpdateLatLongFPPSectionThreePhase2Details(FPPSectionThreePhase2Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.UpdateLatLongFPPSectionThreePhase2Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        result1.ReturnMessage = "Latitude Longitude Updated Successfully";
                        result1.ReturnStatus = true;
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        result1.ReturnMessage = "Latitude Longitude Updated Successfully";
                        result1.ReturnStatus = true;
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        result1.ReturnMessage = "Record Not Found";
                        result1.ReturnStatus = false;
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return NotFound(result1);
                    }
                    else
                    {
                        result1.ReturnMessage = "Error while updating Latitude Longitude";
                        result1.ReturnStatus = false;
                        result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        return BadRequest(result1);
                    }
                }
                result1.ReturnMessage = "Error while updating Latitude Longitude";
                result1.ReturnStatus = false;
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnMessage = "Error while updating Latitude Longitude";
                result1.ReturnStatus = false;
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetProgressReportDefaultDetails")]
        public IActionResult GetProgressReportDefaultDetails(DropdownModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProgressReportDefaultDropDownDetails result = new ProgressReportDefaultDropDownDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                obj.check = 12;
                var resultList = _ICBOAPIList.GetProgressReportWorkType(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.progressreportworktypelist = new List<ProgressReportWorkTypeList>();
                    result.progressreportworktypelist = JsonConvert.DeserializeObject<List<ProgressReportWorkTypeList>>(resultList.Data);
                }
                obj.check = 13;
                var resultList1 = _ICBOAPIList.GetProgressReportTenderListData(obj);
                if (resultList1.IsSuccess && resultList.Data != null)
                {
                    result.progressreporttenderlist = new List<ProgressReportTenderList>();
                    result.progressreporttenderlist = JsonConvert.DeserializeObject<List<ProgressReportTenderList>>(resultList1.Data);
                }
                result1.data = result;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetProgressReportLabelList")]
        public IActionResult GetProgressReportLabelList(ProgressReportModel obj)
        {
            ProgressReportLabelListDetails result = new ProgressReportLabelListDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportLabelList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.progressreportlabellist = new List<ProgressReportLabelList>();
                    result.progressreportlabellist = JsonConvert.DeserializeObject<List<ProgressReportLabelList>>(resultList.Data);
                }
                result1.data = result;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("InsertProgressReportDetail")]
        public IActionResult InsertProgressReportDetail(ProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.InsertProgressReportDetailApp(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == -1)
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Already Exists";
                        result1.ResponseCode = (int)HttpStatusCode.Unauthorized;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetProgressReportDetailList")]
        public IActionResult GetProgressReportDetailList(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProgressReportDetailList result = new ProgressReportDetailList();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportDetailList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.progressreportdetaillistdetails = new List<Progressreportdetaillistdetails>();
                    result.progressreportdetaillistdetails = JsonConvert.DeserializeObject<List<Progressreportdetaillistdetails>>(resultList.Data);
                    for (int i = 0; i < result.progressreportdetaillistdetails.Count; i++)
                    {
                        result.progressreportdetaillistdetails[i].filenames = new List<dynamic>();
                        if (result.progressreportdetaillistdetails[i].filename != null)
                        {
                            result.progressreportdetaillistdetails[i].filenames = JsonConvert.DeserializeObject<List<dynamic>>(result.progressreportdetaillistdetails[i].filename.ToString());
                        }
                        result.progressreportdetaillistdetails[i].vilagenames = new List<dynamic>();
                        if (result.progressreportdetaillistdetails[i].vilagename != null)
                        {
                            result.progressreportdetaillistdetails[i].vilagenames = JsonConvert.DeserializeObject<List<dynamic>>(result.progressreportdetaillistdetails[i].vilagename.ToString());
                        }
                        result.progressreportdetaillistdetails[i].dateandtimes = new List<dynamic>();
                        if (result.progressreportdetaillistdetails[i].dateandtime != null)
                        {
                            result.progressreportdetaillistdetails[i].dateandtimes = JsonConvert.DeserializeObject<List<dynamic>>(result.progressreportdetaillistdetails[i].dateandtime.ToString());
                        }
                    }
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetProgressReportDataByID")]
        public IActionResult GetProgressReportDataByID(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportDataByID(obj);
                ProgressReportModel obj1 = new ProgressReportModel();
                obj1.ProgressReportBillDetail = new List<ProgressReportBillDetailModel>();
                TransactionStatusforalldata result1 = new TransactionStatusforalldata();
                ProgressReportBillDetailModel request1 = new ProgressReportBillDetailModel();
                ProgressReportBillDetailModel request2 = new ProgressReportBillDetailModel();
                ProgressReportBillDetailModel request3 = new ProgressReportBillDetailModel();
                ProgressReportBillDetailModel request4 = new ProgressReportBillDetailModel();
                ProgressReportBillDetailModel request5 = new ProgressReportBillDetailModel();
                ProgressReportBillDetailModel request6 = new ProgressReportBillDetailModel();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    //result = JsonConvert.DeserializeObject<ProgressReportModel>(resultList.Data);
                    var output = JsonConvert.DeserializeObject<List<dynamic>>(resultList.Data);
                    for (int i = 0; i < output.Count; i++)
                    {
                        if (output[i].billdetailid == 1)
                        {
                            obj1.id = output[i].id;
                            obj1.cboNumber = output[i].cbonumber;
                            obj1.UserId = output[i].userid;
                            obj1.tenderid = output[i].tenderid;
                            obj1.worktypeid = output[i].worktypeid;
                            obj1.progressdate = output[i].progressdate;
                            obj1.workcompleteid = output[i].workcompleteid;
                            obj1.workfilename = output[i].workfilename;
                            obj1.worktypename = output[i].worktypename;
                            obj1.percentageworkcomplete = output[i].percentageworkcomplete;
                            obj1.tendername = output[i].tendername;
                            obj1.workdescription = output[i].workdescription;
                            obj1.vilagename = output[i].vilagename;
                            obj1.dateandtime = output[i].dateandtime;
                            obj1.workfilenames = new List<dynamic>();
                            obj1.vilagenames = new List<dynamic>();
                            obj1.dateandtimes = new List<dynamic>();
                            if (obj1.workfilename != null)
                            {
                                obj1.workfilenames = JsonConvert.DeserializeObject<List<dynamic>>(obj1.workfilename.ToString());
                            }
                            if (obj1.vilagename != null)
                            {
                                obj1.vilagenames = JsonConvert.DeserializeObject<List<dynamic>>(obj1.vilagename.ToString());
                            }
                            if (obj1.dateandtime != null)
                            {
                                obj1.dateandtimes = JsonConvert.DeserializeObject<List<dynamic>>(obj1.dateandtime.ToString());
                            }
                            obj1.remark = output[i].remark;
                            obj1.amount = output[i].amount;
                            obj1.latlong = output[i].latlong;
                            if (obj1.latlong != null)
                            {
                                obj1.latlongs = JsonConvert.DeserializeObject<List<dynamic>>(obj1.latlong.ToString());
                            }
                            obj1.imagesize = output[i].imagesize;
                            if (obj1.imagesize != null)
                            {
                                obj1.imagesizes = JsonConvert.DeserializeObject<List<dynamic>>(obj1.imagesize.ToString());
                            }
                            obj1.workingdrawing = output[i].workingdrawing;
                            obj1.workingdrawingfilesize = output[i].workingdrawingfilesize;
                            obj1.sanctionestimatecopy = output[i].sanctionestimatecopy;
                            obj1.sanctionestimatecopyfilesize = output[i].sanctionestimatecopyfilesize;
                            obj1.l1contractBOQ = output[i].l1contractboq;
                            obj1.l1contractboqfilesize = output[i].l1contractboqfilesize;
                            if (obj1.workingdrawing != null)
                            {
                                obj1.workingdrawingfilenames = JsonConvert.DeserializeObject<List<dynamic>>(obj1.workingdrawing.ToString());
                            }
                            if (obj1.sanctionestimatecopy != null)
                            {
                                obj1.sanctionestimatecopynames = JsonConvert.DeserializeObject<List<dynamic>>(obj1.sanctionestimatecopy.ToString());
                            }
                            if (obj1.l1contractBOQ != null)
                            {
                                obj1.l1contractBOQfilenames = JsonConvert.DeserializeObject<List<dynamic>>(obj1.l1contractBOQ.ToString());
                            }
                            if (obj1.workingdrawingfilesize != null)
                            {
                                obj1.workingdrawingfilesizes = JsonConvert.DeserializeObject<List<dynamic>>(obj1.workingdrawingfilesize.ToString());
                            }
                            if (obj1.sanctionestimatecopyfilesize != null)
                            {
                                obj1.sanctionestimatecopyfilesizes = JsonConvert.DeserializeObject<List<dynamic>>(obj1.sanctionestimatecopyfilesize.ToString());
                            }
                            if (obj1.l1contractboqfilesize != null)
                            {
                                obj1.l1contractboqfilesizes = JsonConvert.DeserializeObject<List<dynamic>>(obj1.l1contractboqfilesize.ToString());
                            }

                            if (output[i].firstrabilldetail != null)
                                request1.firstamount = output[i].firstrabilldetail;
                            if (output[i].secondrabilldetail != null)
                                request2.secondamount = output[i].secondrabilldetail;
                            if (output[i].thirdrabilldetail != null)
                                request3.thirdamount = output[i].thirdrabilldetail;
                            if (output[i].fourthrabilldetail != null)
                                request4.fourthamount = output[i].fourthrabilldetail;
                            if (output[i].finalrabilldetail != null)
                                request5.finalamount = output[i].finalrabilldetail;
                            if (output[i].mbrecord != null)
                                request6.totalexpediture = output[i].mbrecord;
                        }
                        if (output[i].billdetailid == 2)
                        {
                            if (output[i].firstrabilldetail != null)
                                request1.firstdate = output[i].firstrabilldetail;
                            if (output[i].secondrabilldetail != null)
                                request2.seconddate = output[i].secondrabilldetail;
                            if (output[i].thirdrabilldetail != null)
                                request3.thirddate = output[i].thirdrabilldetail;
                            if (output[i].fourthrabilldetail != null)
                                request4.fourthdate = output[i].fourthrabilldetail;
                            if (output[i].finalrabilldetail != null)
                                request5.finaldate = output[i].finalrabilldetail;
                        }
                        if (output[i].billdetailid == 3)
                        {
                            if (output[i].firstrabilldetail != null)
                                request1.firstremark = output[i].firstrabilldetail;
                            if (output[i].secondrabilldetail != null)
                                request2.secondremark = output[i].secondrabilldetail;
                            if (output[i].thirdrabilldetail != null)
                                request3.thirdremark = output[i].thirdrabilldetail;
                            if (output[i].fourthrabilldetail != null)
                                request4.fourthremark = output[i].fourthrabilldetail;
                            if (output[i].finalrabilldetail != null)
                                request5.finalremark = output[i].finalrabilldetail;
                        }
                        if (output[i].billdetailid == 4)
                        {
                            if (output[i].firstrabilldetail != null)
                                request1.firstfilename = output[i].firstrabilldetail;
                            if (output[i].secondrabilldetail != null)
                                request2.secondfilename = output[i].secondrabilldetail;
                            if (output[i].thirdrabilldetail != null)
                                request3.thirdfilename = output[i].thirdrabilldetail;
                            if (output[i].fourthrabilldetail != null)
                                request4.fourthfilename = output[i].fourthrabilldetail;
                            if (output[i].finalrabilldetail != null)
                                request5.finalfilename = output[i].finalrabilldetail;
                            if (output[i].mbrecord != null)
                                request6.mbrecordfilename = output[i].mbrecord;

                            if (output[i].firstfilesize != null)
                                request1.firstfilesize = output[i].firstfilesize;
                            if (output[i].secondfilesize != null)
                                request2.secondfilesize = output[i].secondfilesize;
                            if (output[i].thirdfilesize != null)
                                request3.thirdfilesize = output[i].thirdfilesize;
                            if (output[i].fourthfilesize != null)
                                request4.fourthfilesize = output[i].fourthfilesize;
                            if (output[i].finalfilesize != null)
                                request5.finalfilesize = output[i].finalfilesize;
                            if (output[i].mbrecordfilesize != null)
                                request6.mbrecordfilesize = output[i].mbrecordfilesize;

                            //if (output[i].firstlatitude != null)
                            //    request1.firstlatitude = output[i].firstlatitude;
                            //if (output[i].firstlongitude != null)
                            //    request1.firstlongitude = output[i].firstlongitude;
                            //if (output[i].secondlatitude != null)
                            //    request2.secondlatitude = output[i].secondlatitude;
                            //if (output[i].secondlongitude != null)
                            //    request2.secondlongitude = output[i].secondlongitude;
                            //if (output[i].thirdlatitude != null)
                            //    request3.thirdlatitude = output[i].thirdlatitude;
                            //if (output[i].thirdlongitude != null)
                            //    request3.thirdlongitude = output[i].thirdlongitude;
                            //if (output[i].fourthlatitude != null)
                            //    request4.fourthlatitude = output[i].fourthlatitude;
                            //if (output[i].fourthlongitude != null)
                            //    request4.fourthlongitude = output[i].fourthlongitude;
                            //if (output[i].mbrecordlatitude != null)
                            //    request6.mbrecordlatitude = output[i].mbrecordlatitude;
                            //if (output[i].mbrecordlongitude != null)
                            //    request6.mbrecordlongitude = output[i].mbrecordlongitude;
                            //if (output[i].finallatitude != null)
                            //    request5.finallatitude = output[i].finallatitude;
                            //if (output[i].finallongitude != null)
                            //    request5.finallongitude = output[i].finallongitude;
                        }
                    }
                    request1.id = 1;
                    obj1.ProgressReportBillDetail.Add(request1);
                    request2.id = 2;
                    obj1.ProgressReportBillDetail.Add(request2);
                    request3.id = 3;
                    obj1.ProgressReportBillDetail.Add(request3);
                    request4.id = 4;
                    obj1.ProgressReportBillDetail.Add(request4);
                    request5.id = 5;
                    obj1.ProgressReportBillDetail.Add(request5);
                    request6.id = 6;
                    obj1.ProgressReportBillDetail.Add(request6);

                    result1.data = obj1;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetTrancheDetails")]
        public IActionResult GetTrancheDetails(TrancheDetailsRequest obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TrancheDetailsResponse result = new TrancheDetailsResponse();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                Tranche1Model obj2 = new Tranche1Model();
                obj2.userid = obj.userid;
                var resultList1 = _ICBOAPIList.fatchTranche1Details(obj2);
                if (resultList1.IsSuccess && resultList1.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<dynamic>(resultList1.Data);
                    result.tranche1detailsresponse = new Tranche1DetailMobileModel();
                    result.tranche1detailsresponse.amountdisbursed = output[0].amountdisbursed;
                    result.tranche1detailsresponse.date = output[0].date;
                }

                Tranche2Model obj3 = new Tranche2Model();
                obj3.userid = obj.userid;
                var resultList2 = _ICBOAPIList.fatchTranche2Details(obj3);
                if (resultList2.IsSuccess && resultList2.Data != "[]")
                {
                    var resultdata = JsonConvert.DeserializeObject<dynamic>(resultList2.Data);
                    result.tranche2detailsresponse = new Tranche2DetailMobileModel();
                    result.tranche2detailsresponse.amountdisbursed = resultdata[0].amountdisbursed;
                    result.tranche2detailsresponse.date = resultdata[0].date;
                }

                Tranche3Model obj4 = new Tranche3Model();
                obj4.userid = obj.userid;
                var resultList3 = _ICBOAPIList.fatchTranche3Details(obj4);
                if (resultList3.IsSuccess && resultList3.Data != "[]")
                {
                    var resultdata = JsonConvert.DeserializeObject<dynamic>(resultList3.Data);
                    result.tranche3detailsresponse = new Tranche3DetailMobileModel();
                    result.tranche3detailsresponse.amountdisbursed = resultdata[0].amountdisbursed;
                    result.tranche3detailsresponse.date = resultdata[0].date;
                }

                Tranche4Model obj5 = new Tranche4Model();
                obj5.userid = obj.userid;
                var resultList4 = _ICBOAPIList.fatchTranche4Details(obj5);
                if (resultList4.IsSuccess && resultList4.Data != "[]")
                {
                    var resultdata = JsonConvert.DeserializeObject<dynamic>(resultList4.Data);
                    result.tranche4detailsresponse = new Tranche4DetailMobileModel();
                    result.tranche4detailsresponse.amountdisbursed = resultdata[0].amountdisbursed;
                    result.tranche4detailsresponse.date = resultdata[0].date;
                }

                result1.data = result;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("UploadAttchments")]
        //public IActionResult UploadAttchments(IFormCollection data, int clientid, int userid, int pageType)
        public IActionResult UploadAttchments(IFormCollection data)
        {
            var jString = JsonConvert.SerializeObject(data);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string path = "";
            string filename = "";
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                foreach (var file in data.Files)
                {
                    if (file.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            file.CopyTo(ms);
                            var fileBytes = ms.ToArray();
                            string fileExtension = Path.GetExtension(file.FileName);
                            string myFileName = Path.GetFileNameWithoutExtension(file.FileName);
                            var fileName = Path.GetFileName(myFileName + "_" + DateTime.Now.ToString("ddmmyyhhmmss"));
                            var FullFileName = fileName + fileExtension;
                            path = SaveFileInFolder(fileBytes, FullFileName, _hostingEnvironment.WebRootPath);
                            filename = FullFileName;
                        }
                    }
                }
                //return Ok(JsonConvert.SerializeObject(filename));
                result1.data = filename;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        private string SaveFileInFolder(byte[] file, string fileName, string WebRootPath)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "CBOAttachments");
                // var checkPath = Path.Combine(contentRootPath, Constant.folderList.VehicleDocs);
                if (!Directory.Exists(checkPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(checkPath);
                }
                // var fileNameWithType = fileName.Split('.')[0] + '_' + DateTime.Now.Ticks.ToString() + '.' + fileName.Split('.')[1];
                var destinationPath = Path.Combine(checkPath, fileName);
                filePath = Path.Combine(checkPath, fileName);
                System.IO.File.WriteAllBytes(destinationPath, file);
            }
            return filePath;
        }
        [HttpPost, Route("GetProcurementTenderList")]
        public IActionResult GetProcurementTenderList(ProcurementtendorlistModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProcurementListModel result = new ProcurementListModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetProcurementTenderList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    string JSONString = string.Empty;
                    JSONString = JsonConvert.SerializeObject(resultList);
                    result.procurementlist = new List<ProcurementList>();
                    //result.procurementlist = JsonConvert.DeserializeObject<List<ProcurementList>>(JSONString);
                    foreach (DataRow row in resultList.Data.Rows)
                    {
                        ProcurementList prcc = new ProcurementList();
                        prcc.srno = Convert.ToInt32(row["srno"]);
                        prcc.id = Convert.ToInt32(row["id"]);
                        prcc.cbonumber = Convert.ToString(row["cbonumber"]);
                        prcc.typeofworkid = Convert.ToInt32(row["typeofworkid"]);
                        prcc.typeofworkname = Convert.ToString(row["typeofworkname"]);
                        prcc.approvedcost = Convert.ToDecimal(row["approvedcost"]);
                        prcc.estimatedcost = Convert.ToDecimal(row["estimatedcost"]);
                        prcc.tendercost = Convert.ToDecimal(row["tendercost"]);
                        prcc.planneddate = Convert.ToDateTime(row["planneddate"]);
                        prcc.tendername = Convert.ToString(row["tendername"]);
                        prcc.statusid = Convert.ToInt32(row["statusid"]);
                        prcc.statusname = Convert.ToString(row["statusname"]);
                        prcc.levelid = Convert.ToInt32(row["levelid"]);
                        prcc.assigneduserid = Convert.ToString(row["assigneduserid"]);
                        result.procurementlist.Add(prcc);
                    }
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetProcurementTednerComponentDetails")]
        public IActionResult GetProcurementTednerComponentDetails(ProcurementTenderComponentDetails obj)
        {
            //string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            CBOProcurementAddedComponentDetailsList result = new CBOProcurementAddedComponentDetailsList();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetProcurementTednerComponentDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    result.cboprocurementaddedcomponentdetails = new List<ProcurementKeyComponentMappingMaster>();
                    result.cboprocurementaddedcomponentdetails = JsonConvert.DeserializeObject<List<ProcurementKeyComponentMappingMaster>>(resultList.Data.ToString());
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetProcurementStageList")]
        public IActionResult GetProcurementStageList(ProcurementStagesModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProcurementStagesDataList result = new ProcurementStagesDataList();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetProcurementStageList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.procurementstagesdata = new List<ProcurementStagesData>();
                    foreach (DataRow row in resultList.Data.Rows)
                    {
                        ProcurementStagesData prcc = new ProcurementStagesData();
                        if (Convert.ToDecimal(row["tendercost"]) > 0 && Convert.ToDecimal(row["tendercost"]) < 20000)
                        {
                            //prcc.srno = Convert.ToInt32(row["srno"]);
                            prcc.procurementstagescbomasterid = Convert.ToInt32(row["procurementstagescbomasterid"]);
                            prcc.cbonumber = Convert.ToString(row["cbonumber"]);
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptotwentythousands"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            //prcc.tendercost = Convert.ToDecimal(row["tendercost"]);
                            prcc.isdate = Convert.ToBoolean(row["isdate"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            //prcc.diufileattachmentdetails = Convert.ToString(row["diufileattachmentdetails"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            //prcc.riufileattachmentdetails = Convert.ToString(row["riufileattachmentdetails"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (Convert.ToDecimal(row["tendercost"]) > 20000 && Convert.ToDecimal(row["tendercost"]) <= 300000)
                        {
                            //prcc.srno = Convert.ToInt32(row["srno"]);
                            prcc.procurementstagescbomasterid = Convert.ToInt32(row["procurementstagescbomasterid"]);
                            prcc.cbonumber = Convert.ToString(row["cbonumber"]);
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptothreelakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            //prcc.tendercost = Convert.ToDecimal(row["tendercost"]);
                            prcc.isdate = Convert.ToBoolean(row["isdate"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            //prcc.diufileattachmentdetails = Convert.ToString(row["diufileattachmentdetails"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            //prcc.riufileattachmentdetails = Convert.ToString(row["riufileattachmentdetails"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (Convert.ToDecimal(row["tendercost"]) > 300000 && Convert.ToDecimal(row["tendercost"]) <= 1000000)
                        {
                            //prcc.srno = Convert.ToInt32(row["srno"]);
                            prcc.procurementstagescbomasterid = Convert.ToInt32(row["procurementstagescbomasterid"]);
                            prcc.cbonumber = Convert.ToString(row["cbonumber"]);
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptotenlakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            //prcc.tendercost = Convert.ToDecimal(row["tendercost"]);
                            prcc.isdate = Convert.ToBoolean(row["isdate"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            //prcc.diufileattachmentdetails = Convert.ToString(row["diufileattachmentdetails"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            //prcc.riufileattachmentdetails = Convert.ToString(row["riufileattachmentdetails"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (Convert.ToDecimal(row["tendercost"]) > 1000000 && Convert.ToDecimal(row["tendercost"]) <= 4000000)
                        {
                            //prcc.srno = Convert.ToInt32(row["srno"]);
                            prcc.procurementstagescbomasterid = Convert.ToInt32(row["procurementstagescbomasterid"]);
                            prcc.cbonumber = Convert.ToString(row["cbonumber"]);
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptofourtylakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            //prcc.tendercost = Convert.ToDecimal(row["tendercost"]);
                            prcc.isdate = Convert.ToBoolean(row["isdate"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            //prcc.diufileattachmentdetails = Convert.ToString(row["diufileattachmentdetails"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            //prcc.riufileattachmentdetails = Convert.ToString(row["riufileattachmentdetails"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (Convert.ToDecimal(row["tendercost"]) > 4000000 && Convert.ToDecimal(row["tendercost"]) <= 7000000)
                        {
                            //prcc.srno = Convert.ToInt32(row["srno"]);
                            prcc.procurementstagescbomasterid = Convert.ToInt32(row["procurementstagescbomasterid"]);
                            prcc.cbonumber = Convert.ToString(row["cbonumber"]);
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptoseventylakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            //prcc.tendercost = Convert.ToDecimal(row["tendercost"]);
                            prcc.isdate = Convert.ToBoolean(row["isdate"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            //prcc.diufileattachmentdetails = Convert.ToString(row["diufileattachmentdetails"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            //prcc.riufileattachmentdetails = Convert.ToString(row["riufileattachmentdetails"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (Convert.ToDecimal(row["tendercost"]) > 7000000)
                        {
                            //prcc.srno = Convert.ToInt32(row["srno"]);
                            prcc.procurementstagescbomasterid = Convert.ToInt32(row["procurementstagescbomasterid"]);
                            prcc.cbonumber = Convert.ToString(row["cbonumber"]);
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["aboveseventylakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            //prcc.tendercost = Convert.ToDecimal(row["tendercost"]);
                            prcc.isdate = Convert.ToBoolean(row["isdate"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            //prcc.diufileattachmentdetails = Convert.ToString(row["diufileattachmentdetails"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            //prcc.riufileattachmentdetails = Convert.ToString(row["riufileattachmentdetails"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        //if (Convert.ToString(row["attachmentdetails"]) != null)
                        //{
                        //    result.progressreportdetaillistdetails[i].filenames = JsonConvert.DeserializeObject<List<dynamic>>(result.progressreportdetaillistdetails[i].filename.ToString());
                        //}
                        result.procurementstagesdata.Add(prcc);
                    }
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetESlipDataList")]
        public IActionResult GetESlipDataList(DropdownModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            eslipdatalist result = new eslipdatalist();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetESlipDataList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    result.eslipdata = new List<eslipdata>();
                    result.eslipdata = JsonConvert.DeserializeObject<List<eslipdata>>(resultList.Data.ToString());
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetEslipforView")]
        public IActionResult GetEslipforView(EslipModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            EslipModelView result = new EslipModelView();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                result.eslipmodel = new List<EslipModel>();
                var resultList = _ICBOAPIList.GetEslipforView(obj);
                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    result.eslipmodel = JsonConvert.DeserializeObject<List<EslipModel>>(resultList.Data.ToString());
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }


        [HttpPost, Route("GetCBOFormDetail")]
        public IActionResult GetCBOFormDetail(CBOFormActionModel model)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<CBOFormDetail> data = new List<CBOFormDetail>();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormDetail(model);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<CBOFormDetail>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                    //return Ok(JsonConvert.SerializeObject(resultList));
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpPost, Route("GetDashboardURL")]
        public IActionResult GetDashboardURL(string dashboardName)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<DashboardURLModel> data = new List<DashboardURLModel>();
            var jString = JsonConvert.SerializeObject(dashboardName);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetDashboardURL(dashboardName);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<DashboardURLModel>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetCBODetails")]
        public IActionResult GetCBODetails(CbodashboarddataMobileModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            cbodetailsmobileListModel result1 = new cbodetailsmobileListModel();
            try
            {
                var resultList = _ICBOAPIList.GetCBODetails(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    string JSONString = string.Empty;
                    JSONString = JsonConvert.SerializeObject(resultList);
                    result1.cbodetailsmobile = new List<cbodetailsmobile>();
                    foreach (DataRow row in resultList.Data.Rows)
                    {
                        cbodetailsmobile prcc = new cbodetailsmobile();
                        prcc.registrationid = Convert.ToString(row["registrationid"]);
                        prcc.district = Convert.ToString(row["district"]);
                        prcc.talukaname = Convert.ToString(row["talukaname"]);
                        prcc.villagename = Convert.ToString(row["villagename"]);
                        prcc.farmerdetail = Convert.ToString(row["farmerdetail"]);
                        prcc.responsiblemanager = Convert.ToString(row["responsiblemanager"]);
                        prcc.responsiblemanagermobile = Convert.ToString(row["responsiblemanagermobile"]);
                        prcc.cboname = Convert.ToString(row["cboname"]);
                        prcc.cbocode = Convert.ToString(row["cbocode"]);
                        prcc.agencyid = Convert.ToInt32(row["agencyid"]);
                        prcc.userid = Convert.ToString(row["userid"]);
                        prcc.actiontakendatetime = Convert.ToString(row["actiontakendatetime"]);
                        prcc.villagelatitude = Convert.ToString(row["villagelatitude"]);
                        prcc.villagelongitude = Convert.ToString(row["villagelongitude"]);
                        result1.cbodetailsmobile.Add(prcc);
                    }
                    result.data = result1;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = result;
                result.ReturnStatus = false;
                result.ReturnMessage = "Record Not Found";
                result.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result.ReturnStatus = false;
                result.ReturnMessage = "Fail";
                result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result);
            }
        }
        [HttpPost, Route("GetLoginUserDetails")]
        public IActionResult GetLoginUserDetails(UserDetails obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<LoginUserReponse> result = new List<LoginUserReponse>();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetLoginUserDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result = JsonConvert.DeserializeObject<List<LoginUserReponse>>(resultList.Data);
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpGet, Route("GetOrgStructureList")]
        public IActionResult GetOrgStructureList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<ImplementingAgencyListModel> result = new List<ImplementingAgencyListModel>();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetOrgStructureList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    result = new List<ImplementingAgencyListModel>();
                    result = JsonConvert.DeserializeObject<List<ImplementingAgencyListModel>>(resultList.Data);
                    var data = result.Where(t => t.id == 42 || t.id == 43 || t.id == 44 || t.id == 49 || t.id == 50 || t.id == 53).ToList();
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get org structure list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpGet, Route("getRIUListDetails")]
        public IActionResult getRIUListDetails()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<ImplementingAgencyListModel> result = new List<ImplementingAgencyListModel>();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.getRIUListDetails();
                result = new List<ImplementingAgencyListModel>();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    string JSONString = string.Empty;
                    JSONString = JsonConvert.SerializeObject(resultList);
                    foreach (DataRow row in resultList.Data.Rows)
                    {
                        ImplementingAgencyListModel prcc = new ImplementingAgencyListModel();
                        prcc.id = Convert.ToInt32(row["id"]);
                        prcc.name = Convert.ToString(row["name"]);
                        prcc.accountcenterid = Convert.ToInt32(row["accountcenterid"]);
                        result.Add(prcc);
                    }
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("getDIUListDetails")]
        public IActionResult getDIUListDetails(DIUDropdown obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<DistrictDataListModel> result = new List<DistrictDataListModel>();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.getDIUListDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    string JSONString = string.Empty;
                    JSONString = JsonConvert.SerializeObject(resultList);
                    foreach (DataRow row in resultList.Data.Rows)
                    {
                        DistrictDataListModel prcc = new DistrictDataListModel();
                        prcc.id = Convert.ToInt32(row["id"]);
                        prcc.name = Convert.ToString(row["name"]);
                        prcc.orgid = Convert.ToInt32(row["orgid"]);
                        result.Add(prcc);
                    }
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        #region Inspection Report

        [HttpPost, Route("InsertInspectionReportDetail")]
        public IActionResult InsertInspectionReportDetail(InspectionReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.InsertInspectionReportDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("AddCommentsOnInspectionReport")]
        public IActionResult AddCommentsOnInspectionReport(InspectionReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.AddCommentsOnInspectionReport(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetInspectionReportDetailList")]
        public IActionResult GetInspectionReportDetailList(InspectionReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetInspectionReportDetailList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    List<InspectionReportModel> inspectionReportModels = new List<InspectionReportModel>();
                    inspectionReportModels = JsonConvert.DeserializeObject<List<InspectionReportModel>>(resultList.Data);

                    for (int i = 0; i < inspectionReportModels.Count; i++)
                    {
                        if (inspectionReportModels[i].photoname != null)
                        {
                            inspectionReportModels[i].photonames = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photoname.ToString());
                        }
                        if (inspectionReportModels[i].photosize != null)
                        {
                            inspectionReportModels[i].photosizes = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photosize.ToString());
                        }
                        if (inspectionReportModels[i].photolatlong != null)
                        {
                            inspectionReportModels[i].photolatlongs = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photolatlong.ToString());
                        }
                        if (inspectionReportModels[i].photoname2 != null)
                        {
                            inspectionReportModels[i].photonames2 = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photoname2.ToString());
                        }
                        if (inspectionReportModels[i].photosize2 != null)
                        {
                            inspectionReportModels[i].photosizes2 = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photosize2.ToString());
                        }
                        if (inspectionReportModels[i].photolatlong2 != null)
                        {
                            inspectionReportModels[i].photolatlongs2 = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photolatlong2.ToString());
                        }
                        if (inspectionReportModels[i].inspectedby != null)
                        {
                            inspectionReportModels[i].inspectedbys = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].inspectedby.ToString());
                        }
                        if (inspectionReportModels[i].approvedsubproject != null)
                        {
                            inspectionReportModels[i].approvedsubprojects = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].approvedsubproject.ToString());
                        }
                        if (inspectionReportModels[i].inspectionuserrole != null)
                        {
                            inspectionReportModels[i].inspectionuserroles = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].inspectionuserrole.ToString());
                        }
                    }
                    result1.data = inspectionReportModels;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetInspectedByList")]
        public IActionResult GetInspectedByList(string ImplementationUnit)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetInspectedByList(ImplementationUnit);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<InspectedByListModel>>(resultList.Data); ;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpGet, Route("GetInspectionReportUserRole")]
        public IActionResult GetInspectionReportUserRole()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetInspectionReportUserRole();
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetInspectionReportTenderList")]
        public IActionResult GetInspectionReportTenderList(InspectionReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetInspectionReportTenderList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<InspectionReportTenderModel>>(resultList.Data); ;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("OtherInsertInspectionReportDetail")]
        public IActionResult OtherInsertInspectionReportDetail(OtherInspectionReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.OtherInsertInspectionReportDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetOtherInspectionReportDetailList")]
        public IActionResult GetOtherInspectionReportDetailList(OtherInspectionReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetOtherInspectionReportDetailList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    List<OtherInspectionReportModel> inspectionReportModels = new List<OtherInspectionReportModel>();
                    inspectionReportModels = JsonConvert.DeserializeObject<List<OtherInspectionReportModel>>(resultList.Data);

                    for (int i = 0; i < inspectionReportModels.Count; i++)
                    {
                        if (inspectionReportModels[i].photoname != null)
                        {
                            inspectionReportModels[i].photonames = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photoname.ToString());
                        }
                        if (inspectionReportModels[i].photosize != null)
                        {
                            inspectionReportModels[i].photosizes = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photosize.ToString());
                        }
                        if (inspectionReportModels[i].photolatlong != null)
                        {
                            inspectionReportModels[i].photolatlongs = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photolatlong.ToString());
                        }
                        if (inspectionReportModels[i].photoname2 != null)
                        {
                            inspectionReportModels[i].photonames2 = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photoname2.ToString());
                        }
                        if (inspectionReportModels[i].photosize2 != null)
                        {
                            inspectionReportModels[i].photosizes2 = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photosize2.ToString());
                        }
                        if (inspectionReportModels[i].photolatlong2 != null)
                        {
                            inspectionReportModels[i].photolatlongs2 = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].photolatlong2.ToString());
                        }
                        if (inspectionReportModels[i].inspectedby != null)
                        {
                            inspectionReportModels[i].inspectedbys = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].inspectedby.ToString());
                        }
                        if (inspectionReportModels[i].inspectionuserrole != null)
                        {
                            inspectionReportModels[i].inspectionuserroles = JsonConvert.DeserializeObject<List<dynamic>>(inspectionReportModels[i].inspectionuserrole.ToString());
                        }
                    }
                    result1.data = inspectionReportModels;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        #endregion

        #region Pending list 

        [HttpPost, Route("GetSectionWiseScrutinyActivity")]
        public IActionResult GetSectionWiseScrutinyActivityApp(CBOFormActionModel model)
        {

            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetSectionWiseScrutinyActivityApp(model, authToken);
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("ApplicationsPendingListCount")]
        public IActionResult ApplicationsPendingListCount(string userId)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.ApplicationsPendingListCount(userId);
                if (resultList != null)
                {
                    result1.data = (resultList);
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetCBOFormForwardDetail")]
        public IActionResult GetCBOFormForwardDetail(CBOFormActionModel model)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormForwardDetail(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<CBOFormForwardDetailModel>>(resultList.Data); ;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("FormwardCBOFormDetail")]
        public IActionResult FormwardCBOFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.FormwardCBOFormDetail(model, authToken, true);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("RevertedCBOFormDetail")]
        public IActionResult RevertedCBOFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.RevertedCBOFormDetail(model, authToken, true);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("InsertRejectChecklist")]
        public IActionResult InsertRejectChecklist(RejectChecklistModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.InsertRejectChecklist(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetRejectChecklistMasterData")]
        public IActionResult GetRejectChecklistMasterData(RejectChecklistMasterModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetRejectChecklistMasterData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<RejectChecklistMasterDataModel>>(resultList.Data);
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("InsertCBOApplicationCheckList")]
        public IActionResult InsertCBOApplicationCheckList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.AddUpdateCBOApplicationCheckList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetCBOApplicationCheckList")]
        public IActionResult GetCBOApplicationCheckList(CBOApplicationCheckListModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetCBOApplicationCheckList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<CBOApplicationCheckListModel>>(resultList.Data);

                    for (int i = 0; i < output.Count; i++)
                    {

                        if (output[i].uploaddocument != null)
                        {
                            output[i].uploaddocumentdata = JsonConvert.DeserializeObject<List<dynamic>>(output[i].uploaddocument.ToString());
                        }
                        if (output[i].roccertificatedoc != null)
                        {
                            output[i].roccertificatedocdata = JsonConvert.DeserializeObject<List<dynamic>>(output[i].roccertificatedoc.ToString());
                        }
                        if (output[i].cscertificatedoc != null)
                        {
                            output[i].cscertificatedocdata = JsonConvert.DeserializeObject<List<dynamic>>(output[i].cscertificatedoc.ToString());
                        }
                        if (output[i].auditreportdoc != null)
                        {
                            output[i].auditreportdocdata = JsonConvert.DeserializeObject<List<dynamic>>(output[i].auditreportdoc.ToString());
                        }
                        if (output[i].moucopydoc != null)
                        {
                            output[i].moucopydocdata = JsonConvert.DeserializeObject<List<dynamic>>(output[i].moucopydoc.ToString());
                        }
                    }

                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetTurnoverfrombusinessList")]
        public IActionResult GetTurnoverfrombusinessList(CBOApplicationCheckListModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetTurnoverfrombusinessList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<TurnoverfromBusinessModel>>(resultList.Data);
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetCBOAgriculturalproducedetailsList")]
        public IActionResult GetCBOAgriculturalproducedetailsList(CBOApplicationCheckListModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetCBOAgriculturalproducedetailsList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<CBOAgriculturalProduceDetailsModel>>(resultList.Data);
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("DeleteTurnoverfrombusinessList")]
        public IActionResult DeleteTurnoverfrombusinessList(CBOApplicationCheckListModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.DeleteTurnoverfrombusinessList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("DeleteCBOAgriculturalproducedetailsList")]
        public IActionResult DeleteCBOAgriculturalproducedetailsList(CBOApplicationCheckListModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.DeleteCBOAgriculturalproducedetailsList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpGet, Route("GetScrutinyActivityScreeningData")]
        public IActionResult GetScrutinyActivityScreeningData()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetScrutinyActivityScreeningData();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<ScrutinyActivityScreeningDataModel>>(resultList.Data);
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetScrutinyActivityChecklistMasterData")]
        public IActionResult GetScrutinyActivityChecklistMasterData(ScrutinyActivityChecklistModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetScrutinyActivityChecklistMasterData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<ScrutinyActivityChecklistMasterDataModel>>(resultList.Data);
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("InsertScrutinyActivityChecklist")]
        public IActionResult InsertScrutinyActivityChecklist(ScrutinyActivityChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.InsertScrutinyActivityChecklist(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }

        }

        [HttpPost, Route("GetFppsectionthreeviewverification")]
        public IActionResult GetFppsectionthreeviewverification(CommonModelforFPP model)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetFppsectionthreeviewverification(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<FppsectionthreeviewverificationModel>>(resultList.Data);
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }


        [HttpPost, Route("GetPendingProcurementTenderList")]
        public IActionResult GetPendingProcurementTenderList(ProcurementtendorlistModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProcurementListModel result = new ProcurementListModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetProcurementTenderList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    string JSONString = string.Empty;
                    JSONString = JsonConvert.SerializeObject(resultList);
                    result.procurementlist = new List<ProcurementList>();
                    foreach (DataRow row in resultList.Data.Rows)
                    {
                        if (Convert.ToString(row["statusname"]) != "Approved")
                        {
                            ProcurementList prcc = new ProcurementList();
                            prcc.srno = Convert.ToInt32(row["srno"]);
                            prcc.id = Convert.ToInt32(row["id"]);
                            prcc.cbonumber = Convert.ToString(row["cbonumber"]);
                            prcc.typeofworkid = Convert.ToInt32(row["typeofworkid"]);
                            prcc.typeofworkname = Convert.ToString(row["typeofworkname"]);
                            prcc.approvedcost = Convert.ToDecimal(row["approvedcost"]);
                            prcc.estimatedcost = Convert.ToDecimal(row["estimatedcost"]);
                            prcc.tendercost = Convert.ToDecimal(row["tendercost"]);
                            prcc.planneddate = Convert.ToDateTime(row["planneddate"]);
                            prcc.tendername = Convert.ToString(row["tendername"]);
                            prcc.statusid = Convert.ToInt32(row["statusid"]);
                            prcc.statusname = Convert.ToString(row["statusname"]);
                            prcc.levelid = Convert.ToInt32(row["levelid"]);
                            prcc.assigneduserid = Convert.ToString(row["assigneduserid"]);
                            result.procurementlist.Add(prcc);
                        }
                    }
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetPendingProcurementStageList")]
        public IActionResult GetPendingProcurementStageList(ProcurementStagesModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProcurementStagesDataList result = new ProcurementStagesDataList();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetProcurementStageList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.procurementstagesdata = new List<ProcurementStagesData>();
                    foreach (DataRow row in resultList.Data.Rows)
                    {
                        ProcurementStagesData prcc = new ProcurementStagesData();
                        if (obj.tendercost > 0 && obj.tendercost < 20000)
                        {

                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptotwentythousands"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (obj.tendercost > 20000 && obj.tendercost <= 300000)
                        {

                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptothreelakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (obj.tendercost > 300000 && obj.tendercost <= 1000000)
                        {
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptotenlakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (obj.tendercost > 1000000 && obj.tendercost <= 4000000)
                        {

                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptofourtylakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (obj.tendercost > 4000000 && obj.tendercost <= 7000000)
                        {
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["uptoseventylakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }
                        else if (obj.tendercost > 7000000)
                        {
                            prcc.name = Convert.ToString(row["name"]);
                            prcc.value = Convert.ToString(row["aboveseventylakhs"]);
                            prcc.actualdate = Convert.ToString(row["actualdate"]);
                            prcc.attachmentdetails = Convert.ToString(row["attachmentdetails"]);
                            prcc.diuapprovalname = Convert.ToString(row["diuapprovalname"]);
                            prcc.diufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["diufileattachmentdetails"]));
                            prcc.riuapprovalname = Convert.ToString(row["riuapprovalname"]);
                            prcc.riufileattachmentdetails = JsonConvert.DeserializeObject<List<dynamic>>(Convert.ToString(row["riufileattachmentdetails"]));
                        }

                        result.procurementstagesdata.Add(prcc);
                    }
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                result1.data = result;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("InsertProcurementStagesDetailsScrutityActivityLevel")]
        public IActionResult InsertProcurementStagesDetailsScrutityActivityLevel(ProcurementStagesModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.InsertProcurementStagesDetailsScrutityActivityLevel(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetPendingProgressReportDetailList")]
        public IActionResult GetPendingProgressReportDetailList(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProgressReportDetailList result = new ProgressReportDetailList();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportDetailList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.progressreportdetaillistdetails = new List<Progressreportdetaillistdetails>();
                    result.progressreportdetaillistdetails = JsonConvert.DeserializeObject<List<Progressreportdetaillistdetails>>(resultList.Data);
                    for (int i = 0; i < result.progressreportdetaillistdetails.Count; i++)
                    {
                        result.progressreportdetaillistdetails[i].filenames = new List<dynamic>();
                        if (result.progressreportdetaillistdetails[i].filename != null)
                        {
                            result.progressreportdetaillistdetails[i].filenames = JsonConvert.DeserializeObject<List<dynamic>>(result.progressreportdetaillistdetails[i].filename.ToString());
                        }
                        result.progressreportdetaillistdetails[i].vilagenames = new List<dynamic>();
                        if (result.progressreportdetaillistdetails[i].vilagename != null)
                        {
                            result.progressreportdetaillistdetails[i].vilagenames = JsonConvert.DeserializeObject<List<dynamic>>(result.progressreportdetaillistdetails[i].vilagename.ToString());
                        }
                        result.progressreportdetaillistdetails[i].dateandtimes = new List<dynamic>();
                        if (result.progressreportdetaillistdetails[i].dateandtime != null)
                        {
                            result.progressreportdetaillistdetails[i].dateandtimes = JsonConvert.DeserializeObject<List<dynamic>>(result.progressreportdetaillistdetails[i].dateandtime.ToString());
                        }
                    }
                    result.progressreportdetaillistdetails = result.progressreportdetaillistdetails.Where(x => (x.statusname == "Forwarded" || x.statusname == "Reverted")).ToList();
                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }


        [HttpPost, Route("FormwardCBOProgressReportFormDetail")]
        public IActionResult FormwardCBOProgressReportFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.FormwardCBOProgressReportFormDetail(model, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }

        }
        [HttpPost, Route("RevertedProgressReportFormDetail")]
        public IActionResult RevertedProgressReportFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.RevertedProgressReportFormDetail(model, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("FormwardCBOProcurementFormDetail")]
        public IActionResult FormwardCBOProcurementFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.FormwardCBOProcurementFormDetail(model, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("RevertedCBOProcurementFormDetail")]
        public IActionResult RevertedCBOProcurementFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.RevertedCBOProcurementFormDetail(model, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (Convert.ToInt32(resultList.Data.Rows[0][0]) == 1)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Success";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = "Fail";
                        result1.ResponseCode = (int)HttpStatusCode.NotFound;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetProcurementCBOFormForwardDetaildata")]
        public IActionResult GetProcurementCBOFormForwardDetaildata(CBOFormActionModel model)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetProcurementCBOFormForwardDetaildata(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<CBOFormForwardDetailModel>>(resultList.Data); ;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("fatchProposalSanctionDetails")]
        public IActionResult fatchProposalSanctionDetails(ProposalSanctionModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProposalSanctionsResponse result = new ProposalSanctionsResponse();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList1 = _ICBOAPIList.fatchProposalSanctionDetails(obj);
                if (resultList1.IsSuccess && resultList1.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<dynamic>(resultList1.Data);
                    result.proposalsanctionmodels = new ProposalSanctionModel();
                    result.proposalsanctionmodels.id = output[0].id;
                    result.proposalsanctionmodels.spacnumber = output[0].spacnumber;
                    result.proposalsanctionmodels.spacdate = output[0].spacdate;
                    result.proposalsanctionmodels.ordernumber = output[0].ordernumber;
                    result.proposalsanctionmodels.orderdate = output[0].orderdate;
                    result.proposalsanctionmodels.isactive = output[0].isactive;
                    result.proposalsanctionmodels.cbonumber = output[0].cbonumber;
                    result.proposalsanctionmodels.detailscomponentwisedetails = output[0].detailscomponentwisedetails;
                    result.proposalsanctionmodels.totalapprovedamount = output[0].totalapprovedamount;
                    result.proposalsanctionmodels.expentitureamount = output[0].expentitureamount;
                    result.proposalsanctionmodels.approvedprojectcostamount = output[0].approvedprojectcostamount;
                    result.proposalsanctionmodels.ciiapprovedtotal = output[0].ciiapprovedtotal;
                }
                result1.data = result;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(result1);
            }
        }
        #endregion

        #region Availability Of Storage

        [HttpPost, Route("GetcboDetailsStorage")]
        public IActionResult GetcboDetails(string userid)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<cboDetailsModel> data = new List<cboDetailsModel>();
            var jString = JsonConvert.SerializeObject(userid);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetcboRegistrationDetails(userid);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<cboDetailsModel>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetcboLatLong")]
        public IActionResult GetcboLatLong(FPPSectionThree cboLatLongdetails)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<cboLatLongModel> data = new List<cboLatLongModel>();
            var jString = JsonConvert.SerializeObject(cboLatLongdetails);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.getFPPSectionThreeInfraStrtuctureDetails(cboLatLongdetails);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<cboLatLongModel>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetStorageComponentCategoryList")]
        public IActionResult GetStorageComponentCategoryList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<storageComponentCategoryModel> result = new List<storageComponentCategoryModel>();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetComponentCategoryList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result = JsonConvert.DeserializeObject<List<storageComponentCategoryModel>>(resultList.Data);
                    var data = result.Where(t => t.id == 4 || t.id == 11 || t.id == 21).ToList();
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get org structure list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpGet, Route("GetCropProductionList")]
        public IActionResult GetCropProductionList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<cropProductionModel> result = new List<cropProductionModel>();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOFPPAPIList.GetCropProductionMasterData();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result = JsonConvert.DeserializeObject<List<cropProductionModel>>(resultList.Data);

                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get org structure list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("SaveAvailabilityOfStorageDetails")]
        public IActionResult SaveAvailabilityOfStorageDetails(CBOStorageAvailability cBOStorageAvailability)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(cBOStorageAvailability);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.SaveAvailabilityOfStorageDetails(cBOStorageAvailability);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Data Saved successfully";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Error while saving Data.";
                        result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Error while saving Data.";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetStorageAvailabilityDetails")]
        public IActionResult GetStorageAvailabilityDetails(CBOStorageAvailability obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<storageavailabilityinfo> data = new List<storageavailabilityinfo>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetStorageAvailabilityDetails(obj);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<storageavailabilityinfo>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetStorageAvailabilityCropDetails")]
        public IActionResult GetStorageAvailabilityCropDetails(CBOStorageAvailability obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<productQuantityAvailibilities> data = new List<productQuantityAvailibilities>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetStorageAvailabilityCropDetails(obj);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<productQuantityAvailibilities>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteStorageAvailabilityCrop")]
        public IActionResult DeleteStorageAvailabilityCrop(CBOStorageAvailability obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteStorageAvailabilityCrop(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Data deleted successfully";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Error while delete Data.";
                        result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Error while delete Data.";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });

            }
        }


        [HttpPost, Route("GeStorageCapacityDashboardData")]
        public IActionResult GeStorageCapacityDashboardData(StorageCapacityParamsModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            //List < StorageCapacityDetailsModel > data = new List<StorageCapacityDetailsModel>();
            StorageCapacityDashboardData data = new StorageCapacityDashboardData();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GeStorageCapacityDashboardData(obj);
                if (resultList.Result.Data != null)
                {
                    //data = resultList.Result.Data.StorageCapacityDetails.ToList();// ..Result.Data;
                    data = resultList.Result.Data;
                }
                if (resultList.Result.IsSuccess && resultList.Result.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBODetailsForStorageCapacityDashboard")]
        public IActionResult GetCBODetailsForStorageCapacityDashboard(ProcurementDashboardParamsModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<CBODetailsForStorageCapacityModel> data = new List<CBODetailsForStorageCapacityModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBODetailsForStorageCapacityDashboardMobile(obj);
                if (resultList.Data != null)
                {
                    //data = resultList.Data.Rows;
                    data = JsonConvert.DeserializeObject<List<CBODetailsForStorageCapacityModel>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetGeometry")]
        public IActionResult GetGeometry(GeometryModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<GeometryDataModel> data = new List<GeometryDataModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetGeometry(obj);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<GeometryDataModel>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteStorageAvailabilityDetails")]
        public IActionResult DeleteStorageAvailabilityDetails(CBOStorageAvailability obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteStorageAvailabilityDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Data deleted successfully";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Error while delete Data.";
                        result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Error while delete Data.";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });

            }
        }


        [HttpGet, Route("GetCertificateList")]
        public IActionResult GetCertificateList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<CertificationModel> result = new List<CertificationModel>();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetCertificateList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result = JsonConvert.DeserializeObject<List<CertificationModel>>(resultList.Data);

                    result1.data = result;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get org structure list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }



        #endregion

        #region CBO Review Dashboard

        [HttpPost, Route("GetFormCountData")]
        public IActionResult GetFormCountData(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<FormCountModel> data = new List<FormCountModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 0;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<FormCountModel>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetFormWiseCBODetail")]
        public IActionResult GetFormWiseCBODetail(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<FormWiseCBODetailModel> data = new List<FormWiseCBODetailModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = obj.formid != 2 ? 1 : 4;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<FormWiseCBODetailModel>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProcurementCBODetail")]
        public IActionResult GetProcurementCBODetail(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<ProcurementCBODetailsModel> data = new List<ProcurementCBODetailsModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 2;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<ProcurementCBODetailsModel>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProgressReportCBODetail")]
        public IActionResult GetProgressReportCBODetail(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<ProgressReportCBODetailsModel> data = new List<ProgressReportCBODetailsModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 3;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<ProgressReportCBODetailsModel>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOReviewDashboardCount")]
        public IActionResult GetCBOReviewDashboardCount(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<EslipCBODetailsModel> data = new List<EslipCBODetailsModel>();
            CboReviewCountModel cboReviewCount = new CboReviewCountModel();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 5;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<EslipCBODetailsModel>>(resultList.Data);

                    // Filter items where fppaproveduser == 1, then group by cbocode to remove duplicates
                    var fppApprovedDetail = data
                        .Where(item => item.fppaproveduser == 1)
                        .GroupBy(item => item.cbocode)
                        .Select(group => group.First())
                        .ToList();

                    cboReviewCount.preplanningcbo = fppApprovedDetail.Count;

                    var tranche1Details = data
                       .Where(item => item.tranche1cbo == 1)
                       .GroupBy(item => item.cbocode)
                       .Select(group => group.First())
                       .ToList();

                    cboReviewCount.planningcbo = tranche1Details.Count;

                    var eslipDetails = data
                       .Where(item => item.esliplist != null)
                       .GroupBy(item => item.cbocode)
                       .Select(group => group.First())
                       .ToList();

                    cboReviewCount.implementationcbo = eslipDetails.Count;

                    var Tranche4Details = data
                       .Where(item => item.tranche4cbo == 1)
                       .GroupBy(item => item.cbocode)
                       .Select(group => group.First())
                       .ToList();

                    cboReviewCount.finalcbo = Tranche4Details.Count;

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = cboReviewCount;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetPrePlanningCboDetails")]
        public IActionResult GetPrePlanningCboDetails(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<PrePlanningCboDetailsModel> data = new List<PrePlanningCboDetailsModel>();
            List<PrePlanningCboDetailsModel> prePlanningCboDetails = new List<PrePlanningCboDetailsModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 5;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<PrePlanningCboDetailsModel>>(resultList.Data);

                    // Filter items where fppaproveduser == 1, then group by cbocode to remove duplicates
                    prePlanningCboDetails = data
                        .Where(item => item.fppaproveduser == 1)
                        .GroupBy(item => item.cbocode)
                        .Select(group => group.First())
                        .ToList();

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = prePlanningCboDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetPlanningCboDetails")]
        public IActionResult GetPlanningCboDetails(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<PlanningCboDetailsModel> data = new List<PlanningCboDetailsModel>();
            List<PlanningCboDetailsModel> planningCboDetails = new List<PlanningCboDetailsModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 5;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<PlanningCboDetailsModel>>(resultList.Data);

                    // Filter items where fppaproveduser == 1, then group by cbocode to remove duplicates
                    planningCboDetails = data
                        .Where(item => item.tranche1cbo == 1)
                        .GroupBy(item => item.cbocode)
                        .Select(group => group.First())
                        .ToList();

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = planningCboDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetImplementationCboDetails")]
        public IActionResult GetImplementationCboDetails(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<EslipCBODetailsModel> data = new List<EslipCBODetailsModel>();
            List<EslipDetailOutput> finalStageCboDetails = new List<EslipDetailOutput>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 5;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<EslipCBODetailsModel>>(resultList.Data);

                    var eslipDetailRaw = data.Where(x => x.esliplist != null).ToList();

                    // Step 2: Get distinct cbo names
                    var eslipCboNames = eslipDetailRaw.Select(x => x.cboname).Distinct().ToList();

                    var eslipArr = new List<EslipDetailOutput>();

                    foreach (var cboname in eslipCboNames)
                    {
                        // Get all items with the same cboname
                        var eslipCBOList = eslipDetailRaw.Where(x => x.cboname == cboname).ToList();

                        // Parse esliplist from the first matching record
                        var eslipListJson = eslipCBOList[0].esliplist;

                        List<EslipItem> cboWiseEslip = JsonConvert.DeserializeObject<List<EslipItem>>(eslipListJson);

                        var obj1 = new EslipDetailOutput
                        {
                            CboName = cboname,
                            CboCode = eslipCBOList[0].cbocode,
                            Piu = eslipCBOList[0].piu,
                            Riu = eslipCBOList[0].riu,
                            Diu = eslipCBOList[0].diu,
                            TenderList = cboWiseEslip
                        };
                        eslipArr.Add(obj1);
                    }
                    // Assign final results
                    finalStageCboDetails = eslipArr;
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = finalStageCboDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetFinalStageCboDetails")]
        public IActionResult GetFinalStageCboDetails(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<FinalStageCboDetailsModel> data = new List<FinalStageCboDetailsModel>();
            List<FinalStageCboDetailsModel> finalStageCboDetails = new List<FinalStageCboDetailsModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 5;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<FinalStageCboDetailsModel>>(resultList.Data);

                    // Filter items where fppaproveduser == 1, then group by cbocode to remove duplicates
                    finalStageCboDetails = data
                        .Where(item => item.tranche4cbo == 1)
                        .GroupBy(item => item.cbocode)
                        .Select(group => group.First())
                        .ToList();

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = finalStageCboDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOAuditCountCBODetail")]
        public IActionResult GetCBOAuditCountCBODetail(CBOReviewDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<CBOAuditDetailsModel> data = new List<CBOAuditDetailsModel>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                obj.chk = 6;
                var resultList = _ICBOAPIList.GetCBOReviewDashboardData(obj, authToken);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<CBOAuditDetailsModel>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Exit Policy start

        [HttpPost, Route("UploadExitPolicyDocument")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
        public IActionResult UploadExitPolicyDocument(IFormCollection data)
        {
            var jString = JsonConvert.SerializeObject(data);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string path = "";
            string filename = "";
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                foreach (var file in data.Files)
                {
                    if (file.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            file.CopyTo(ms);
                            var fileBytes = ms.ToArray();
                            string fileExtension = Path.GetExtension(file.FileName);
                            string myFileName = Path.GetFileNameWithoutExtension(file.FileName);
                            var fileName = Path.GetFileName(myFileName + "_" + DateTime.Now.ToString("ddmmyyhhmmss"));
                            var FullFileName = fileName + fileExtension;
                            path = SaveFileInExitPolicyFolder(fileBytes, FullFileName, _hostingEnvironment.WebRootPath);
                            filename = FullFileName;
                        }
                    }
                }
                result1.data = filename;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        private string SaveFileInExitPolicyFolder(byte[] file, string fileName, string WebRootPath)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "CBOExitPolicyDocuments");
                if (!Directory.Exists(checkPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(checkPath);
                }
                var destinationPath = Path.Combine(checkPath, fileName);
                filePath = Path.Combine(checkPath, fileName);
                System.IO.File.WriteAllBytes(destinationPath, file);
            }
            return filePath;
        }

        [HttpPost, Route("SaveExitPolicyDetails")]
        public IActionResult SaveExitPolicyDetails(CBOExitPolicyModel cboExitPolicyModel)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(cboExitPolicyModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.SaveExitPolicyDetails(cboExitPolicyModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Data Saved successfully";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Error while saving Data.";
                        result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Error while saving Data.";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetExitPolicyDetails")]
        public IActionResult GetExitPolicyDetails(CBOExitPolicyModel cboExitPolicyModel)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetExitPolicyDetails(cboExitPolicyModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    List<CBOExitPolicyModel> cBOExitPolicy = new List<CBOExitPolicyModel>();
                    cBOExitPolicy = JsonConvert.DeserializeObject<List<CBOExitPolicyModel>>(resultList.Data);

                    result1.data = cBOExitPolicy;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        #endregion Exit Policy End

        #region CBO Success Story

        [HttpGet, Route("GetLandingPageSuccessStoryCBODetails")]
        public IActionResult GetLandingPageSuccessStoryCBODetails()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetLandingPageSuccessStoryCBODetails();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    List<CBOSuccessStoryModel> cboSuccessStoryDetails = new List<CBOSuccessStoryModel>();
                    cboSuccessStoryDetails = JsonConvert.DeserializeObject<List<CBOSuccessStoryModel>>(resultList.Data);

                    foreach (var item in cboSuccessStoryDetails)
                    {
                        item.TurnOverDetailsList =
                            JsonConvert.DeserializeObject<List<TurnOverDetails>>(item.turnoverdetails ?? "[]");
                    }

                    result1.data = cboSuccessStoryDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        #endregion

        #region Procurement Analysis dashboard

        [HttpGet, Route("GetWorkTypeList")]
        public IActionResult GetWorkTypeList()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                WorkTypeListDetails result = new WorkTypeListDetails();

                var worktypelist = new List<WorkTypeList>{

                new WorkTypeList
                {
                    id = "1",
                    name = "Good"
                },
                new WorkTypeList
                {
                    id = "2",
                    name = "Work"
                },
                new WorkTypeList
                {
                    id = null,
                    name = "All"
                }
                };

                result1.data = worktypelist;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;

                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page,ex.StackTrace?.ToString(),ex.Message?.ToString(),operation,"get work type list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;

                return BadRequest(result1);
            }
        }

        [HttpGet, Route("GetTenderRangeList")]
        public IActionResult GetTenderRangeList()
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();

            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var tenderRangeList = new List<TenderRangeList>
        {
            new TenderRangeList
            {
                id = 0,
                name = "All"
            },
            new TenderRangeList
            {
                id = 1,
                name = "0-10 Lakh"
            },
            new TenderRangeList
            {
                id = 2,
                name = "10 Lakh -70 Lakh"
            },
            new TenderRangeList
            {
                id = 3,
                name = "Above 70 Lakh"
            }
        };
                result.ReturnStatus = true;
                result.ReturnMessage = "Success";
                result.ResponseCode = (int)HttpStatusCode.OK;
                result.data = tenderRangeList;

                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(
                    page,
                    ex.StackTrace?.ToString(),
                    ex.Message?.ToString(),
                    operation,
                    "get tender range list"
                );

                result.ReturnStatus = false;
                result.ReturnMessage = "Fail";
                result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                result.data = null;

                return BadRequest(result);
            }
        }

        [HttpPost, Route("GetCBODetailsForProcurementDashboard")]
        public IActionResult GetCBODetailsForProcurementDashboard(ProcurementDashboardParamsModel obj)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();

            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _ICBOAPIList.GetCBODetailsForProcurementDashboard(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    List<ProcurementAnalysisDashboardCBODetailsModel> procurementAnalysisDashboardCBODetails = JsonConvert.DeserializeObject<List<ProcurementAnalysisDashboardCBODetailsModel>>(JsonConvert.SerializeObject(resultList.Data));

                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    result.data = procurementAnalysisDashboardCBODetails;
                    return Ok(result);
                }
                else
                {
                    result.ReturnStatus = false;
                    result.ReturnMessage = "Fail";
                    result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get cbo list");
                result.ReturnStatus = false;
                result.ReturnMessage = "Fail";
                result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result);
            }
        }

        [HttpGet, Route("GetCBODetailType")]
        public IActionResult GetCBODetailType()
        {
            var jString = JsonConvert.SerializeObject("obj");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            try
            {
                DropdownModel dropdownModel = new DropdownModel();
                dropdownModel.check = 1;
                var cboTypeDetails = _ICBOAPIList.GetCBODetailType(dropdownModel);

                if (cboTypeDetails.IsSuccess && cboTypeDetails.Data != null)
                {
                    var CBODetailsType = JsonConvert.DeserializeObject<List<cboTypeDetailsModel>>(cboTypeDetails.Data);
                    result1.data = CBODetailsType;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                else
                {
                    result1.ReturnStatus = false;
                    result1.ReturnMessage = "Record Not Found!";
                    result1.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(result1);
                }

            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetProcurementDashboardReportAndCounts")]
        public IActionResult GetProcurementDashboardReportAndCounts(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 1;
                var result1 = _ICBOAPIList.GetProcurementDashboardReportAndCounts(obj);
                if (result1.IsSuccess && result1.Data != null)
                {

                    ProcurementDashboardReportDetails procurementDashboardReportDetails = new ProcurementDashboardReportDetails();

                    procurementDashboardReportDetails.Totaltargetcount = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["target"] == DBNull.Value ? 0 : row["target"]));

                    procurementDashboardReportDetails.TargetTotalTenderCost = (result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["targettotaltendercost"] == DBNull.Value ? 0 : row["targettotaltendercost"]))) / 10000000;

                    procurementDashboardReportDetails.TargetTotalTenderCost = Math.Round(procurementDashboardReportDetails.TargetTotalTenderCost, 2);

                    procurementDashboardReportDetails.Totalnoofcbobidpublishedcount = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["noofcbobidpublishedcount"] == DBNull.Value ? 0 : row["noofcbobidpublishedcount"]));

                    procurementDashboardReportDetails.BidsPublishedTotalTenderCost = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["bidspublishedtotaltendercost"] == DBNull.Value ? 0 : row["bidspublishedtotaltendercost"])) / 10000000;

                    procurementDashboardReportDetails.BidsPublishedTotalTenderCost = Math.Round(procurementDashboardReportDetails.BidsPublishedTotalTenderCost, 2);

                    procurementDashboardReportDetails.Totaltechnicalevaluationcount = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["technicalevaluationcount"] == DBNull.Value ? 0 : row["technicalevaluationcount"]));

                    procurementDashboardReportDetails.TechnicalEvaluationTotalTenderCost = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["technicalevaluationtotaltendercost"] == DBNull.Value ? 0 : row["technicalevaluationtotaltendercost"])) / 10000000;

                    procurementDashboardReportDetails.TechnicalEvaluationTotalTenderCost = Math.Round(procurementDashboardReportDetails.TechnicalEvaluationTotalTenderCost, 2);

                    procurementDashboardReportDetails.Totalfincancialvaluationcount = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["fincancialvaluationcount"] == DBNull.Value ? 0 : row["fincancialvaluationcount"]));

                    procurementDashboardReportDetails.FincancialevaluationTotalTenderCost = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["fincancialvaluationtotaltendercost"] == DBNull.Value ? 0 : row["fincancialvaluationtotaltendercost"])) / 10000000;

                    procurementDashboardReportDetails.FincancialevaluationTotalTenderCost = Math.Round(procurementDashboardReportDetails.FincancialevaluationTotalTenderCost, 2);

                    procurementDashboardReportDetails.Totalworkorderissuecount = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["workorderissuecount"] == DBNull.Value ? 0 : row["workorderissuecount"]));

                    procurementDashboardReportDetails.WorkorderIssueTotalTenderCost = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["workorderissuetotaltendercost"] == DBNull.Value ? 0 : row["workorderissuetotaltendercost"])) / 10000000;

                    procurementDashboardReportDetails.WorkorderIssueTotalTenderCost = Math.Round(procurementDashboardReportDetails.WorkorderIssueTotalTenderCost, 2);

                    procurementDashboardReportDetails.Totalworkcompletioncount = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["workcompletioncount"] == DBNull.Value ? 0 : row["workcompletioncount"]));

                    procurementDashboardReportDetails.WorkCompletionTotalTenderCost = result1.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["workcompletiontotaltendercost"] == DBNull.Value ? 0 : row["workcompletiontotaltendercost"])) / 10000000;

                    procurementDashboardReportDetails.WorkCompletionTotalTenderCost = Math.Round(procurementDashboardReportDetails.WorkCompletionTotalTenderCost, 2);

                    resultList.data = procurementDashboardReportDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }

            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetProcurementcycleDetails")]
        public IActionResult GetProcurementcycleDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 0;
                var result1 = _ICBOAPIList.GetProcurementDashboardDetails(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    procurementCycleDetailsModel procurementCycleDetails = new procurementCycleDetailsModel();

                    procurementCycleDetails.ProcurementCycleChartData = result1.Data.ProcurementCycleChartData;

                    procurementCycleDetails.upto10Lakh = (int)Math.Round(procurementCycleDetails.ProcurementCycleChartData.Where(x => x.UpToTenLakhTenderDays != null).Select(x => Convert.ToDecimal(x.UpToTenLakhTenderDays)).DefaultIfEmpty(0).Average());

                    procurementCycleDetails.upto70Lakh = (int)Math.Round(procurementCycleDetails.ProcurementCycleChartData.Where(x => x.TenToSeventyLakhTenderDays != null).Select(x => Convert.ToDecimal(x.TenToSeventyLakhTenderDays)).DefaultIfEmpty(0).Average());

                    procurementCycleDetails.above70Lakh = (int)Math.Round(procurementCycleDetails.ProcurementCycleChartData.Where(x => x.AboveSeventyLakhTenderDays != null).Select(x => Convert.ToDecimal(x.AboveSeventyLakhTenderDays)).DefaultIfEmpty(0).Average());


                    resultList.data = procurementCycleDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }

            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetTenderPublishedDetails")]
        public IActionResult GetTenderPublishedDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 0;
                var result1 = _ICBOAPIList.GetProcurementDashboardDetails(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    TenderPublishedChartDetailsModel tenderpublishedChartDetails = new TenderPublishedChartDetailsModel();

                    tenderpublishedChartDetails.TenderResponseChartData = result1.Data.TenderResponseChartData;

                    tenderpublishedChartDetails.received = (int)Math.Round(tenderpublishedChartDetails.TenderResponseChartData.Where(x => x.TendersReceivedTenderCounts != null).Select(x => Convert.ToDecimal(x.TendersReceivedTenderCounts)).DefaultIfEmpty(0).Sum());

                    tenderpublishedChartDetails.qualified = (int)Math.Round(tenderpublishedChartDetails.TenderResponseChartData.Where(x => x.QualifiedBidders != null).Select(x => Convert.ToDecimal(x.QualifiedBidders)).DefaultIfEmpty(0).Sum());

                    tenderpublishedChartDetails.avgBidders = tenderpublishedChartDetails.received != 0 ? Math.Round((decimal)tenderpublishedChartDetails.qualified / tenderpublishedChartDetails.received, 2) : 0;

                    resultList.data = tenderpublishedChartDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }

            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetCostComplianceChartDetails")]
        public IActionResult GetCostComplianceChartDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 0;
                var result1 = _ICBOAPIList.GetProcurementDashboardDetails(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    CostComplianceDetailsModel costComplianceDetails = new CostComplianceDetailsModel();

                    costComplianceDetails.costComplianceChartData = result1.Data.CostComplianceChartData;

                    var avgCost = costComplianceDetails.costComplianceChartData.Any()? Math.Round(costComplianceDetails.costComplianceChartData.Sum(x => (x.CostCompliancePercentage ?? 0) > 0 ? (x.CostCompliancePercentage ?? 0) : 0) / costComplianceDetails.costComplianceChartData.Count, 2) : 0m;
                    costComplianceDetails.costCompliance = avgCost;
                    resultList.data = costComplianceDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }

            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetTimeComplianceChartDetails")]
        public IActionResult GetTimeComplianceChartDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 0;
                var result1 = _ICBOAPIList.GetProcurementDashboardDetails(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    TimeComplianceDetailsModel timeComplianceChartDetails = new TimeComplianceDetailsModel();

                    timeComplianceChartDetails.timeComplianceChartsData = result1.Data.TimeComplianceChartData;

                    timeComplianceChartDetails.planned = timeComplianceChartDetails.timeComplianceChartsData.Sum(x => x.WorkCompletionPlannedDateCount ?? 0);
                    timeComplianceChartDetails.actual = timeComplianceChartDetails.timeComplianceChartsData.Sum(x => x.WorkCompletionActualDateCount ?? 0);

                    resultList.data = timeComplianceChartDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }

            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetAgeingAnalysisDetails")]
        public IActionResult GetAgeingAnalysisDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 0;
                var result1 = _ICBOAPIList.GetProcurementDashboardDetails(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    AgeingAnalysisDetailsModel ageingAnalysisDetails = new AgeingAnalysisDetailsModel();

                    ageingAnalysisDetails.ProcurementAgeingUpToTenLakhDetailsChartData = result1.Data.ProcurementAgeingUpToTenLakhDetailsChartData;
                    ageingAnalysisDetails.ProcurementAgeingTenToSeventyLakhDetailsChartData = result1.Data.ProcurementAgeingTenToSeventyLakhDetailsChartData;
                    ageingAnalysisDetails.ProcurementAgeingAboveSeventyLakhDetailsChartData = result1.Data.ProcurementAgeingAboveSeventyLakhDetailsChartData;

                    ageingAnalysisDetails.upto10LakhtotalTenders = ageingAnalysisDetails.ProcurementAgeingUpToTenLakhDetailsChartData.Sum(b => b.TotalTender ?? 0);

                    var allItems = ageingAnalysisDetails.ProcurementAgeingUpToTenLakhDetailsChartData.SelectMany(b => b.ProcurementAgeingExcelData ?? new List<ProcurementAgeingExcelModel>()).ToList();

                    ageingAnalysisDetails.upto10LakhcontractTenderCost = allItems.Sum(i => decimal.TryParse(i.ApproveCostWithGSTR27?.ToString(), out decimal value)? value: 0m);

                    ageingAnalysisDetails.upto10LakhcontractTenderCost = Math.Round(ageingAnalysisDetails.upto10LakhcontractTenderCost / 10000000m, 2);

                    ageingAnalysisDetails.upto10LakhtenderAmount = allItems.Sum(i => i.TenderCost ?? 0);

                    ageingAnalysisDetails.upto10LakhtenderAmount = Math.Round(ageingAnalysisDetails.upto10LakhtenderAmount / 10000000m, 2);

                    var completedItems = allItems.Where(i => IsEslipExpenditureCompleted(i, false)).ToList();

                    ageingAnalysisDetails.upto10LakheslipCompleted = completedItems.Sum(i => i.TotalBreakUpAmount ?? 0);

                    ageingAnalysisDetails.upto10LakheslipCompleted = Math.Round(ageingAnalysisDetails.upto10LakheslipCompleted / 10000000m, 2);

                    ageingAnalysisDetails.upto10Lakhbalanceexpenses = ageingAnalysisDetails.upto10LakhcontractTenderCost - ageingAnalysisDetails.upto10LakheslipCompleted;

                    ageingAnalysisDetails.upto70LakhtotalTenders = ageingAnalysisDetails.ProcurementAgeingTenToSeventyLakhDetailsChartData.Sum(b => b.TotalTender ?? 0);

                    var allItems70 = ageingAnalysisDetails.ProcurementAgeingTenToSeventyLakhDetailsChartData.SelectMany(b => b.ProcurementAgeingExcelData ?? new List<ProcurementAgeingExcelModel>()).ToList();

                    ageingAnalysisDetails.upto70LakhcontractTenderCost = allItems70.Sum(i => decimal.TryParse(i.ApproveCostWithGSTR27?.ToString(), out decimal value) ? value : 0m);

                    ageingAnalysisDetails.upto70LakhcontractTenderCost = Math.Round(ageingAnalysisDetails.upto70LakhcontractTenderCost / 10000000m, 2);

                    ageingAnalysisDetails.upto70LakhtenderAmount = allItems70.Sum(i => i.TenderCost ?? 0);

                    ageingAnalysisDetails.upto70LakhtenderAmount = Math.Round(ageingAnalysisDetails.upto70LakhtenderAmount / 10000000m, 2);

                    var completedItems70 = allItems70.Where(i => IsEslipExpenditureCompleted(i, false)).ToList();

                    ageingAnalysisDetails.upto70LakheslipCompleted = completedItems70.Sum(i => i.TotalBreakUpAmount ?? 0);

                    ageingAnalysisDetails.upto70LakheslipCompleted = Math.Round(ageingAnalysisDetails.upto70LakheslipCompleted / 10000000m, 2);

                    ageingAnalysisDetails.upto70Lakhbalanceexpenses = ageingAnalysisDetails.upto70LakhcontractTenderCost - ageingAnalysisDetails.upto70LakheslipCompleted;

                    ageingAnalysisDetails.above70LakhtotalTenders = ageingAnalysisDetails.ProcurementAgeingAboveSeventyLakhDetailsChartData.Sum(b => b.TotalTender ?? 0);

                    var allItemsabove70 = ageingAnalysisDetails.ProcurementAgeingAboveSeventyLakhDetailsChartData.SelectMany(b => b.ProcurementAgeingExcelData ?? new List<ProcurementAgeingExcelModel>()).ToList();

                    ageingAnalysisDetails.above70LakhcontractTenderCost = allItemsabove70.Sum(i => decimal.TryParse(i.ApproveCostWithGSTR27?.ToString(), out decimal value) ? value : 0m);

                    ageingAnalysisDetails.above70LakhcontractTenderCost = Math.Round(ageingAnalysisDetails.above70LakhcontractTenderCost / 10000000m, 2);

                    ageingAnalysisDetails.above70LakhtenderAmount = allItemsabove70.Sum(i => i.TenderCost ?? 0);

                    ageingAnalysisDetails.above70LakhtenderAmount = Math.Round(ageingAnalysisDetails.above70LakhtenderAmount / 10000000m, 2);

                    var completedItemsabove70 = allItemsabove70.Where(i => IsEslipExpenditureCompleted(i, false)).ToList();

                    ageingAnalysisDetails.above70LakheslipCompleted = completedItemsabove70.Sum(i => i.TotalBreakUpAmount ?? 0);

                    ageingAnalysisDetails.above70LakheslipCompleted = Math.Round(ageingAnalysisDetails.above70LakheslipCompleted / 10000000m, 2);

                    ageingAnalysisDetails.above70Lakhbalanceexpenses = ageingAnalysisDetails.above70LakhcontractTenderCost - ageingAnalysisDetails.above70LakheslipCompleted;

                    obj.chk = 19;
                    var result2 = _ICBOAPIList.GetProcurementDashboardReportAndCounts(obj);
                    if (result2.IsSuccess && result2.Data != null)
                    {
                        ageingAnalysisDetails.awardPendingCount = result2.Data.Rows.Count;
                    }

                    obj.chk = 20;
                    var result3 = _ICBOAPIList.GetProcurementDashboardReportAndCounts(obj);
                    if (result3.IsSuccess && result3.Data != null)
                    {

                        var row = result3?.Data?.Rows.Count > 0 ? result3.Data.Rows[0] : null;

                        ageingAnalysisDetails.awardPendingCost = row?["balancecost"]?.ToString();

                        ageingAnalysisDetails.awardPendingCost = Math.Round(Convert.ToDecimal(row["balancecost"]) / 10000000m, 2).ToString();

                    }

                    obj.chk = 21;

                    var result4 = _ICBOAPIList.GetProcurementDashboardReportAndCounts(obj);
                    if (result4.IsSuccess && result4.Data != null)
                    {

                        ageingAnalysisDetails.subProjectBalanceCount = result4.Data.Rows.Count;

                        ageingAnalysisDetails.subProjectBalanceApprovalCost = result4.Data.AsEnumerable().Sum(row => Convert.ToDecimal(row["ApprovalCost"] == DBNull.Value ? 0 : row["ApprovalCost"]));

                        ageingAnalysisDetails.subProjectBalanceApprovalCost = Math.Round(ageingAnalysisDetails.subProjectBalanceApprovalCost / 10000000m, 2);

                    }
                    ageingAnalysisDetails.totalPendingCost = (Convert.ToDecimal(ageingAnalysisDetails.awardPendingCost) + (ageingAnalysisDetails.subProjectBalanceApprovalCost));


                    resultList.data = ageingAnalysisDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        private bool IsEslipExpenditureCompleted(ProcurementAgeingExcelModel item,bool isPendingCal)
        {
            decimal approveCost = ParseAmount(item?.ApproveCostWithGSTR27);

            if (approveCost <= 0)
                return false;

            decimal breakUpAmount = item?.TotalBreakUpAmount ?? 0;

            decimal lowerBound = approveCost * 0.98m;
            decimal upperBound = approveCost * 1.02m;

            if (isPendingCal)
            {
                return breakUpAmount >= lowerBound &&
                       breakUpAmount <= upperBound;
            }
            else
            {
                // Temp: consider all eSlip amounts as completed
                return true;
            }
        }

        private decimal ParseAmount(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0m;

            return decimal.TryParse(
                value.ToString(),
                out decimal amount)
                    ? amount
                    : 0m;
        }

        [HttpPost, Route("GetProcurementGrievanceDetails")]
        public IActionResult GetProcurementGrievanceDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 18;
                var result1 = _ICBOAPIList.GetProcurementDashboardReportAndCounts(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    ProcurementGrievanceDetailsModel procurementGrievanceDetails = new ProcurementGrievanceDetailsModel();

                    procurementGrievanceDetails.grievanceDetails = JsonConvert.DeserializeObject<List<GrievanceDetails>>(JsonConvert.SerializeObject(result1.Data));

                    procurementGrievanceDetails.procurementGrievance = procurementGrievanceDetails.grievanceDetails.Where(r => r.grievancenature == "1").Count();

                    procurementGrievanceDetails.totalGrievance = procurementGrievanceDetails.grievanceDetails.Count();

                    procurementGrievanceDetails.procurementGrievancePercentage =  procurementGrievanceDetails.totalGrievance != 0 ? (int)Math.Round(((decimal)procurementGrievanceDetails.procurementGrievance / procurementGrievanceDetails.totalGrievance) * 100m, MidpointRounding.AwayFromZero) : 0;

                    resultList.data = procurementGrievanceDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetReTenderDetails")]
        public IActionResult GetReTenderDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 0;
                var result1 = _ICBOAPIList.GetProcurementDashboardDetails(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    ReTenderDetailsModel reTenderDetails = new ReTenderDetailsModel();

                    reTenderDetails.RetenderDetailsChartData = result1.Data.RetenderDetailsChartData;

                    resultList.data = reTenderDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpGet, Route("GetYearDetails")]
        public IActionResult GetYearDetails()
        {

            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                var result1 = _ICBOregistration.GetYearDetails();
                if (result1.IsSuccess && result1.Data != null)
                {
                    List<yearDetails> yearList = new List<yearDetails>();

                    yearList =  JsonConvert.DeserializeObject<List<yearDetails>>(result1.Data);

                    resultList.data = yearList;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetProcurementMonthlyPerformanceDetails")]
        public IActionResult GetProcurementMonthlyPerformanceDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 9;
                var result1 = _ICBOAPIList.GetProcurementDashboardReportAndCounts(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    ProcurementMonthlyPerformanceDetails procurementMonthlyPerformanceDetails = new ProcurementMonthlyPerformanceDetails();

                    procurementMonthlyPerformanceDetails.bidspublisheddetails = JsonConvert.DeserializeObject<List<bidspublisheddetails>>(result1.Data.Rows[0]["bidspublisheddetails"]?.ToString());
                    procurementMonthlyPerformanceDetails.fincancialvaluationdetails = JsonConvert.DeserializeObject<List<fincancialvaluationdetails>>(result1.Data.Rows[0]["fincancialvaluationdetails"]?.ToString());
                    procurementMonthlyPerformanceDetails.technicalevaluationdetails = JsonConvert.DeserializeObject<List<technicalevaluationdetails>>(result1.Data.Rows[0]["technicalevaluationdetails"]?.ToString());
                    procurementMonthlyPerformanceDetails.tenderdetails = JsonConvert.DeserializeObject<List<tenderdetails>>(result1.Data.Rows[0]["tenderdetails"]?.ToString());
                    procurementMonthlyPerformanceDetails.workcompletiondetails = JsonConvert.DeserializeObject<List<workcompletiondetails>>(result1.Data.Rows[0]["workcompletiondetails"]?.ToString());
                    procurementMonthlyPerformanceDetails.workorderissuedetails = JsonConvert.DeserializeObject<List<workorderissuedetails>>(result1.Data.Rows[0]["workorderissuedetails"]?.ToString());


                    resultList.data = procurementMonthlyPerformanceDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetBidPublishedAnalysisDetails")]
        public IActionResult GetBidPublishedAnalysisDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 0;
                var result1 = _ICBOAPIList.GetProcurementDashboardDetails(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    BidPublishedAnalysisDetails bidPublishedAnalysisDetails = new BidPublishedAnalysisDetails();

                    bidPublishedAnalysisDetails.TenderPublishedChartData = result1.Data.TenderPublishedChartData;
                    bidPublishedAnalysisDetails.TenderPublishedGoodsChartData = result1.Data.TenderPublishedGoodsChartData;
                    bidPublishedAnalysisDetails.TenderPublishedWorksChartData = result1.Data.TenderPublishedWorksChartData;

                    resultList.data = bidPublishedAnalysisDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }

            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetDelayAnalysisDetails")]
        public IActionResult GetDelayAnalysisDetails(ProcurementReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 4;
                var result1 = _ICBOAPIList.GetProcurementReportData(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    List<procurementPendencyList> procurementPendencyList = new List<procurementPendencyList>();

                    procurementPendencyList = JsonConvert.DeserializeObject<List<procurementPendencyList>>(result1.Data);

                    // Calculate Overall Total
                    decimal totaltender = 0;
                    decimal pendingtenderday7 = 0;
                    decimal pendingtenderday15 = 0;
                    decimal pendingtenderday30 = 0;
                    decimal pendingtendermorethan30day = 0;
                    decimal goods = 0;
                    decimal works = 0;
                    decimal totalapprovedtender = 0;
                    decimal totalpendingtender = 0;
                    string piu = null;

                    foreach (var x in procurementPendencyList)
                    {
                        if (x.totaltender > 0)
                            totaltender += x.totaltender ?? 0m;

                        if (x.day7_pending > 0)
                            pendingtenderday7 += x.day7_pending ?? 0m;

                        if (x.day15_pending > 0)
                            pendingtenderday15 += x.day15_pending ?? 0m;

                        if (x.day30_pending > 0)
                            pendingtenderday30 += x.day30_pending ?? 0m;

                        if (x.more_than_30days > 0)
                            pendingtendermorethan30day += x.more_than_30days ?? 0m;

                        if (x.goods > 0)
                            goods += x.goods ?? 0m;

                        if (x.works > 0)
                            works += x.works ?? 0m;

                        if (x.noofapprovedtender > 0)
                            totalapprovedtender += x.noofapprovedtender ?? 0m;

                        if (x.noofsubmittedtender > 0)
                            totalpendingtender += x.noofsubmittedtender ?? 0m;

                        piu = x.piu;
                    }


                    // Overall Total object
                    var overAllTotal = new
                    {
                        organizationstructurename = "overAllTotal",
                        totaltender = totaltender,
                        pendingtenderday7 = pendingtenderday7,
                        pendingtenderday15 = pendingtenderday15,
                        pendingtenderday30 = pendingtenderday30,
                        pendingtendermorethan30day = pendingtendermorethan30day,
                        goods = goods,
                        works = works,
                        piu = piu,
                        approvedtender = totalapprovedtender,
                        totalpendingtender = totalpendingtender
                    };


                    // Add Overall Total at first position
                    // Use object list because your final array contains different object structures.
                    var finalArr = new List<object>();

                    finalArr.Add(overAllTotal);


                    // Group/process data
                    var nameArr = new HashSet<string>();

                    foreach (var data in procurementPendencyList)
                    {
                        // ---------------------------------------------
                        // DISTRICT-WISE DATA
                        // ---------------------------------------------
                        if (!string.IsNullOrEmpty(data.name) && !nameArr.Contains(data.name))
                        {
                            nameArr.Add(data.name);

                            var districtWiseData = procurementPendencyList
                                .Where(x => x.name == data.name)
                                .ToList();

                            if (districtWiseData.Any())
                            {
                                decimal districtWiseTotalTender = 0;
                                decimal districtWisePendingTenderDay7 = 0;
                                decimal districtWisePendingTenderDay15 = 0;
                                decimal districtWisePendingTenderDay30 = 0;
                                decimal districtWiseMoreThan30DayPendingTender = 0;
                                decimal districtWisegoods = 0;
                                decimal districtWiseworks = 0;
                                decimal districtWiseApprovedTender = 0;
                                decimal districtWisePendingTender = 0;

                                string districtWisepiu = null;

                                foreach (var element in districtWiseData)
                                {
                                    if (element.totaltender > 0)
                                        districtWiseTotalTender += element.totaltender ?? 0m;

                                    if (element.day7_pending > 0)
                                        districtWisePendingTenderDay7 += element.day7_pending ?? 0m;

                                    if (element.day15_pending > 0)
                                        districtWisePendingTenderDay15 += element.day15_pending ?? 0m;

                                    if (element.day30_pending > 0)
                                        districtWisePendingTenderDay30 += element.day30_pending ?? 0m;

                                    if (element.more_than_30days > 0)
                                        districtWiseMoreThan30DayPendingTender += element.more_than_30days ?? 0m;

                                    if (element.goods > 0)
                                        districtWisegoods += element.goods ?? 0m;

                                    if (element.works > 0)
                                        districtWiseworks += element.works ?? 0m;

                                    districtWisepiu = element.piu;

                                    if (element.noofapprovedtender > 0)
                                        districtWiseApprovedTender += element.noofapprovedtender ?? 0m;

                                    if (element.noofsubmittedtender > 0)
                                        districtWisePendingTender += element.noofsubmittedtender ?? 0m;
                                }

                                var obj1 = new
                                {
                                    organizationstructurename = data.name,
                                    totaltender = districtWiseTotalTender,
                                    pendingtenderday7 = districtWisePendingTenderDay7,
                                    pendingtenderday15 = districtWisePendingTenderDay15,
                                    pendingtenderday30 = districtWisePendingTenderDay30,
                                    pendingtendermorethan30day = districtWiseMoreThan30DayPendingTender,
                                    goods = districtWisegoods,
                                    works = districtWiseworks,

                                    // Same as Angular: 'piu': piu
                                    piu = piu,

                                    approvedtender = districtWiseApprovedTender,
                                    pendingtender = districtWisePendingTender
                                };

                                // Angular:
                                // finalArr = finalArr.concat({ "total": Obj });

                                finalArr.Add(obj1);
                            }
                        }
                        // ---------------------------------------------
                        // WORK TYPE WISE DATA
                        // ---------------------------------------------
                        else if (!string.IsNullOrEmpty(data.organizationstructurename))
                        {
                            // Check if already added
                            bool alreadyExists = finalArr.Any(x =>
                            {
                                var property = x.GetType().GetProperty("organizationstructurename");

                                return property != null &&
                                       property.GetValue(x)?.ToString() == data.organizationstructurename;
                            });

                            if (!alreadyExists)
                            {
                                var worktypewiseData = procurementPendencyList
                                    .Where(x => x.organizationstructurename == data.organizationstructurename)
                                    .ToList();

                                if (worktypewiseData.Any())
                                {
                                    decimal workTypeWiseTotalTender = 0;
                                    decimal workTypeWisePendingTenderDay7 = 0;
                                    decimal workTypeWisePendingTenderDay15 = 0;
                                    decimal workTypeWisePendingTenderDay30 = 0;
                                    decimal workTypeWiseMoreThan30DayPendingTender = 0;
                                    decimal worktypegood = 0;
                                    decimal worktypework = 0;
                                    decimal workTypeWiseApprovedTender = 0;
                                    decimal workTypeWisePendingTender = 0;

                                    string cbonumber = null;
                                    string workTypePiu = null;

                                    foreach (var ele in worktypewiseData)
                                    {
                                        if (ele.totaltender > 0)
                                            workTypeWiseTotalTender += ele.totaltender ?? 0m;

                                        if (ele.day7_pending > 0)
                                            workTypeWisePendingTenderDay7 += ele.day7_pending ?? 0m;

                                        if (ele.day15_pending > 0)
                                            workTypeWisePendingTenderDay15 += ele.day15_pending ?? 0m;

                                        if (ele.day30_pending > 0)
                                            workTypeWisePendingTenderDay30 += ele.day30_pending ?? 0m;

                                        if (ele.more_than_30days > 0)
                                            workTypeWiseMoreThan30DayPendingTender += ele.more_than_30days ?? 0m;

                                        if (ele.goods > 0)
                                            worktypegood += ele.goods ?? 0m;

                                        if (ele.works > 0)
                                            worktypework += ele.works ?? 0m;

                                        workTypePiu = ele.piu;

                                        if (ele.noofapprovedtender > 0)
                                            workTypeWiseApprovedTender += ele.noofapprovedtender ?? 0m;

                                        if (ele.noofsubmittedtender > 0)
                                            workTypeWisePendingTender += ele.noofsubmittedtender ?? 0m;

                                        if (!string.IsNullOrEmpty(ele.cbocode))
                                        {
                                            cbonumber = string.IsNullOrEmpty(cbonumber)
                                                ? ele.cbocode
                                                : cbonumber + "," + ele.cbocode;
                                        }
                                    }

                                    var objData = new
                                    {
                                        organizationstructurename = data.organizationstructurename,
                                        totaltender = workTypeWiseTotalTender,
                                        day7_pending = workTypeWisePendingTenderDay7,
                                        day15_pending = workTypeWisePendingTenderDay15,
                                        day30_pending = workTypeWisePendingTenderDay30,
                                        more_than_30days = workTypeWiseMoreThan30DayPendingTender,
                                        worktypegood = worktypegood,
                                        worktypework = worktypework,
                                        piu = workTypePiu,
                                        approvedtender = workTypeWiseApprovedTender,
                                        pendingtender = workTypeWisePendingTender,
                                        cbonumber = cbonumber?.TrimStart(',')
                                    };

                                    finalArr.Add(objData);
                                }
                                else
                                {
                                    finalArr.Add(data);
                                }
                            }
                        }
                        else
                        {
                            finalArr.Add(data);
                        }
                    }

                    resultList.data = finalArr;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }

            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetYearWiseReportDetails")]
        public IActionResult GetYearWiseReportDetails(WorldBankTrackingReportParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 1;
                var result1 = _ICBOAPIList.GetWorldBankTrackingReport(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    List<YearWiseReportDetails> yearWiseReportDetails = new List<YearWiseReportDetails>();

                    yearWiseReportDetails = JsonConvert.DeserializeObject<List<YearWiseReportDetails>>(JsonConvert.SerializeObject(result1.Data));

                    resultList.data = yearWiseReportDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetYearWiseReportDiuDetails")]
        public IActionResult GetYearWiseReportDiuDetails(WorldBankTrackingReportParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 2;
                obj.groupby = "diu";
                var result1 = _ICBOAPIList.GetWorldBankTrackingReport(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    List<YearWiseReportDetails> yearWiseReportDetails = new List<YearWiseReportDetails>();

                    yearWiseReportDetails = JsonConvert.DeserializeObject<List<YearWiseReportDetails>>(JsonConvert.SerializeObject(result1.Data));

                    resultList.data = yearWiseReportDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetYearWiseReportRiuDetails")]
        public IActionResult GetYearWiseReportRiuDetails(WorldBankTrackingReportParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 2;
                obj.groupby = "riu";
                var result1 = _ICBOAPIList.GetWorldBankTrackingReport(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    List<YearWiseReportDetails> yearWiseReportDetails = new List<YearWiseReportDetails>();

                    yearWiseReportDetails = JsonConvert.DeserializeObject<List<YearWiseReportDetails>>(JsonConvert.SerializeObject(result1.Data));

                    resultList.data = yearWiseReportDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetYearWiseReportPiuDetails")]
        public IActionResult GetYearWiseReportPiuDetails(WorldBankTrackingReportParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 2;
                obj.groupby = "piu";
                var result1 = _ICBOAPIList.GetWorldBankTrackingReport(obj);
                if (result1.IsSuccess && result1.Data != null)
                {
                    List<YearWiseReportDetails> yearWiseReportDetails = new List<YearWiseReportDetails>();

                    yearWiseReportDetails = JsonConvert.DeserializeObject<List<YearWiseReportDetails>>(JsonConvert.SerializeObject(result1.Data));

                    resultList.data = yearWiseReportDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }
            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }

        [HttpPost, Route("GetProcurementReportDetails")]
        public IActionResult GetProcurementReportDetails(ProcurementDashboardParamsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata resultList = new TransactionStatusforalldata();
            try
            {
                obj.chk = 1;
                var result1 = _ICBOAPIList.GetProcurementDashboardReportAndCounts(obj);
                if (result1.IsSuccess && result1.Data != null)
                {

                    List<ProcurementReportDetailsModel> procurementReportDetails = new List<ProcurementReportDetailsModel>();

                    procurementReportDetails = JsonConvert.DeserializeObject<List<ProcurementReportDetailsModel>>(JsonConvert.SerializeObject(result1.Data));

                    resultList.data = procurementReportDetails;
                    resultList.ReturnStatus = true;
                    resultList.ReturnMessage = "Success";
                    resultList.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(resultList);
                }
                else
                {
                    resultList.ReturnStatus = false;
                    resultList.ReturnMessage = "Record Not Found!";
                    resultList.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(resultList);
                }

            }
            catch (Exception ex)
            {
                resultList.ReturnStatus = false;
                resultList.ReturnMessage = "Fail";
                resultList.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(resultList);
            }
        }


        #endregion

        #region cbo current status

        [HttpPost, Route("GetCBOCurrentStatusDetails")]
        public IActionResult GetCBOCurrentStatusDetails(CBOCurrentStatusModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            List<CBOCurrentStatusDetails> cBOCurrentStatusDetails = new List<CBOCurrentStatusDetails>();

            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                obj.chk = 0;
                var resultList = _ICBOAPIList.GetCBOCurrentStatusDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {

                    cBOCurrentStatusDetails = JsonConvert.DeserializeObject<List<CBOCurrentStatusDetails>>(resultList.Data);

                    foreach (var item in cBOCurrentStatusDetails)
                    {

                        item.pendingGoodsTenderList = JsonConvert.DeserializeObject<List<TenderNameList>>(item.pendingGoodsTenderDetails);

                        item.pendingWorksTenderList = JsonConvert.DeserializeObject<List<TenderNameList>>(item.pendingWorksTenderDetails);

                        item.tenderEslipPendingList = JsonConvert.DeserializeObject<List<TenderNameList>>(item.tenderEslipPendingDetails);

                        item.pendingComponentNameList = JsonConvert.DeserializeObject<List<ComponentNameList>>(item.pendingComponentDetails);

                    }

                    result1.data = cBOCurrentStatusDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get org structure list");
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        #endregion
    }
}