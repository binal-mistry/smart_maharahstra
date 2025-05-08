using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PdfSharp.Pdf.Content.Objects;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Threading.Tasks;
using static ClosedXML.Excel.XLPredefinedFormat;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileMnEFormsController : Controller
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICBOAPIList _ICBOAPIList;
        private readonly ICBOFPPAPIList _ICBOFPPAPIList;
        private IHostingEnvironment _hostingEnvironment;
        private readonly ICBOregistration _ICBOregistration;
        ICustomLogger _customLogger;
        private readonly IConfiguration _Configuration;
        private string UserManagementUrl = string.Empty;
        string page = "MnEFormsController";

        private static readonly List<SubProject> approvedSubProjectList = new List<SubProject>
        {
            new SubProject { Id = 1, Value = "Urban Food & Logistics" },
            new SubProject { Id = 2, Value = "Digitization Solutions" },
            new SubProject { Id = 3, Value = "Precision Agriculture" },
            new SubProject { Id = 4, Value = "Value chain actor and aggregator platform" },
            new SubProject { Id = 5, Value = "Market Linkage and Traceability Solutions" },
            new SubProject { Id = 6, Value = "Access to Finance" },
            new SubProject { Id = 7, Value = "Other" }
        };

        private static readonly List<RenewableEnergyModel> renewableEnergyList = new List<RenewableEnergyModel>
        {
            new RenewableEnergyModel {id = 1, description = "Name of the PIU"},
            new RenewableEnergyModel {id = 2, description = "Approved Sub-Project"},
            new RenewableEnergyModel {id = 3, description = "Type of the CBO"},
            new RenewableEnergyModel {id = 4, description = "Name of the CBO"},
            new RenewableEnergyModel {id = 5, description = "Total No of Members/Shareholders"},
            new RenewableEnergyModel {id = 6, description = "Name of the subproject approved under the Project"},
            new RenewableEnergyModel {id = 7, description = "Type of Construction (Old/New)"},
            new RenewableEnergyModel {id = 8, description = "Electricity Consumer Bill No. of the CBO"},
            new RenewableEnergyModel {id = 9, description = "Capacity of solar panels installed (Kw)"},
            new RenewableEnergyModel {id = 10, description = "Monthly Electricity consumption (KwH)"},
            new RenewableEnergyModel {id = 11, description = "Monthly Solar Energy Consumption (KwH)"}
        };

        public MobileMnEFormsController(ICustomLogger customLogger, ICBOFPPAPIList iCBOFPPAPIList, ICBOAPIList icboapiList, IHostingEnvironment environment, ICBOregistration iCBOregistration, IConfiguration Configuration
)
        {
            var AppConfig = new AppSettings();
            Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _ICBOAPIList = icboapiList;
            _ICBOregistration = iCBOregistration;
            _ICBOFPPAPIList = iCBOFPPAPIList;
            UserManagementUrl = AppConfig.UserManagementAPIUrl;
            _Configuration = Configuration;
        }
        [HttpPost, Route("GetMarketLinkageMapDetail")]
        public IActionResult GetMarketLinkageMapDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            marketLinkageMapData marketLinkageMapDataObj = new marketLinkageMapData();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageMapDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<MarketLinkageMapDetails>>(resultList.Data);
                    var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.cbouserid);

                    //Dictionary<string, string> marketLinkageMapData = output.ToDictionary(k => k.description, v => v.monthremark);
                    // MnEFormsResult.MarketLinkageMapDetail = marketLinkageMapData;
                    for (int i = 0; i < output.Count; i++)
                    {
                        if (output[i].id == 1)
                        {
                            marketLinkageMapDataObj.piuname = output[i].monthremark;
                        }
                        if (output[i].id == 2)
                        {
                            if (cboDetail != null && cboDetail.Data.Length > 0)
                            {
                                var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);
                                if (output[i].monthremark != null && Convert.ToInt32(output[i].monthremark) > 0)
                                    marketLinkageMapDataObj.approvedsubproject = CBOData.Find(x => x.cbotypeid == Convert.ToInt32(output[i].monthremark)).typename;
                                else
                                    marketLinkageMapDataObj.approvedsubproject = null;
                            }
                        }
                        if (output[i].id == 3)
                        {
                            marketLinkageMapDataObj.cboname = output[i].monthremark;
                        }
                        if (output[i].id == 4)
                        {
                            if (cboDetail != null && cboDetail.Data.Length > 0)
                            {
                                var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);
                                if (output[i].monthremark != null && Convert.ToInt32(output[i].monthremark) > 0)
                                {
                                    var approvedsubproject = CBOData.Find(x => x.cbodetailsid == Convert.ToInt32(output[i].monthremark)).detailstypename;
                                    marketLinkageMapDataObj.cbotype = approvedsubproject;
                                }
                                else
                                    marketLinkageMapDataObj.cbotype = null;

                            }
                        }
                        if (output[i].id == 5)
                        {
                            marketLinkageMapDataObj.noofshareholder = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 6)
                        {
                            marketLinkageMapDataObj.targetcropname = output[i].monthremark;
                        }
                        if (output[i].id == 7)
                        {
                            var marketLinkageTypeList = _ICBOAPIList.GetMarketLinkageType();
                            var resultLinkageType = JsonConvert.DeserializeObject<List<MarketinkageType>>(marketLinkageTypeList);
                            if (resultLinkageType != null && resultLinkageType.Count > 0)
                            {
                                if (output[i].monthremark != null && Convert.ToInt32(output[i].monthremark) > 0)
                                {
                                    var marketLinkageTypeName = resultLinkageType.Find(x => x.Value == Convert.ToInt32(output[i].monthremark)).Text;
                                    marketLinkageMapDataObj.marketlinkagetype = marketLinkageTypeName;
                                }
                                else
                                {
                                    marketLinkageMapDataObj.marketlinkagetype = null;
                                }

                            }
                        }
                        if (output[i].id == 8)
                        {
                            marketLinkageMapDataObj.marketlinkagetypename = output[i].monthremark;
                        }
                        if (output[i].id == 9)
                        {
                            marketLinkageMapDataObj.totalvolumeofcbo = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 10)
                        {
                            marketLinkageMapDataObj.totalvolumeofsubproject = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 11)
                        {
                            marketLinkageMapDataObj.memberpercentage = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 12)
                        {
                            marketLinkageMapDataObj.availibilityofagrimarket = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 13)
                        {
                            marketLinkageMapDataObj.nooffarmeragriproduct = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 14)
                        {
                            marketLinkageMapDataObj.nooffarmer = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 15)
                        {
                            marketLinkageMapDataObj.collectedagriproduct = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 16)
                        {
                            marketLinkageMapDataObj.nonmemberfarmer = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 17)
                        {
                            marketLinkageMapDataObj.nonmembergriproduce = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 18)
                        {
                            marketLinkageMapDataObj.totalcbomembersold = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 19)
                        {
                            marketLinkageMapDataObj.totalnonmembersold = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 20)
                        {
                            marketLinkageMapDataObj.purchageprice = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 21)
                        {
                            marketLinkageMapDataObj.buyerpurchagerate = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 22)
                        {
                            marketLinkageMapDataObj.cbosaving = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 23)
                        {
                            marketLinkageMapDataObj.cboincreasedrate = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 24)
                        {
                            marketLinkageMapDataObj.cbonetprofit = Convert.ToDecimal(output[i].monthremark);
                        }

                    }
                    result1.data = marketLinkageMapDataObj;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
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

        [HttpPost, Route("GetFinanceDetail")]
        public IActionResult GetFinanceDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            FinanceDataModel financeDetail = new FinanceDataModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetFinanceDetail(obj);
                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.cbouserid);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<FinanceDetails>>(resultList.Data);
                    // Dictionary<string, string> financeData = output.ToDictionary(k => k.description, v => v.monthremark);
                    // MnEFormsResult.FinanceDetails = financeData;

                    for (int i = 0; i < output.Count; i++)
                    {
                        if (output[i].id == 1)
                        {
                            financeDetail.piuname = output[i].monthremark;
                        }
                        if (output[i].id == 2)
                        {
                            if (cboDetail != null && cboDetail.Data.Length > 0)
                            {
                                var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);
                                if (output[i].monthremark != null && Convert.ToInt32(output[i].monthremark) > 0)
                                    financeDetail.approvedsubproject = CBOData.Find(x => x.cbotypeid == Convert.ToInt32(output[i].monthremark)).typename;
                                else
                                    financeDetail.approvedsubproject = null;
                            }
                        }
                        if (output[i].id == 3)
                        {
                            financeDetail.cboname = output[i].monthremark;
                        }
                        if (output[i].id == 4)
                        {
                            financeDetail.buyerexportername = output[i].monthremark;
                        }
                        if (output[i].id == 5)
                        {
                            financeDetail.totalinvestment = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 6)
                        {
                            financeDetail.bankname = output[i].monthremark;
                        }
                        if (output[i].id == 7)
                        {
                            if (output[i].monthremark != null && output[i].monthremark != "" && Convert.ToInt32(output[i].monthremark) > 0)
                                financeDetail.isloanapproved = output[i].monthremark == "1" ? "Yes" : output[i].monthremark == "2" ? "No" : null;
                            else
                                financeDetail.isloanapproved = null;
                        }
                        if (output[i].id == 8)
                        {
                            if (output[i].monthremark != null && output[i].monthremark != "" && Convert.ToInt32(output[i].monthremark) > 0)
                                financeDetail.isloanproposalapproved = output[i].monthremark == "1" ? "Yes" : output[i].monthremark == "2" ? "No" : null;
                            else
                                financeDetail.isloanproposalapproved = null;
                        }
                        if (output[i].id == 9)
                        {
                            financeDetail.notapprovedreason = output[i].monthremark;
                        }
                        if (output[i].id == 10)
                        {
                            financeDetail.approvedloanamt = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 11)
                        {
                            if (output[i].monthremark != null && output[i].monthremark != "" && Convert.ToInt32(output[i].monthremark) > 0)
                                financeDetail.isloanamtsactioned = output[i].monthremark == "1" ? "Yes" : output[i].monthremark == "2" ? "No" : null;
                            else
                                financeDetail.isloanamtsactioned = null;
                        }
                        if (output[i].id == 12)
                        {
                            financeDetail.amtsactioned = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 13)
                        {
                            if (output[i].monthremark != null && output[i].monthremark != "" && Convert.ToInt32(output[i].monthremark) > 0)
                                financeDetail.isfinancemobilized = output[i].monthremark == "1" ? "Yes" : output[i].monthremark == "2" ? "No" : null;
                            else
                                financeDetail.isfinancemobilized = null;
                        }
                        if (output[i].id == 14)
                        {
                            financeDetail.csrentityname = output[i].monthremark;
                        }
                        if (output[i].id == 15)
                        {
                            financeDetail.investmentamt = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 16)
                        {
                            financeDetail.totalfinancemobilized = Convert.ToDecimal(output[i].monthremark);
                        }
                    }
                    result1.data = financeDetail;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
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
        [HttpPost, Route("GetFarmerReachDetail")]
        public IActionResult GetFarmerReachDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            FarmerReachDataModel farmerReachData = new FarmerReachDataModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetFarmerReachDetail(obj);
                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.cbouserid);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<FarmerReachDetails>>(resultList.Data);

                    //Dictionary<string, string> farmerReachData = output.ToDictionary(k => ((k.description == "Total" || k.description == "Male" || k.description == "Female" ||
                    //                                                                       k.description == "SC/ST" || k.description == "Other" || k.description == "Marginal (less than 1 ha)"
                    //                                                                       || k.description == "Small (1 to 2 ha)" || k.description == "Large (more than 2 ha)")
                    //                                                                ? k.id + "_" + k.description : k.description), v => v.monthremark);
                    //MnEFormsResult.FarmerReachDetails = farmerReachData;
                    for (int i = 0; i < output.Count; i++)
                    {
                        if (output[i].id == 1)
                        {
                            farmerReachData.piuname = output[i].monthremark;
                        }
                        if (output[i].id == 2)
                        {
                            if (cboDetail != null && cboDetail.Data.Length > 0)
                            {
                                var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);
                                if (output[i].monthremark != null && Convert.ToInt32(output[i].monthremark) > 0)
                                    farmerReachData.approvedsubproject = CBOData.Find(x => x.cbotypeid == Convert.ToInt32(output[i].monthremark)).typename;
                                else
                                    farmerReachData.approvedsubproject = null;
                            }
                        }
                        if (output[i].id == 3)
                        {
                            farmerReachData.cboname = output[i].monthremark;
                        }
                        if (output[i].id == 4)
                        {
                            farmerReachData.noofmember = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 5)
                        {
                            farmerReachData.targetcrop = output[i].monthremark;
                        }
                        if (output[i].id == 7)
                        {
                            farmerReachData.assetname = output[i].monthremark;
                        }
                        if (output[i].id == 9)
                        {
                            farmerReachData.noofassetmale = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 10)
                        {
                            farmerReachData.noofassetfemale = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 11)
                        {
                            farmerReachData.assetmalefemaletotal = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 17)
                        {
                            farmerReachData.noofassetscst = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 18)
                        {
                            farmerReachData.noofassetother = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 19)
                        {
                            farmerReachData.assetscstothertotal = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 20)
                        {
                            farmerReachData.noofassetmarginal = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 21)
                        {
                            farmerReachData.noofassetsmall = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 22)
                        {
                            farmerReachData.noofassetlarge = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 23)
                        {
                            farmerReachData.assettotal = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 25)
                        {
                            farmerReachData.servicename = output[i].monthremark;
                        }
                        if (output[i].id == 27)
                        {
                            farmerReachData.noofservicemale = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 28)
                        {
                            farmerReachData.noofservicefemale = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 29)
                        {
                            farmerReachData.servicemalefemaletotal = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 30)
                        {
                            farmerReachData.noofservicescst = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 31)
                        {
                            farmerReachData.noofserviceother = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 32)
                        {
                            farmerReachData.servicescstothertotal = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 33)
                        {
                            farmerReachData.servicemarginal = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 34)
                        {
                            farmerReachData.servicesmall = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 35)
                        {
                            farmerReachData.servicelarge = Convert.ToDecimal(output[i].monthremark);
                        }
                        if (output[i].id == 36)
                        {
                            farmerReachData.servicetotal = Convert.ToDecimal(output[i].monthremark);
                        }
                    }
                    result1.data = farmerReachData;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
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

        [HttpPost, Route("GetMarketLinkageCMADetail")]
        public IActionResult GetMarketLinkageCMADetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            MarketLinkageCMADataModel marketlinkagecmadata = new MarketLinkageCMADataModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageCMADetail(obj);
                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.cbouserid);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<MarketLinkageCMADetails>>(resultList.Data);
                    //Dictionary<string, string> marketLinkageCMAData = output.ToDictionary(k => k.description, v => v.monthremark);
                    //MnEFormsResult.MarketLinkageCMADetails = marketLinkageCMAData;
                    for (int i = 0; i < output.Count; i++)
                    {
                        if (output[i].id == 1)
                        {
                            marketlinkagecmadata.piuname = output[i].response;
                        }
                        if (output[i].id == 2)
                        {
                            if (cboDetail != null && cboDetail.Data.Length > 0)
                            {
                                var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);
                                if (output[i].response != null && Convert.ToInt32(output[i].response) > 0)
                                    marketlinkagecmadata.approvedsubproject = CBOData.Find(x => x.cbotypeid == Convert.ToInt32(output[i].response)).typename;
                                else
                                    marketlinkagecmadata.approvedsubproject = null;
                            }
                        }
                        if (output[i].id == 3)
                        {
                            if (cboDetail != null && cboDetail.Data.Length > 0)
                            {
                                var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);
                                if (output[i].response != null && Convert.ToInt32(output[i].response) > 0)
                                {
                                    var approvedsubproject = CBOData.Find(x => x.cbodetailsid == Convert.ToInt32(output[i].response)).detailstypename;
                                    marketlinkagecmadata.cbotype = approvedsubproject;
                                }
                                else
                                    marketlinkagecmadata.cbotype = null;
                            }
                        }
                        if (output[i].id == 4)
                        {
                            marketlinkagecmadata.cboname = output[i].response;
                        }
                        if (output[i].id == 5)
                        {
                            marketlinkagecmadata.noofshareholder = Convert.ToInt32(output[i].response);
                        }
                        if (output[i].id == 6)
                        {
                            marketlinkagecmadata.cropname = output[i].response;
                        }
                        if (output[i].id == 7)
                        {
                            if (output[i].response != null && Convert.ToInt32(output[i].response) > 0)
                                marketlinkagecmadata.ismousigned = output[i].response != null && output[i].response != "" ? (Convert.ToInt32(output[i].response) == 1 ? "Yes" : Convert.ToInt32(output[i].response) == 2 ? "No" : null) : null;
                            else
                                marketlinkagecmadata.ismousigned = null;
                        }
                        if (output[i].id == 8)
                        {
                            marketlinkagecmadata.cmaname = output[i].response;
                        }
                        if (output[i].id == 9)
                        {
                            marketlinkagecmadata.storagecapacity = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 10)
                        {
                            marketlinkagecmadata.warehousecapacity = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 11)
                        {
                            marketlinkagecmadata.newwarehouseconstructed = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 12)
                        {
                            marketlinkagecmadata.nooffarmers = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 13)
                        {
                            marketlinkagecmadata.noofwarehousereciept = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 14)
                        {
                            marketlinkagecmadata.noofwarehousefarmer = Convert.ToInt32(output[i].response);
                        }
                        if (output[i].id == 15)
                        {
                            marketlinkagecmadata.malefarmer = Convert.ToInt32(output[i].response);
                        }
                        if (output[i].id == 16)
                        {
                            marketlinkagecmadata.femalefarmer = Convert.ToInt32(output[i].response);
                        }
                        if (output[i].id == 17)
                        {
                            marketlinkagecmadata.socialcategory = Convert.ToInt32(output[i].response);
                        }
                        if (output[i].id == 18)
                        {
                            marketlinkagecmadata.availibilityofstorablefarm = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 19)
                        {
                            marketlinkagecmadata.agriproduceprice = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 20)
                        {
                            marketlinkagecmadata.agriproducecost = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 21)
                        {
                            marketlinkagecmadata.noofsoldeproducefarmer = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 22)
                        {
                            if (output[i].response != null && Convert.ToInt32(output[i].response) > 0)
                                marketlinkagecmadata.Accreditation = output[i].response != null && output[i].response != "" ? (Convert.ToInt32(output[i].response) == 1 ? "Yes" : Convert.ToInt32(output[i].response) == 1 ? "No" : null) : null;
                            else
                                marketlinkagecmadata.Accreditation = null;
                        }
                        if (output[i].id == 23)
                        {
                            marketlinkagecmadata.noofpledgedfarmer = Convert.ToInt32(output[i].response);
                        }
                        if (output[i].id == 24)
                        {
                            marketlinkagecmadata.loansactioned = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 25)
                        {
                            marketlinkagecmadata.increasedrate = Convert.ToDecimal(output[i].response);
                        }
                        if (output[i].id == 26)
                        {
                            marketlinkagecmadata.netprofit = Convert.ToDecimal(output[i].response);
                        }
                    }
                    result1.data = marketlinkagecmadata;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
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

        [HttpPost, Route("GetEmploymentGenerationDetail")]
        public IActionResult GetEmploymentGenerationDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            EmployementGenerationDataModel empGenerationDataObj = new EmployementGenerationDataModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetEmploymentGenerationDetail(obj);
                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.cbouserid);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<EmploymentGenerationDetails>>(resultList.Data);
                    //Dictionary<string, string> employementGenerationData = output.ToDictionary(k => ((k.description == "Total" || k.description == "Male" || k.description == "Female" ||
                    //                                                                       k.description == "SC/ST" || k.description == "Other" || k.description == "No of Working Days in an year\n"
                    //                                                                       || k.description == "No of Working Days in an year" || k.description == "No of Hours per day"
                    //                                                                       || k.description == "Skilled" || k.description == "Unskilled")
                    //                                                                ? k.id + "_" + k.description : k.description), v => v.monthremark);
                    //MnEFormsResult.EmploymentGenerationDetails = employementGenerationData;
                    for (int i = 0; i < output.Count; i++)
                    {
                        if (output[i].id == 1)
                        {
                            empGenerationDataObj.piuname = output[i].monthremark;
                        }
                        if (output[i].id == 2)
                        {
                            if (cboDetail != null && cboDetail.Data.Length > 0)
                            {
                                var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);
                                if (output[i].monthremark != null && Convert.ToInt32(output[i].monthremark) > 0)
                                    empGenerationDataObj.approvedsubproject = CBOData.Find(x => x.cbotypeid == Convert.ToInt32(output[i].monthremark)).typename;
                                else
                                    empGenerationDataObj.approvedsubproject = null;
                            }
                        }
                        if (output[i].id == 3)
                        {
                            empGenerationDataObj.entitytype = (output[i].monthremark != null && output[i].monthremark != "" && Convert.ToInt32(output[i].monthremark) > 0) ? (Convert.ToInt32(output[i].monthremark) == 1 ? "CBO" : Convert.ToInt32(output[i].monthremark) == 2 ? "Enterprise" : null) : null;
                        }
                        if (output[i].id == 4)
                        {
                            empGenerationDataObj.cboname = output[i].monthremark;
                        }
                        if (output[i].id == 5)
                        {
                            if (output[i].categoryid == 6 && output[i].subcategoryid == 1)
                                empGenerationDataObj.fulltimemaletotal = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 6 && output[i].subcategoryid == 2)
                                empGenerationDataObj.fulltimemalescst = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 6 && output[i].subcategoryid == 3)
                                empGenerationDataObj.fulltimemaleothers = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 6 && output[i].subcategoryid == 4)
                                empGenerationDataObj.fulltimemaleskill = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 6 && output[i].subcategoryid == 5)
                                empGenerationDataObj.fulltimemaleunskill = Convert.ToInt32(output[i].monthremark);

                            if (output[i].categoryid == 7 && output[i].subcategoryid == 1)
                                empGenerationDataObj.fulltimefemaletotal = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 7 && output[i].subcategoryid == 2)
                                empGenerationDataObj.fulltimefemalescst = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 7 && output[i].subcategoryid == 3)
                                empGenerationDataObj.fulltimefemaleother = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 7 && output[i].subcategoryid == 4)
                                empGenerationDataObj.fulltimefemaleskill = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 7 && output[i].subcategoryid == 5)
                                empGenerationDataObj.fulltimefemaleunskill = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 8)
                        {
                            if (output[i].categoryid == 9 && output[i].subcategoryid == 1)
                                empGenerationDataObj.manpowermaletotal = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 9 && output[i].subcategoryid == 2)
                                empGenerationDataObj.manpowermalescst = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 9 && output[i].subcategoryid == 3)
                                empGenerationDataObj.manpowermaleother = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 9 && output[i].subcategoryid == 4)
                                empGenerationDataObj.manpowermaleskill = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 9 && output[i].subcategoryid == 5)
                                empGenerationDataObj.manpowermaleunskill = Convert.ToInt32(output[i].monthremark);

                            if (output[i].categoryid == 10 && output[i].subcategoryid == 1)
                                empGenerationDataObj.manpowerfemaletotal = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 10 && output[i].subcategoryid == 2)
                                empGenerationDataObj.manpowerfemalescst = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 10 && output[i].subcategoryid == 3)
                                empGenerationDataObj.manpowerfemaleother = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 10 && output[i].subcategoryid == 4)
                                empGenerationDataObj.manpowerfemaleskill = Convert.ToInt32(output[i].monthremark);
                            if (output[i].categoryid == 10 && output[i].subcategoryid == 5)
                                empGenerationDataObj.manpowerfemaleunskill = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 14)
                        {
                            if (output[i].subcategoryid == 1)
                                empGenerationDataObj.noofmalepermanenttotal = Convert.ToInt32(output[i].monthremark);
                            if (output[i].subcategoryid == 2)
                                empGenerationDataObj.noofmalepermanentscst = Convert.ToInt32(output[i].monthremark);
                            if (output[i].subcategoryid == 3)
                                empGenerationDataObj.noofmalepermanentother = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 15)
                        {
                            empGenerationDataObj.noofpermanentempworkingdays = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 16)
                        {
                            empGenerationDataObj.noofpermanentemphours = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 18)
                        {
                            if (output[i].subcategoryid == 1)
                                empGenerationDataObj.nooffemalepermanenttotal = Convert.ToInt32(output[i].monthremark);
                            if (output[i].subcategoryid == 2)
                                empGenerationDataObj.nooffemalepermanentscst = Convert.ToInt32(output[i].monthremark);
                            if (output[i].subcategoryid == 3)
                                empGenerationDataObj.nooffemalepermanentother = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 19)
                        {
                            empGenerationDataObj.nooffemalepermanentempworkingdays = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 20)
                        {
                            empGenerationDataObj.nooffemalepermanenthours = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 22)
                        {
                            empGenerationDataObj.noofskillpermanentemp = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 23)
                        {
                            empGenerationDataObj.noofskillworkingdays = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 24)
                        {
                            empGenerationDataObj.noofskillhours = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 26)
                        {
                            empGenerationDataObj.noofunskillpermanentemp = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 27)
                        {
                            empGenerationDataObj.noofunskillworkingdays = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 28)
                        {
                            empGenerationDataObj.noofunskillhours = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 29)
                        {
                            empGenerationDataObj.totalpermanentemp = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 32)
                        {
                            if (output[i].subcategoryid == 1)
                                empGenerationDataObj.noofmalecontractualemptotal = Convert.ToInt32(output[i].monthremark);
                            if (output[i].subcategoryid == 2)
                                empGenerationDataObj.noofmalecontractualempscst = Convert.ToInt32(output[i].monthremark);
                            if (output[i].subcategoryid == 3)
                                empGenerationDataObj.noofmalecontractualempother = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 33)
                        {
                            empGenerationDataObj.noofmalecontractualworkingdays = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 34)
                        {
                            empGenerationDataObj.noofmalecontractualhours = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 36)
                        {
                            if (output[i].subcategoryid == 1)
                                empGenerationDataObj.nooffemalecontractualemptotal = Convert.ToInt32(output[i].monthremark);
                            if (output[i].subcategoryid == 2)
                                empGenerationDataObj.nooffemalecontractualempscst = Convert.ToInt32(output[i].monthremark);
                            if (output[i].subcategoryid == 3)
                                empGenerationDataObj.nooffemalecontractualempothers = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 37)
                        {
                            empGenerationDataObj.nooffemalecontractualworkingdays = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 38)
                        {
                            empGenerationDataObj.nooffemalecontractualhours = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 40)
                        {
                            empGenerationDataObj.noofskillcontractualemp = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 41)
                        {
                            empGenerationDataObj.noofskillcontractualworkingdays = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 42)
                        {
                            empGenerationDataObj.noofskillcontractualhours = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 44)
                        {
                            empGenerationDataObj.noofunskillcontractualemp = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 45)
                        {
                            empGenerationDataObj.noofunskillcontractualworkingdays = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 46)
                        {
                            empGenerationDataObj.noofunskillcontractualhours = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 47)
                        {
                            empGenerationDataObj.totalcontractualemp = Convert.ToInt32(output[i].monthremark);
                        }
                        if (output[i].id == 48)
                        {
                            empGenerationDataObj.growthpercentage = Convert.ToDecimal(output[i].monthremark);
                        }
                    }

                    result1.data = empGenerationDataObj;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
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
        [HttpPost, Route("GetYearMonthList")]
        public IActionResult GetYearMonthList(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            try
            {
                var yearresultList = _ICBOregistration.GetYearDetails();
                var monthresultList = _ICBOregistration.GetMonthdetails(obj.isquarterly);
                if (yearresultList.IsSuccess && yearresultList.Data != null)
                {
                    var yearOutput = JsonConvert.DeserializeObject<List<MnEYearMonthData>>(yearresultList.Data);
                    MnEFormsResult.MnEYearData = yearOutput;

                    if (monthresultList.IsSuccess && monthresultList.Data != null)
                    {
                        var monthOutput = JsonConvert.DeserializeObject<List<MnEYearMonthData>>(monthresultList.Data);
                        MnEFormsResult.MnEMonthData = monthOutput;
                    }

                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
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

        [HttpPost, Route("GetCSATechnologyDetail")]
        public IActionResult GetCSATechnologyDetail(CSATechnologyDetail obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            CSATechnologyMasterDetails CSATechnologyMasterDetails = new CSATechnologyMasterDetails();
            CSATechnologyDetails cSATechnologyDetails = new CSATechnologyDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetCSATechnologyDetail(obj);
                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<CSATechnologyDetails>>(resultList.Data);
                    for (int i = 0; i < output.Count; i++)
                    {
                        if (output[i].id == 1)
                        {
                            cSATechnologyDetails.nameofthepiu = output[i].piuname;
                        }
                        else if (output[i].id == 2)
                        {
                            cSATechnologyDetails.approvedsubject = output[i].approvedsubjectname;
                        }
                        else if (output[i].id == 3)
                        {
                            cSATechnologyDetails.nameofcbo = output[i].response;
                        }
                        else if (output[i].id == 4)
                        {
                            cSATechnologyDetails.typeofcbo = output[i].cbotypename;
                        }
                        else if (output[i].id == 5)
                        {
                            cSATechnologyDetails.totalmemberfarmercbo = output[i].response;
                        }
                        else if (output[i].id == 6)
                        {
                            cSATechnologyDetails.cbomembertrainedcsatechnology = output[i].response;
                        }
                        else if (output[i].id == 7)
                        {
                            cSATechnologyDetails.adoptedcsatechnology = output[i].csatechnologyname;
                        }
                        else if (output[i].id == 8)
                        {
                            cSATechnologyDetails.totalcbomemberadoptcsatech = output[i].response;
                        }
                        else if (output[i].id == 9)
                        {
                            cSATechnologyDetails.areacoveredcsatechnologyadopt = output[i].response;
                        }
                    }


                    //CSATechnologyMasterDetails.CSATechnologyDetails = output;

                    result1.data = cSATechnologyDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = cSATechnologyDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetRenewableEnergySourceInfrastDetail")]
        public IActionResult GetRenewableEnergySourceInfrastDetail(RnewableenergysourceinfrastModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            RenewableEnergySourceMasterDetails RenewableEnergySourceMasterDetails = new RenewableEnergySourceMasterDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOregistration.GetRenewableenergysourceinfrastDetail(obj);
                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<RenewableEnergySourceInfrastDetails>>(resultList.Data);
                    RenewableEnergySourceMasterDetails.RenewableEnergySourceInfrastDetails = output;

                    result1.data = RenewableEnergySourceMasterDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);

                }
                else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = RenewableEnergySourceMasterDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetGHGEmissionsAgriValueChainDetails")]
        public IActionResult GetGHGEmissionsAgriValueChainDetails(GHGEmissionsAgriValueChainModel obj)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            List<GHGEmissionsAgriValueChainDetails> data = new List<GHGEmissionsAgriValueChainDetails>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetGHGEmissionsAgriValueChainDetails(obj);
                //var output = resultList.Data;
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<GHGEmissionsAgriValueChainDetails>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.data = data;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = data;
                result.ReturnStatus = true;
                result.ReturnMessage = "";
                result.ResponseCode = (int)HttpStatusCode.BadRequest;
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result.data = data;
                result.ReturnStatus = true;
                result.ReturnMessage = ex.Message;
                result.ResponseCode = (int)HttpStatusCode.BadRequest;
                return BadRequest(result);
            }
        }
        [HttpPost, Route("GetGHGgoatRearingdetails")]
        public IActionResult GetGHGgoatRearingdetails(PostImplementationModel obj)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            string authToken = Request.Headers["authToken"].ToString();
            List<GHGgoatRearingdetails> data = new List<GHGgoatRearingdetails>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetGHGgoatRearingdetails(obj);
                var dropdownresultlist = JsonConvert.DeserializeObject<List<dynamic>>(_ICBOAPIList.GetGHGgoatRearingdetailsDropdown().Data);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<GHGgoatRearingdetails>>(resultList.Data);
                }
                var dropdownfilter = data.Where(x => x.datatype == 2).ToList();
                foreach (var item in dropdownfilter)
                {
                    if (item.response != null)
                    {
                        var itemdata = dropdownresultlist.Where(x => x.id == item.response).FirstOrDefault().name;
                        data.Where(x => x.id == item.id).FirstOrDefault().dropdownvalue = itemdata;
                    }
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.data = data;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = data;
                result.ReturnStatus = true;
                result.ReturnMessage = "";
                result.ResponseCode = (int)HttpStatusCode.BadRequest;
                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result.data = data;
                result.ReturnStatus = true;
                result.ReturnMessage = ex.Message;
                result.ResponseCode = (int)HttpStatusCode.BadRequest;
                return BadRequest(result);
            }
        }


        #region New MnE 

        [HttpPost, Route("GetFinanceDetailNew")]
        public IActionResult GetFinanceDetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            PostImplementationModel postImplementationModel = new PostImplementationModel(); 
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            postImplementationModel.cbouserid = obj.userid;
            postImplementationModel.month = obj.monthid;
            postImplementationModel.year = obj.yearid.ToString();
            postImplementationModel.isfinancedetailavailable = true;
            try
            {
                var resultList = _ICBOAPIList.GetMnEFinanceMasterDetailNew(postImplementationModel);
                var cropData = _ICBOFPPAPIList.GetCropProductionMasterData();
                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.userid);

                var CropList = JsonConvert.DeserializeObject<List<cropProductionModel>>(cropData.Data);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<FinanceModel>>(resultList.Data);

                    if (cboDetail != null && cboDetail.Data.Length > 0)
                    {
                        var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);

                        for (int i = 0; i < output.Count; i++)
                        {
                            if (output[i].id == 2)
                            {
                                output[i].monthremark = CBOData[0].typename;
                            }
                            if (output[i].id == 4)
                            {
                                if (output[i].monthremark == "1")
                                    output[i].monthremark = "Cereals - Pulses - Oil Seeds";
                                if (output[i].monthremark == "2")
                                    output[i].monthremark = "Fruits and Vegetables";
                                if (output[i].monthremark == "3")
                                    output[i].monthremark = "Cotton";
                                if (output[i].monthremark == "4")
                                    output[i].monthremark = "Goat and Poultry";

                            }
                            if (output[i].id == 5 && output[i].monthremark != null)
                            {

                                int[] numbers = Array.ConvertAll(output[i].monthremark.Split(','), int.Parse);
                                output[i].monthremark = String.Join(", ", numbers.Select(id => CropList.Find(c => c.id == id)?.crop));

                            }
                            if (output[i].id == 11 || output[i].id == 12 || output[i].id == 15 || output[i].id == 17 || output[i].id == 20 && output[i].monthremark != null)
                            {
                                output[i].monthremark = output[i].monthremark == "1" ? "Yes" : "No";
                            }
                        }
                    }

                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetFarmerReachDetailNew")]
        public IActionResult GetFarmerReachDetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            PostImplementationModel postImplementationModel = new PostImplementationModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            postImplementationModel.cbouserid = obj.userid;
            postImplementationModel.month = obj.monthid;
            postImplementationModel.year = obj.yearid.ToString();
            try
            {
                var resultList = _ICBOAPIList.GetFarmerReachDetailNew(postImplementationModel);
                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.userid);
                var cropData = _ICBOFPPAPIList.GetCropProductionMasterData();

                var CropList = JsonConvert.DeserializeObject<List<cropProductionModel>>(cropData.Data);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<FarmerReachModel>>(resultList.Data);

                    if (cboDetail != null && cboDetail.Data.Length > 0)
                    {
                        var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);

                        for (int i = 0; i < output.Count; i++)
                        {
                            if (output[i].id == 1)
                            {
                                output[i].monthremark = CBOData[0].agencyname;
                            }
                            if (output[i].id == 2)
                            {
                                output[i].monthremark = CBOData[0].typename;
                            }
                            if (output[i].id == 3)
                            {
                                output[i].monthremark = CBOData[0].cboname;
                            }
                            if (output[i].id == 7 && output[i].monthremark != null)
                            {

                                int[] numbers = Array.ConvertAll(output[i].monthremark.Split(','), int.Parse);
                                output[i].monthremark = String.Join(", ", numbers.Select(id => CropList.Find(c => c.id == id)?.crop));

                            }
                        }
                    }

                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetCSATechnologyDetailNew")]
        public IActionResult GetCSATechnologyDetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            CSATechnologyDetail postImplementationModel = new CSATechnologyDetail();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            CSATechnologyModel cSATechnologyModel = new CSATechnologyModel();

            postImplementationModel.userid = obj.userid;
            postImplementationModel.month = obj.monthid;
            postImplementationModel.year = obj.yearid;
            try
            {
                var resultList = _ICBOAPIList.GetCSATechnologyDetailNew(postImplementationModel);

                var resultList1 = _ICBOAPIList.GetCSATechnologyadoptedDetailNew(postImplementationModel);

                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.userid);

                DropdownModel dropdownModel = new DropdownModel();
                dropdownModel.check = 2;
                dropdownModel.userid = obj.userid;
                var cboTypeDetails = _ICBOAPIList.GetCBODetailType(dropdownModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<CSATechnologiesDetails>>(resultList.Data);

                    if (cboDetail != null && cboDetail.Data.Length > 0)
                    {
                        var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);

                        for (int i = 0; i < output.Count; i++)
                        {
                            if (output[i].id == 1)
                            {
                                output[i].response = CBOData[0].agencyname;
                            }
                            if (output[i].id == 2)
                            {
                                output[i].response = CBOData[0].typename;
                            }
                            if (output[i].id == 4 && output[i].response != null)
                            {
                                
                                var CBODetailsType = JsonConvert.DeserializeObject<List<cboTypeDetailsModel>>(cboTypeDetails.Data);

                                output[i].response = CBODetailsType.Find(x => x.typeid == Convert.ToInt16(output[i].response)).typename;
                            }

                        }
                    }

                    cSATechnologyModel.cSATechnologiesDetails = output;

                    if (resultList1.IsSuccess && resultList1.Data != null)
                    {
                        var output1 = JsonConvert.DeserializeObject<List<TechnologyAdoptedDetail>>(resultList1.Data);

                        cSATechnologyModel.technologyAdoptedDetails = output1;
                    }

                    result1.data = cSATechnologyModel;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetPPWarehouseDetailNew")]
        public IActionResult GetPPWarehouseDetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            PostImplementationModel postImplementationModel = new PostImplementationModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            postImplementationModel.cbouserid = obj.userid;
            postImplementationModel.month = obj.monthid;
            postImplementationModel.year = obj.yearid.ToString();
            try
            {
                var resultList = _ICBOAPIList.GetPPWarehouseDetail(postImplementationModel);
                var cropData = _ICBOFPPAPIList.GetCropProductionMasterData();

                var CropList = JsonConvert.DeserializeObject<List<cropProductionModel>>(cropData.Data);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<PPWarehouseModel>>(resultList.Data);

                    for (int i = 0; i < output.Count; i++)
                    {
                        if (output[i].id == 6 && output[i].monthremark != null)
                        {

                            int[] numbers = Array.ConvertAll(output[i].monthremark.Split(','), int.Parse);
                            output[i].monthremark = String.Join(", ", numbers.Select(id => CropList.Find(c => c.id == id)?.crop));
                        }
                        if (output[i].id == 15)
                        {
                            output[i].monthremark = output[i].monthremark == "1" ? "Yes" : "No";
                        }
                    }

                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetCIIFormDetailNew")]
        public IActionResult GetCIIFormDetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            CIIFormDetail postImplementationModel = new CIIFormDetail();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            postImplementationModel.userid = obj.userid;
            postImplementationModel.month = obj.monthid;
            postImplementationModel.year = obj.yearid;
            try
            {
                var resultList = _ICBOAPIList.GetCIIFormDetail(postImplementationModel);
                var cropData = _ICBOFPPAPIList.GetCropProductionMasterData();
                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.userid);
                var DatList = _ICBOAPIList.GetDatsList();
                DropdownModel dropdownModel = new DropdownModel();
                dropdownModel.check = 2;
                dropdownModel.userid = obj.userid;
                var cboTypeDetails = _ICBOAPIList.GetCBODetailType(dropdownModel);

                var CropList = JsonConvert.DeserializeObject<List<cropProductionModel>>(cropData.Data);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<CIIFormModel>>(resultList.Data);

                    if (cboDetail != null && cboDetail.Data.Length > 0)
                    {
                        var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);

                        for (int i = 0; i < output.Count; i++)
                        {
                            if (output[i].id == 1)
                            {
                                output[i].response = CBOData[0].agencyname;
                            }
                            if (output[i].id == 2)
                            {
                                output[i].response = CBOData[0].typename;
                            }
                            if (output[i].id == 3 && output[i].response != null)
                            {

                                var CBODetailsType = JsonConvert.DeserializeObject<List<cboTypeDetailsModel>>(cboTypeDetails.Data);

                                output[i].response = CBODetailsType.Find(x => x.typeid == Convert.ToInt16(output[i].response)).typename;
                            }
                            if (output[i].id == 6 && output[i].response != null)
                            {

                                output[i].response = String.Join(", ", output[i].response.Select(id => CropList.Find(c => c.id == id)?.crop));
                            }
                            if (output[i].id == 8 || output[i].id == 14)
                            {
                                output[i].response = output[i].response == "1" ? "Yes" : "No";
                            }
                            if (output[i].id == 7 && output[i].response != null)
                            {
                                int[] numbers = Array.ConvertAll(output[i].response.Split(','), int.Parse);
                                output[i].response = String.Join(", ", numbers.Select(id => approvedSubProjectList.Find(c => c.Id == id)?.Value));
                            }
                            if (output[i].id == 9 && output[i].response != null)
                            {
                                var DatsList = JsonConvert.DeserializeObject<List<DatsModel>>(DatList.Data);
                                output[i+1].response = DatsList.Find(x => x.id == Convert.ToInt16(output[i].response)).contactname;

                                output[i+2].response = DatsList.Find(x => x.id == Convert.ToInt16(output[i].response)).mobilenumber;

                                output[i+3].response = DatsList.Find(x => x.id == Convert.ToInt16(output[i].response)).email;

                                output[i].response = DatsList.Find(x => x.id == Convert.ToInt16(output[i].response)).nameofdats;
                            }
                        }
                    }

                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetMarketLinkageCMADetailNew")]
        public IActionResult GetMarketLinkageCMADetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            PostImplementationModel postImplementationModel = new PostImplementationModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            postImplementationModel.cbouserid = obj.userid;
            postImplementationModel.month = obj.monthid;
            postImplementationModel.year = obj.yearid.ToString();
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageCMADetailNew(postImplementationModel);
                var cropData = _ICBOFPPAPIList.GetCropProductionMasterData();

                var CropList = JsonConvert.DeserializeObject<List<cropProductionModel>>(cropData.Data);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<MarketLinkageCMAModel>>(resultList.Data);

                    for (int i = 0; i < output.Count; i++)
                    {

                        if (output[i].id == 6 && output[i].monthremark != null)
                        {

                            int[] numbers = Array.ConvertAll(output[i].monthremark.Split(','), int.Parse);
                            output[i].monthremark = String.Join(", ", numbers.Select(id => CropList.Find(c => c.id == id)?.crop));
                        }
                        if (output[i].id == 7 || output[i].id == 19)
                        {
                            output[i].monthremark = output[i].monthremark == "1" ? "Yes" : "No";
                        }
                    }
                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetRenewableEnergyDetailNew")]
        public IActionResult GetRenewableEnergyDetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            RnewableenergysourceinfrastModelNew postImplementationModel = new RnewableenergysourceinfrastModelNew();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            postImplementationModel.cbouserid = obj.userid;
            postImplementationModel.monthid = obj.monthid;
            postImplementationModel.yearid = obj.yearid;
            try
            {
                var resultList = _ICBOregistration.GetRenewableenergysourceinfrastDetailNew(postImplementationModel);
               
                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.userid);
                
                DropdownModel dropdownModel = new DropdownModel();
                dropdownModel.check = 2;
                dropdownModel.userid = obj.userid;
                var cboTypeDetails = _ICBOAPIList.GetCBODetailType(dropdownModel);

                if (resultList.IsSuccess && resultList.Data != null && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<RnewableenergysourceinfrastModelNew>>(resultList.Data);

                    if (cboDetail != null && cboDetail.Data.Length > 0)
                    {
                        var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);

                        for (int i = 0; i < renewableEnergyList.Count; i++)
                        {
                            if (renewableEnergyList[i].id == 1)
                            {
                                renewableEnergyList[i].monthremark = CBOData[0].agencyname;
                            }
                            if (renewableEnergyList[i].id == 2)
                            {
                                renewableEnergyList[i].monthremark = CBOData[0].typename;
                            }
                            if (renewableEnergyList[i].id == 3 && output[0].typeofcbo != null)
                            {
                                var CBODetailsType = JsonConvert.DeserializeObject<List<cboTypeDetailsModel>>(cboTypeDetails.Data);

                                renewableEnergyList[i].monthremark = CBODetailsType.Find(x => x.typeid == Convert.ToInt16(output[0].typeofcbo)).typename;
                            }
                            if (renewableEnergyList[i].id == 4)
                            {
                                renewableEnergyList[i].monthremark = output[0].nameofcbo;
                            }
                            if (renewableEnergyList[i].id == 5)
                            {
                                renewableEnergyList[i].monthremark = output[0].membersorshareholders;
                            }
                            if (renewableEnergyList[i].id == 6)
                            {
                                renewableEnergyList[i].monthremark = output[0].subprojectapprovedundertheproject;
                            }
                            if (renewableEnergyList[i].id == 7)
                            {
                                renewableEnergyList[i].monthremark = output[0].subprojectapprovedundertheproject == "1" ? "old" : "New";
                            }
                            if (renewableEnergyList[i].id == 8 && output[0].electricityconsumerbillnocbo != null)
                            {
                                renewableEnergyList[i].monthremark = output[0].electricityconsumerbillnocbo.ToString();
                            }
                            if (renewableEnergyList[i].id == 9 && output[0].capacityofsolarpanel != null)
                            {
                                renewableEnergyList[i].monthremark = output[0].capacityofsolarpanel.ToString();
                            }
                            if (renewableEnergyList[i].id == 10 && output[0].monthlyelectricityconsumption != null)
                            {
                                renewableEnergyList[i].monthremark = output[0].monthlyelectricityconsumption.ToString();
                            }
                            if (renewableEnergyList[i].id == 11 && output[0].monthlysolarenergyconsumption != null)
                            {
                                renewableEnergyList[i].monthremark = output[0].monthlysolarenergyconsumption.ToString();
                            }
                        }
                    }

                    result1.data = renewableEnergyList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = renewableEnergyList;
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

        [HttpPost, Route("GetEmploymentGenerationDetailNew")]
        public IActionResult GetEmploymentGenerationDetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            EmploymentGenerationObjectModel postImplementationModel = new EmploymentGenerationObjectModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            postImplementationModel.cbouserid = obj.userid;
            postImplementationModel.month = obj.monthid;
            postImplementationModel.year = obj.yearid;
            try
            {
                var resultList = _ICBOAPIList.GetEmploymentGenerationDetailNew(postImplementationModel);

                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.userid);

                DropdownModel dropdownModel = new DropdownModel();
                dropdownModel.check = 2;
                dropdownModel.userid = obj.userid;
                var cboTypeDetails = _ICBOAPIList.GetCBODetailType(dropdownModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<EmploymentGenerationModel>>(resultList.Data);

                    if (cboDetail != null && cboDetail.Data.Length > 0)
                    {
                        var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);

                        for (int i = 0; i < output.Count; i++)
                        {
                            if (output[i].id == 1)
                            {
                                output[i].response = CBOData[0].agencyname;
                            }
                            if (output[i].id == 2)
                            {
                                output[i].response = CBOData[0].typename;
                            }
                            if (output[i].id == 3)
                            {
                                output[i].response = CBOData[0].detailstypename;
                                
                            }
                            if (output[i].id == 4)
                            {
                                output[i].response = CBOData[0].cboname;
                            }
                        }
                    }
                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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

        [HttpPost, Route("GetMarketLinkagePPMapDetailNew")]
        public IActionResult GetMarketLinkagePPMapDetailNew(MneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            PostImplementationModel postImplementationModel = new PostImplementationModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();

            postImplementationModel.cbouserid = obj.userid;
            postImplementationModel.month = obj.monthid;
            postImplementationModel.yearid = obj.yearid;
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageMapDetailNew(postImplementationModel);

                var cboDetail = _ICBOAPIList.GetcboRegistrationDetails(obj.userid);

                DropdownModel dropdownModel = new DropdownModel();
                dropdownModel.check = 2;
                dropdownModel.userid = obj.userid;
                var cboTypeDetails = _ICBOAPIList.GetCBODetailType(dropdownModel);

                var cropData = _ICBOFPPAPIList.GetCropProductionMasterData();

                var CropList = JsonConvert.DeserializeObject<List<cropProductionModel>>(cropData.Data);

                var marketLinkageTypeList = _ICBOAPIList.GetMarketLinkageType();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<MarketLinkagePPMapModel>>(resultList.Data);

                    if (cboDetail != null && cboDetail.Data.Length > 0)
                    {
                        var CBOData = JsonConvert.DeserializeObject<List<CBODetail>>(cboDetail.Data);

                        for (int i = 0; i < output.Count; i++)
                        {
                            if (output[i].masterid == 1)
                            {
                                output[i].response = CBOData[0].agencyname;
                            }
                            if (output[i].masterid == 2)
                            {
                                output[i].response = CBOData[0].typename;
                            }
                            if (output[i].masterid == 4)
                            {
                                output[i].response = CBOData[0].detailstypename;

                            }
                            if (output[i].masterid == 3)
                            {
                                output[i].response = CBOData[0].cboname;
                            }
                            if (output[i].masterid == 6 && output[i].response != null)
                            {

                                int[] numbers = Array.ConvertAll(output[i].response.Split(','), int.Parse);
                                output[i].response = String.Join(", ", numbers.Select(id => CropList.Find(c => c.id == id)?.crop));
                            }
                            if (output[i].masterid == 12 && output[i].response != null)
                            {
                                var resultLinkageType = JsonConvert.DeserializeObject<List<MarketinkageType>>(marketLinkageTypeList);
                                int[] numbers = Array.ConvertAll(output[i].response.Split(','), int.Parse);
                                output[i].response = String.Join(", ", numbers.Select(id => resultLinkageType.Find(c => c.Value == id)?.Text));
                            }
                        }
                    }
                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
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
    }
}
