using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using CBOModule.Areas.Shared.Models;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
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
using static CBOModule.Areas.CBO.Models.EslipModel;
using System.Dynamic;
using System.Net;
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
        public MobileCBOAPIListController(ICustomLogger customLogger, ICBOAPIList icboapiList, IHostingEnvironment environment, IConfiguration Configuration, ICBOFPPAPIList icboFPPAPIList)
        {
            var AppConfig = new AppSettings();
            Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);
            _customLogger = customLogger;
            _ICBOAPIList = icboapiList;
            _hostingEnvironment = environment;
            UserManagementUrl = AppConfig.UserManagementAPIUrl;
            _ICBOFPPAPIList = icboFPPAPIList;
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
                        result.Format1Details = (new Format1Details()
                        {
                            basicdetailid = output[0].basicdetailid,
                            masterid = output[0].masterid,
                            cbonumber = output[0].cbonumber,
                            cboname = output[0].cboname,
                            cbotypename = output[0].cbotypename,
                            promotedbyname = output[0].promotedbyname,
                            communicationaddress = output[0].communicationaddress,
                            districtname = output[0].districtname,
                            talukaname = output[0].talukaname,
                            villagename = output[0].villagename,
                            compincode = output[0].compincode,
                            regpincode = output[0].regpincode,
                            rdfirstname = output[0].rdfirstname,
                            rdmiddlename = output[0].rdmiddlename,
                            rdlastname = output[0].rdlastname,
                            rdaddress = output[0].rdaddress,
                            rdpincode = output[0].rdpincode,
                            rdmobileno = output[0].rdmobileno,
                            rdemailid = output[0].rdemailid,
                            communityname = output[0].communityname,
                            registrationdate = output[0].registrationdate,
                            registrationno = output[0].registrationno,
                            sharecapital = output[0].sharecapital,
                            noofshareholders = Convert.ToInt32(output[0].noofshareholders),
                            cbofinancialdetails = JsonConvert.DeserializeObject<List<Cbofinancialdetails>>(output[0].cbofinancialdetails.ToString()),
                            cbocropproductionshareholdersdetail = JsonConvert.DeserializeObject<List<Cbocropproductionshareholdersdetail>>(output[0].cbocropproductionshareholdersdetail.ToString()),
                        });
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
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                GeneralinformationModel obj1 = new GeneralinformationModel();
                obj1.userId = obj.userid;
                obj1.cbonumber = obj.cbonumber;
                var resultList = _ICBOFPPAPIList.GetGeneralinformationMasterData(obj1);
                result.fppsection1detailsresponse = new FPPSection1DetailsResponse();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //var data = JsonConvert.SerializeObject(resultList.Data);
                    var output = JsonConvert.DeserializeObject<List<GeneralinformationModel>>(resultList.Data);
                    result2.generalinformation = output[0];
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
                    result.fppsection1detailsresponse.generalinformation = new GeneralinformationModel();
                    result.fppsection1detailsresponse.generalinformation = result2.generalinformation;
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
                    result2.aboutregistrationorganizationmodel = output[0];
                    result.fppsection1detailsresponse.aboutregistrationorganizationmodel = new AboutRegistrationOrganizationModel();
                    result.fppsection1detailsresponse.aboutregistrationorganizationmodel = result2.aboutregistrationorganizationmodel;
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
    }
}
