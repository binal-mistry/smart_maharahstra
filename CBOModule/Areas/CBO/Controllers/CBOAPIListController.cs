using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using CBOModule.Areas.Shared.Models;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Npgsql;
using SelectPdf;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using ZXing.QrCode;
using static CBOModule.Areas.CBO.Models.EslipModel;
//using Telerik.Web.Spreadsheet;
//using Telerik.Web;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CBOAPIListController : ControllerBase
    {
        //Created by Maharshi on 01-12-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICBOAPIList _ICBOAPIList;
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
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public CBOAPIListController(ICustomLogger customLogger, ICBOAPIList icboapiList, IHostingEnvironment environment, IConfiguration Configuration, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            var AppConfig = new AppSettings();
            Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);

            _customLogger = customLogger;
            _ICBOAPIList = icboapiList;
            _hostingEnvironment = environment;
            UserManagementUrl = AppConfig.UserManagementAPIUrl;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        [HttpPost, Route("GenerateUniqueCBOCOde")]
        public IActionResult GenerateUniqueCBOCOde(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GenerateUniqueCBOCOde(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertCBOFormatOneDetails")]
        public IActionResult InsertCBOFormatOneDetails(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertCBOFormatOneDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeletecbofinancialDetails")]
        public IActionResult DeletecbofinancialDetails(CBOFinancialDetailModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeletecbofinancialDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertCBOFormatTwoDetails")]
        public IActionResult InsertCBOFormatTwoDetails(CBOFormat2Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertCBOFormatTwoDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertCBOFormat4Details")]
        public IActionResult InsertCBOFormat4Details(CBOFormat4Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertCBOFormat4Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #region CBO Registration      
        [HttpGet, Route("GetFarmerDetail")]
        public IActionResult GetFarmerDetail()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetFarmerDetail();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Upload Attchments
        [HttpPost, Route("UploadAttchments")]
        public IActionResult UploadAttchments(IFormCollection data, int clientid, int userid, int pageType)
        {
            var jString = JsonConvert.SerializeObject(data);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string path = "";
            string filename = "";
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
                return Ok(JsonConvert.SerializeObject(filename));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion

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

        #region Proposal Sanction Details
        [HttpPost, Route("fatchProposalSanctionDetails")]
        public IActionResult fatchProposalSanctionDetails(ProposalSanctionModel proposalSanctionModel)
        {
            var jString = JsonConvert.SerializeObject(proposalSanctionModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.fatchProposalSanctionDetails(proposalSanctionModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddProposalSanctionDetails")]
        public IActionResult AddProposalSanctionDetails(ProposalSanctionModel proposalSanctionModel)
        {
            var jString = JsonConvert.SerializeObject(proposalSanctionModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.AddProposalSanctionDetails(proposalSanctionModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Proposal Sanction Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "SPAC Number already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Order Number already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Proposal Sanction Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Proposal Sanction Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Proposal Sanction Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateProposalSanctionDetails")]
        public IActionResult UpdateProposalSanctionDetails(ProposalSanctionModel proposalSanctionModel)
        {
            var jString = JsonConvert.SerializeObject(proposalSanctionModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.UpdateProposalSanctionDetails(proposalSanctionModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Proposal Sanction Details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "SPAC Number already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Order Number already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Proposal Sanction Details already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Proposal Sanction Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Proposal Sanction Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion

        #region Tranche1 Details        

        [HttpPost, Route("fatchStageMasterDetails")]
        public IActionResult fatchStageMasterDetails(Tranche1Model tranche1Model)
        {
            var jString = JsonConvert.SerializeObject(tranche1Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.fatchStageMasterDetails(tranche1Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("fatchCategoryMasterDetails")]
        public IActionResult fatchCategoryMasterDetails(Tranche1Model tranche1Model)
        {
            var jString = JsonConvert.SerializeObject(tranche1Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.fatchCategoryMasterDetails(tranche1Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("fatchTranche1Details")]
        public IActionResult fatchTranche1Details(Tranche1Model tranche1Model)
        {
            var jString = JsonConvert.SerializeObject(tranche1Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.fatchTranche1Details(tranche1Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddTranche1Details")]
        public IActionResult AddTranche1Details(Tranche1Model tranche1Model)
        {
            var jString = JsonConvert.SerializeObject(tranche1Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.AddTranche1Details(tranche1Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tranche1 Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tranche1 Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Tranche1 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tranche1 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Tranche1 Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateTranche1Details")]
        public IActionResult UpdateTranche1Details(Tranche1Model tranche1Model)
        {
            var jString = JsonConvert.SerializeObject(tranche1Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.UpdateTranche1Details(tranche1Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tranche1 Details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tranche1 Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Tranche1 Details already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Tranche1 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Tranche1 Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion

        #region Tranche2 Details

        [HttpGet, Route("fatchCaseMaster")]
        public IActionResult fatchCaseMaster()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.fatchCaseMaster();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("fatchTranche2Details")]
        public IActionResult fatchTranche2Details(Tranche2Model tranche2Model)
        {
            var jString = JsonConvert.SerializeObject(tranche2Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.fatchTranche2Details(tranche2Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddTranche2Details")]
        public IActionResult AddTranche2Details(Tranche2Model tranche2Model)
        {
            var jString = JsonConvert.SerializeObject(tranche2Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.AddTranche2Details(tranche2Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tranche2 Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tranche2 Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Tranche2 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tranche2 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Tranche2 Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateTranche2Details")]
        public IActionResult UpdateTranche2Details(Tranche2Model tranche2Model)
        {
            var jString = JsonConvert.SerializeObject(tranche2Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.UpdateTranche2Details(tranche2Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tranche2 Details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tranche2 Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Tranche2 Details already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Tranche2 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Tranche2 Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion


        #region Proposal Submission Checklist
        [HttpPost, Route("GetProposalSubmissionChecklistMasterData")]
        public IActionResult GetProposalSubmissionChecklistMasterData(ProposalSubmissionChecklistMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProposalSubmissionChecklistMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProposalSubmissionChecklist")]
        public IActionResult GetProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProposalSubmissionChecklist(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertProposalSubmissionChecklist")]
        public IActionResult InsertProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertProposalSubmissionChecklist(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Tranche3 Details


        [HttpPost, Route("fatchTranche3Details")]
        public IActionResult fatchTranche3Details(Tranche3Model tranche3Model)
        {
            var jString = JsonConvert.SerializeObject(tranche3Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.fatchTranche3Details(tranche3Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddTranche3Details")]
        public IActionResult AddTranche3Details(Tranche3Model tranche3Model)
        {
            var jString = JsonConvert.SerializeObject(tranche3Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.AddTranche3Details(tranche3Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tranche3 Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tranche3 Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Tranche3 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tranche3 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Tranche3 Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateTranche3Details")]
        public IActionResult UpdateTranche3Details(Tranche3Model tranche3Model)
        {
            var jString = JsonConvert.SerializeObject(tranche3Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.UpdateTranche3Details(tranche3Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tranche3 Details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tranche3 Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Tranche3 Details already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Tranche3 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Tranche3 Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion

        #region Tranche3 Details


        [HttpPost, Route("fatchTranche4Details")]
        public IActionResult fatchTranche4Details(Tranche4Model tranche4Model)
        {
            var jString = JsonConvert.SerializeObject(tranche4Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.fatchTranche4Details(tranche4Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddTranche4Details")]
        public IActionResult AddTranche4Details(Tranche4Model tranche4Model)
        {
            var jString = JsonConvert.SerializeObject(tranche4Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.AddTranche4Details(tranche4Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tranche4 Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tranche4 Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Tranche4 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tranche4 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Tranche4 Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateTranche4Details")]
        public IActionResult UpdateTranche4Details(Tranche4Model tranche4Model)
        {
            var jString = JsonConvert.SerializeObject(tranche4Model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.UpdateTranche4Details(tranche4Model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tranche4 Details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tranche4 Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Tranche4 Details already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Tranche4 Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Tranche4 Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion

        #region Proposal Submission Proposal
        [HttpPost, Route("GetProposalSubmissionProposalData")]
        public IActionResult GetProposalSubmissionProposalData(ProposalSubmissionProposalModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProposalSubmissionProposalData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertProposalSubmissionProposal")]
        public IActionResult InsertProposalSubmissionProposal(ProposalSubmissionProposalModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertProposalSubmissionProposal(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        [HttpPost, Route("GetCBOFormatOneData")]
        public IActionResult GetCBOFormatOneData(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormatOneData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOFormatTwoData")]
        public IActionResult GetCBOFormatTwoData(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormatTwoData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOFormatFourData")]
        public IActionResult GetCBOFormatFourData(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormatFourData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertCBOFormat3Details")]
        public IActionResult InsertCBOFormat3Details(CBOFormat3Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertCBOFormat3Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOFormatThreeData")]
        public IActionResult GetCBOFormatThreeData(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormatThreeData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #region Get CBO User Form Master Data

        [HttpPost, Route("GetCBOUserFormMasterData")]
        public IActionResult GetCBOUserFormMasterData(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOUserFormMasterData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Get CBO Registration Primary Saction Data

        [HttpPost, Route("GetCBORegistrationPrimarySactionData")]
        public IActionResult GetCBORegistrationPrimarySactionData(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBORegistrationPrimarySactionData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region FPP Section 3
        [HttpGet, Route("GetProposedSubjectTypeList")]
        public IActionResult GetProposedSubjectTypeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProposedSubjectTypeList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetProposedSubjectSocialCategoryList")]
        public IActionResult GetProposedSubjectSocialCategoryList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProposedSubjectSocialCategoryList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetElectricCityPowerConnectionList")]
        public IActionResult GetElectricCityPowerConnectionList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetElectricCityPowerConnectionList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertFPPSectionThreeDetails")]
        public IActionResult InsertFPPSectionThreeDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionThreeDetails(obj);
                //if (resultList.IsSuccess && resultList.Data != null)
                //{
                //    return Ok(JsonConvert.SerializeObject(resultList));
                //}
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FPP Section 3 saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "FPP Section 3 updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "FPP Section 3 updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating FPP Section 3";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating FPP Section 3";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetBusinessActivityLabelList")]
        public IActionResult GetBusinessActivityLabelList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetBusinessActivityLabelList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("getFPPSectionThreeDetails")]
        public IActionResult getFPPSectionThreeDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionThreeDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("getFPPSectionThreeInfraStrtuctureDetails")]
        public IActionResult getFPPSectionThreeInfraStrtuctureDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionThreeInfraStrtuctureDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Scrutiny view activity checklist

        [HttpPost, Route("GetScrutinyActivityChecklistMasterData")]
        public IActionResult GetScrutinyActivityChecklistMasterData(ScrutinyActivityChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetScrutinyActivityChecklistMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetScrutinyActivityScreeningData")]
        public IActionResult GetScrutinyActivityScreeningData()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetScrutinyActivityScreeningData();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertScrutinyActivityChecklist")]
        public IActionResult InsertScrutinyActivityChecklist(ScrutinyActivityChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertScrutinyActivityChecklist(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion

        #region Get CBO Status screen
        [HttpPost, Route("GetCBOStatusData")]
        public IActionResult GetCBOStatusData(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOStatusData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region CBO Forward, Revert and Reject
        [HttpPost, Route("GetCBOFormForwardDetail")]
        public IActionResult GetCBOFormForwardDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormForwardDetail(model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("FormwardCBOFormDetail")]
        [CustomeAuthorization]
        public IActionResult FormwardCBOFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.FormwardCBOFormDetail(model, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                else if (!resultList.IsSuccess && resultList.Message != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOFormDetail")]
        public IActionResult GetCBOFormDetail(CBOFormActionModel model)
        {

            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormDetail(model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOAllFormDetail")]
        public IActionResult GetCBOAllFormDetail(CBOFormActionModel model)
        {

            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOAllFormDetail(model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("RevertedCBOFormDetail")]
        [CustomeAuthorization]
        public IActionResult RevertedCBOFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.RevertedCBOFormDetail(model, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("getFPPSectionThreeBuyerDetails")]
        public IActionResult getFPPSectionThreeBuyerDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionThreeBuyerDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("getFPPSectionThreeKeyComponenetsDetails")]
        public IActionResult getFPPSectionThreeKeyComponenetsDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionThreeKeyComponenetsDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet, Route("GetBuyerOrganizationTypeList")]
        public IActionResult GetBuyerOrganizationTypeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetBuyerOrganizationTypeList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("getFPPSectionThreeAgriProduceAggregationsDetails")]
        public IActionResult getFPPSectionThreeAgriProduceAggregationsDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionThreeAgriProduceAggregationsDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region CBO log Detail

        [HttpGet, Route("GetScrutinyFormList")]
        public IActionResult GetScrutinyFormList()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetScrutinyFormList();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetSectionWiseScrutinyActivity")]
        [CustomeAuthorization]
        public IActionResult GetSectionWiseScrutinyActivity(CBOFormActionModel model)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetSectionWiseScrutinyActivity(model, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOFormLog")]
        public IActionResult GetCBOFormLog(CBOFormActionModel model)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOFormLog(model, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetCBODashboard")]
        public IActionResult GetCBODashboard()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBODashboard(authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion


        #region FPP Section 5
        [HttpPost, Route("InsertFPPSectionFiveBudgetDetails")]
        public IActionResult InsertFPPSectionFiveBudgetDetails(CommonBudgetModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionFiveBudgetDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Sub project budget Data added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Sub project budget Data already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Sub project budget Data";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Sub project budget Data";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Sub project budget Data";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("getFPPSectionFiveBudgetDetails")]
        public IActionResult getFPPSectionFiveBudgetDetails(CommonBudgetModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionFiveBudgetDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("InsertFPPSectionFiveFinanceDetails")]
        public IActionResult InsertFPPSectionFiveFinanceDetails(CommonFinanceModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionFiveFinanceDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Means of finance Data added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Means of finance Data already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Means of finance Data";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Means of finance Data";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("getFPPSectionFiveFinanceDetails")]
        public IActionResult getFPPSectionFiveFinanceDetails(CommonFinanceModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionFiveFinanceDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("InsertFPPSectionFiveFinanceIndicatorDetails")]
        public IActionResult InsertFPPSectionFiveFinanceIndicatorDetails(SubProjectFinanceIndocatorModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionFiveFinanceIndicatorDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("getFPPSectionFiveFinanceInicatorDetails")]
        public IActionResult getFPPSectionFiveFinanceInicatorDetails(SubProjectFinanceIndocatorModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionFiveFinanceInicatorDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Primary Saction Reject Checklist
        [HttpPost, Route("GetRejectChecklistMasterData")]
        public IActionResult GetRejectChecklistMasterData(RejectChecklistMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetRejectChecklistMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetRejectChecklist")]
        public IActionResult GetRejectChecklist(RejectChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetRejectChecklist(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertRejectChecklist")]
        public IActionResult InsertRejectChecklist(RejectChecklistModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertRejectChecklist(obj, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        [HttpPost, Route("getFPPSectionThreeProposedObjectivesDetails")]
        public IActionResult getFPPSectionThreeProposedObjectivesDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionThreeProposedObjectivesDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("getFPPSectionThreeQualityofAgriProduceDetails")]
        public IActionResult getFPPSectionThreeQualityofAgriProduceDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionThreeQualityofAgriProduceDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        #region Procurment
        [HttpPost, Route("InsertProposedSubprojectKeycomponentactivityDetails")]
        public IActionResult InsertProposedSubprojectKeycomponentactivityDetails(FPPSectionThreeKeyComponentView obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertProposedSubprojectKeycomponentactivityDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("getProposedSubprojectKeycomponentactivityDetails")]
        public IActionResult getProposedSubprojectKeycomponentactivityDetails(FPPSectionThreeKeyComponentView obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getProposedSubprojectKeycomponentactivityDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("getProcurementSubProjectListCBOWiseDetails")]
        public IActionResult getProcurementSubProjectListCBOWise(FPPSectionThreeKeyComponentView obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getProcurementSubProjectListCBOWise(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("GetProcurementStageList")]
        public IActionResult GetProcurementStageList(ProcurementStagesModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProcurementStageList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertProcurementStagesDetails")]
        public IActionResult InsertProcurementStagesDetails(ProcurementStagesModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertProcurementStagesDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetProcurementCommonDetails")]
        public IActionResult GetProcurementCommonDetails(ProcurementStagesModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProcurementCommonDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        //Code is working, commented because telerik license package is not available
        [HttpPost, Route("Upload")]
        public ActionResult Upload(IFormFile file, string cbonumber)
        {
            string path = "";
            string filename = "";
            //foreach (var file in data.Files)
            //{
            if (file.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    var filetype = "";

                    string fileExtension = Path.GetExtension(file.FileName);
                    string myFileName = Path.GetFileNameWithoutExtension(file.FileName);

                    var fileName = Path.GetFileName(myFileName + "_" + DateTime.Now.ToString("ddmmyyhhmmss"));
                    var FullFileName = fileName + fileExtension;

                    path = SaveFileInFolder(fileBytes, FullFileName, _hostingEnvironment.WebRootPath);
                    filename = FullFileName;

                    if (fileExtension.ToLower() == ".pdf")
                    {
                        filetype = "pdf";
                    }
                    else
                    {
                        filetype = "excel";
                    }

                    BusinessCalculatorFile obj = new BusinessCalculatorFile();
                    obj.cbonumber = cbonumber;
                    obj.attachedfilename = filename;
                    obj.filetype = filetype;
                    var resultList = _ICBOAPIList.InsertBusinessCalculatorCBOFile(obj);
                }
            }
            //}

            //var workbook = Workbook.Load(file.OpenReadStream(), Path.GetExtension(file.FileName));
            //return Content(workbook.ToJson(), Telerik.Web.Spreadsheet.MimeTypes.JSON);
            return Ok(JsonConvert.SerializeObject(filename));
        }

        //var workbook = Workbook.Load(file.OpenReadStream(), Path.GetExtension(file.FileName));
        //return Content(workbook.ToJson(), Telerik.Web.Spreadsheet.MimeTypes.JSON);
        //}

        //[HttpPost, Route("GetCBOBusinessCalculatorFile")]
        //public IActionResult GetCBOBusinessCalculatorFile(string cbonumber)
        //{
        //    string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
        //    try
        //    {
        //        var resultList = _ICBOAPIList.GetCBOBusinessCalculatorFile(cbonumber);
        //        var result = JsonConvert.SerializeObject(resultList);
        //        //var resultdata = result[0];
        //        dynamic data = JObject.Parse(result);
        //        //var userObj = data.Data;
        //        //var userObj = JObject.Parse(result);
        //        var attachedfile = Convert.ToString(data["Data"][0]["attachedfilename"]);

        //        string checkPath = "";
        //        checkPath = Path.Combine(_hostingEnvironment.WebRootPath, "CBOAttachments");

        //        if (!Directory.Exists(checkPath))
        //        {
        //            DirectoryInfo di = Directory.CreateDirectory(checkPath);
        //        }
        //        var destinationPath = Path.Combine(checkPath, attachedfile);

        //        if (System.IO.File.Exists(destinationPath))
        //        {
        //            var realfile = ReadFile(destinationPath);

        //            //byte[] file = File.ReadAllBytes("{FilePath}");

        //            Stream stream = new MemoryStream(realfile);

        //            var workbook = Workbook.Load(stream, Path.GetExtension(destinationPath));
        //            return Content(workbook.ToJson(), Telerik.Web.Spreadsheet.MimeTypes.JSON);
        //        }
        //        if (resultList.IsSuccess && resultList.Data != null)
        //        {
        //            return Ok(JsonConvert.SerializeObject(resultList));
        //        }
        //        return BadRequest(JsonConvert.SerializeObject(resultList));
        //    }
        //    catch (Exception ex)
        //    {
        //        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
        //        return BadRequest(new { message = ex.Message, isException = true });
        //    }
        //}
        public static byte[] ReadFile(string filePath)
        {
            byte[] buffer;
            FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            try
            {
                int length = (int)fileStream.Length;  // get file length
                buffer = new byte[length];            // create buffer
                int count;                            // actual number of bytes read
                int sum = 0;                          // total number of bytes read

                // read until Read method returns 0 (end of the stream has been reached)
                while ((count = fileStream.Read(buffer, sum, length - sum)) > 0)
                    sum += count;  // sum is a buffer offset for next reading
            }
            finally
            {
                fileStream.Close();
            }
            return buffer;
        }

        [HttpPost, Route("UpdateCBOCodeCBORegistrationUserDetails")]
        public IActionResult UpdateCBOCodeCBORegistrationUserDetails(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.UpdateCBOCodeCBORegistrationUserDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #region Desk wise section detail
        [HttpPost, Route("GetSectionWiseDeskList")]
        public IActionResult GetSectionWiseDeskList(DeskWiseSectionDetail obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetSectionWiseDeskList(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetDeskWiseSectionDetail")]
        public IActionResult GetDeskWiseSectionDetail(DeskWiseSectionDetail obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetDeskWiseSectionDetail(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetLevelByDesk")]
        public IActionResult GetLevelByDesk(DeskWiseSectionDetail obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetLevelByDesk(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion

        #region Post Implementation Api
        [HttpPost, Route("GetMarketLinkageMapDetail")]
        public IActionResult GetMarketLinkageMapDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageMapDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveMarketLinkageMapDetail")]
        public IActionResult SaveMarketLinkageMapDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.SaveMarketLinkageMapDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetFinanceDetail")]
        public IActionResult GetFinanceDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetFinanceDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveFinanceDetail")]
        public IActionResult SaveFinanceDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.SaveFinanceDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetComponentDetail")]
        public IActionResult GetComponentDetail()
        {
            string authToken = Request.Headers["authToken"].ToString();
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetComponentDetail();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetFarmerReachDetail")]
        public IActionResult GetFarmerReachDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetFarmerReachDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveFarmerReachDetail")]
        public IActionResult SaveFarmerReachDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.SaveFarmerReachDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetMarketLinkageCMADetail")]
        public IActionResult GetMarketLinkageCMADetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageCMADetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("SaveMarketLinkageCMADetail")]
        public IActionResult SaveMarketLinkageCMADetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.SaveMarketLinkageCMADetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetEmploymentcategoryList")]
        public IActionResult GetEmploymentcategoryList()
        {
            string authToken = Request.Headers["authToken"].ToString();
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetEmploymentcategoryList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetEmploymentGenerationDetail")]
        public IActionResult GetEmploymentGenerationDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetEmploymentGenerationDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("SaveEmploymentGenerationDetail")]
        public IActionResult SaveEmploymentGenerationDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.SaveEmploymentGenerationDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        [HttpPost, Route("GetCBOCode")]
        public IActionResult GetCBOCode(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOCode(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #region report
        [HttpPost, Route("GetCBORegisteredUserFormDetail")]
        public IActionResult GetCBORegisteredUserFormDetail(CBOReportFilterDetail obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBORegisteredUserFormDetail(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetCBOPendingDocumentReportDetail")]
        public IActionResult GetCBOPendingDocumentReportDetail(CBOReportFilterDetail obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOPendingDocumentReportDetail(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion
        [HttpGet, Route("GetFinancialYearList")]
        public IActionResult GetFinancialYearList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetFinancialYearList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("DownloadCBODocument")]
        public async Task<IActionResult> DownloadCBODocument([FromQuery] string file)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "CBOAttachments");
                //var folderName = Path.Combine(@"CBOAttachments");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
                var filePath = Path.Combine(pathToSave, file);
                if (!System.IO.File.Exists(filePath))
                    return NotFound();
                var memory = new MemoryStream();
                using (var stream = new FileStream(filePath, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;
                return File(memory, GetContentType(filePath), file);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();
            string contentType;
            if (!provider.TryGetContentType(path, out contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }
        [HttpPost, Route("InsertFPPSectionThreeKeyComponentsDetails")]
        public IActionResult InsertFPPSectionThreeKeyComponentsDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionThreeKeyComponentsDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FPP Section 3 saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "FPP Section 3 updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "FPP Section 3 updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating FPP Section 3";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating FPP Section 3";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpGet, Route("GetBusinessActivityLabelListDropDown")]
        public IActionResult GetBusinessActivityLabelListDropDown()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetBusinessActivityLabelListDropDown();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("ProcurementSubDropDownList")]
        public IActionResult ProcurementSubDropDownList(ProcurementSubDropDownList obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.ProcurementSubDropDownList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetFppsectionthreeviewverification")]
        public IActionResult GetFppsectionthreeviewverification(CommonModelforFPP model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetFppsectionthreeviewverification(model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetProcurementSubmitVerification")]
        public IActionResult GetProcurementSubmitVerification(CommonModelforFPP model)
        {
            //string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProcurementSubmitVerification(model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCbodashboarddata")]
        public IActionResult GetCbodashboarddata(CbodashboarddataModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCbodashboarddata(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpGet, Route("GetTotalCBO")]
        public IActionResult GetTotalCBO()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetTotalCBO();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "GetTotalCBO");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetPropsalCBORegisteredUserDetail")]
        public IActionResult GetPropsalCBORegisteredUserDetail(PostImplementationModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetPropsalCBORegisteredUserDetail(model, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBODeskDesignationPendingReportDetail")]
        public IActionResult GetCBODeskDesignationPendingReportDetail(CBOReportFilterDetail obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBODeskDesignationPendingReportDetail(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetEquipmentList")]
        public IActionResult GetEquipmentList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetEquipmentList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpGet, Route("GetUnitList")]
        public IActionResult GetUnitList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetUnitList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("ApproveCBOForm")]
        [CustomeAuthorization]
        public IActionResult ApproveCBOFormBySuperUser(ForwardCBOForm obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            //var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.ApproveCBOFormBySuperUser(obj, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                else if (!resultList.IsSuccess && resultList.Message != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "Approve CBO Form");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetcboRegistrationDetails")]
        public IActionResult GetcboRegistrationDetails(string userid)
        {

            var jString = JsonConvert.SerializeObject(userid);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetcboRegistrationDetails(userid);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                else if (!resultList.IsSuccess && resultList.Message != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "Approve CBO Form");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetMarketLinkageType")]
        public IActionResult GetMarketLinkageType()
        {

            //var jString = JsonConvert.SerializeObject();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageType();

                if (resultList != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "Approve CBO Form");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertFPPSectionThreePhase1Details")]
        public IActionResult InsertFPPSectionThreePhase1Details(FPPSectionThreePhase1Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionThreePhase1Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Proposed sub-project details saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Proposed sub-project details updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Proposed sub-project details updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Proposed sub-project details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Proposed sub-project details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertFPPSectionThreePhase2Details")]
        public IActionResult InsertFPPSectionThreePhase2Details(FPPSectionThreePhase2Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionThreePhase2Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Details of existing infrastructure saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Details of existing infrastructure updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Details of existing infrastructure updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Details of existing infrastructure";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Details of existing infrastructure";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertFPPSectionThreePhase3Details")]
        public IActionResult InsertFPPSectionThreePhase3Details(FPPSectionThreePhase3Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionThreePhase3Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Agri./Horti.Produce aggregation plan saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Agri./Horti.Produce aggregation plan updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Agri./Horti.Produce aggregation plan updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Agri./Horti.Produce aggregation plan";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Agri./Horti.Produce aggregation plan";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertFPPSectionThreePhase4Details")]
        public IActionResult InsertFPPSectionThreePhase4Details(FPPSectionThreePhase4Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionThreePhase4Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Details of buyers saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Details of buyers updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Details of buyers updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Details of buyers";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Details of buyers";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertFPPSectionThreePhase5Details")]
        public IActionResult InsertFPPSectionThreePhase5Details(FPPSectionThreePhase5Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionThreePhase5Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Quality parameters saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Quality parameters updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Quality parameters updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Quality parameters";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Quality parameters";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertFPPSectionThreePhase6Details")]
        public IActionResult InsertFPPSectionThreePhase6Details(FPPSectionThreePhase6Save obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertFPPSectionThreePhase6Details(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Components of sub-project saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Components of sub-project updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Components of sub-project updated successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Components of sub-project";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Components of sub-project";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetCSATechnologyDetail")]
        public IActionResult GetCSATechnologyDetail(CSATechnologyDetail obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCSATechnologyDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveCSATechnologyDetail")]
        public IActionResult SaveCSATechnologyDetail(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.SaveCSATechnologyDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCSATechnologyName")]
        public IActionResult GetCSATechnologyName(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCSATechnologyName(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("UploadPDFFile")]
        public IActionResult UploadPDFFile(IFormCollection data, string cbonumber)
        {
            var jString = JsonConvert.SerializeObject(data);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string path = "";
            string filename = "";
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
                            var filetype = "";

                            string fileExtension = Path.GetExtension(file.FileName);
                            string myFileName = Path.GetFileNameWithoutExtension(file.FileName);

                            var fileName = Path.GetFileName(myFileName + "_" + DateTime.Now.ToString("ddmmyyhhmmss"));
                            var FullFileName = fileName + fileExtension;

                            path = SaveFileInFolder(fileBytes, FullFileName, _hostingEnvironment.WebRootPath);
                            filename = FullFileName;

                            if (fileExtension.ToLower() == ".pdf")
                            {
                                filetype = "pdf";
                            }
                            else
                            {
                                filetype = "excel";
                            }

                            BusinessCalculatorFile obj = new BusinessCalculatorFile();
                            obj.cbonumber = cbonumber;
                            obj.attachedfilename = filename;
                            obj.filetype = filetype;
                            var resultList = _ICBOAPIList.InsertBusinessCalculatorCBOFile(obj);

                        }
                    }
                }
                return Ok(JsonConvert.SerializeObject(filename));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetCBOBusinessCalculatorPDFFile")]
        public IActionResult GetCBOBusinessCalculatorPDFFile(string cbonumber, string filetype)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                //filetype = "pdf";
                var resultList = _ICBOAPIList.GetCBOBusinessCalculatorFile(cbonumber, filetype);
                //var result = JsonConvert.SerializeObject(resultList);
                ////var resultdata = result[0];
                //dynamic data = JObject.Parse(result);
                ////var userObj = data.Data;
                ////var userObj = JObject.Parse(result);
                //var attachedfile = Convert.ToString(data["Data"][0]["attachedfilename"]);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetGHGgoatRearingdetails")]
        public IActionResult GetGHGgoatRearingdetails(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetGHGgoatRearingdetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpGet, Route("GetGHGgoatRearingdetailsDropdown")]
        public IActionResult GetYearDetails()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetGHGgoatRearingdetailsDropdown();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("saveGHGgoatRearingdetails")]
        public IActionResult saveGHGgoatRearingdetails(PostImplementationModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.saveGHGgoatRearingdetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCSATechnologyReport")]
        public IActionResult GetCSATechnologyReport(CSATechnologyDetail obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCSATechnologyReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetRenewableEnergySourceInfrastReport")]
        public IActionResult GetRenewableEnergySourceInfrastReport(PostImplementationReport obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetRenewableEnergySourceInfrastReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetFinanceReport")]
        public IActionResult GetFinanceReport(PostImplementationReport obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetFinanceReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetFarmerReachReport")]
        public IActionResult GetFarmerReachReport(PostImplementationReport obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetFarmerReachReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetEmploymentGenerationReport")]
        public IActionResult GetEmploymentGenerationReport(PostImplementationReport obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetEmploymentGenerationReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetMarketLinkageCMAReport")]
        public IActionResult GetMarketLinkageCMAReport(PostImplementationReport obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageCMAReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetMarketLinkagePPMapReport")]
        public IActionResult GetMarketLinkagePPMapReport(PostImplementationReport obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkagePPMapReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetGHGvaluechainReport")]
        public IActionResult GetGHGvaluechainReport(GHGvaluechainReport obj)
        {


            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetGHGvaluechainReport(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpGet, Route("getRIUListDetails")]
        public IActionResult getRIUListDetails()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.getRIUListDetails();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetProcurementReport")]
        public IActionResult GetProcurementReport(CbodashboarddataModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProcurementReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #region Desstrict wise report
        [HttpPost, Route("GetDistrictWiseCBOUserFormReportData")]
        public IActionResult GetDistrictWiseCBOUserFormReportData(CbodashboarddataModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetDistrictWiseCBOUserFormReportData(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion
        [HttpPost, Route("GetKPIReport")]
        public IActionResult GetKPIReport(CbodashboarddataModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetKPIReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpPost, Route("GetCBOUserWiseFormStatusData")]
        public IActionResult GetCBOUserWiseFormStatusData(CBOGEOTaggingModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();

            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOUserWiseFormStatusData(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }



        [HttpPost, Route("GetMNEIndicatorCount")]
        public IActionResult GetMNEIndicatorCount()
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetMNEIndicatorCount(authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetDistrictAndCBODetails")]
        public IActionResult GetDistrictAndCBODetails(CboAndDistrictDetails obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetDistrictAndCBODetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetKPICBOLevelReport")]
        public IActionResult GetKPICBOLevelReport(CbodashboarddataModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetKPICBOLevelReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("DeleteProposedobjective")]
        public IActionResult DeleteProposedobjective(ProposedobjectiveModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteProposedobjective(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Details Proposed objective deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Details Proposed objective deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Proposed objective";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Proposed objective";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Proposed objective";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Proposed objective";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("DeleteAgriProduceAggregation")]
        public IActionResult DeleteAgriProduceAggregation(AgriProduceAggregationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteAgriProduceAggregation(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Details Agri./Horti.Produce aggregation plan deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Details Agri./Horti.Produce aggregation plan deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Agri./Horti.Produce aggregation plan";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Agri./Horti.Produce aggregation plan";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Agri./Horti.Produce aggregation plan";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Agri./Horti.Produce aggregation plan";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("DeleteQualityParametersofAgriProduce")]
        public IActionResult DeleteQualityParametersofAgriProduce(QualityofAgriProduceModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteQualityParametersofAgriProduce(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Details Quality Parameters of Agri Produce deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Details Quality Parameters of Agri Produce deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Quality Parameters of Agri Produce";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Quality Parameters of Agri Produce";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Quality Parameters of Agri Produce";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Quality Parameters of Agri Produce";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("DeleteFppSectionFiveBudgetDetails")]
        public IActionResult DeleteFppSectionFiveBudgetDetails(SubProjectBudgetModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteFppSectionFiveBudgetDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Budget Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Budget Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Budget Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Budget Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Budget Details";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Budget Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetRIUKPIReport")]
        public IActionResult GetRIUKPIReport(CbodashboarddataModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetRIUKPIReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("getFPPSectionThreeBusinessActivityApprovalDetails")]
        public IActionResult getFPPSectionThreeBusinessActivityApprovalDetails(FPPSectionThree obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                FPPSectionThree obj1 = new FPPSectionThree();
                var resultList = _ICBOAPIList.getFPPSectionThreeBusinessActivityApprovalDetails(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("GetGrantWiseReport")]
        public IActionResult GetGrantWiseReport(CbodashboarddataModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetGrantWiseReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "GetGrantWiseReport");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("ProcurementApprovedSubComponentDropDownList")]
        public IActionResult ProcurementApprovedSubComponentDropDownList(ProcurementApprovedSubComponentDropDownModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jString = JsonConvert.SerializeObject(obj);
            try
            {
                var resultList = _ICBOAPIList.ProcurementApprovedSubComponentDropDownList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetProcurementTenderList")]
        public IActionResult GetProcurementTenderList(ProcurementtendorlistModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProcurementTenderList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("DeleteProcurementTender")]
        public IActionResult DeleteProcurementTender(ProcurementStagesModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteProcurementTender(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tender deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tender deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting tender";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting tender";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting tender";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Agri./Horti.Produce aggregation plan";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("FormwardCBOProcurementFormDetail")]
        [CustomeAuthorization]
        public IActionResult FormwardCBOProcurementFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.FormwardCBOProcurementFormDetail(model, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                else if (!resultList.IsSuccess && resultList.Message != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("RevertedCBOProcurementFormDetail")]
        [CustomeAuthorization]
        public IActionResult RevertedCBOProcurementFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.RevertedCBOProcurementFormDetail(model, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("DeleteBusinessActivityComponent")]
        public IActionResult DeleteBusinessActivityComponent(BusinessActivitiesComponenetsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteBusinessActivityComponent(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Business Activity Components deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Business Activity Components deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Business Activity Components";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Business Activity Components";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Business Activity Components";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Business Activity Components";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProgressReportLabelList")]
        public IActionResult GetProgressReportLabelList(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportLabelList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProgressReportBillDetailList")]
        public IActionResult GetProgressReportBillDetailList(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportBillDetailList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProgressReportBillDataList")]
        public IActionResult GetProgressReportBillDataList(CBOAPIModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportBillDataList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProgressReportWorkType")]
        public IActionResult GetProgressReportWorkType(DropdownModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportWorkType(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProgressReportTenderListData")]
        public IActionResult GetProgressReportTenderListData(DropdownModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportTenderListData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("InsertProgressReportDetail")]
        public IActionResult InsertProgressReportDetail(ProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertProgressReportDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProgressReportDetailList")]
        public IActionResult GetProgressReportDetailList(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportDetailList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetProgressReportDataByID")]
        public IActionResult GetProgressReportDataByID(ProgressReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProgressReportDataByID(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("FormwardCBOProgressReportFormDetail")]
        [CustomeAuthorization]
        public IActionResult FormwardCBOProgressReportFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.FormwardCBOProgressReportFormDetail(model, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                else if (!resultList.IsSuccess && resultList.Message != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("RevertedProgressReportFormDetail")]
        [CustomeAuthorization]
        public IActionResult RevertedProgressReportFormDetail(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.RevertedProgressReportFormDetail(model, authToken);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetProjectImplementationReportDetails")]
        public IActionResult GetProjectImplementationReportDetails(ProjectImplementationReportModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProjectImplementationReportDetails(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("getDIUListDetails")]
        public IActionResult getDIUListDetails(DIUDropdown obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.getDIUListDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetCBOLevelProjectImplementationReportDetails")]
        public IActionResult GetCBOLevelProjectImplementationReportDetails(ProjectImplementationReportModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOLevelProjectImplementationReportDetails(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        //[HttpGet, Route("GetData")]
        ////public async Task<Result<string>> GetData()
        //public async Task<IActionResult> GetData()
        //{
        //    //var jString = JsonConvert.SerializeObject(obj);
        //    //string authToken = Request.Headers["authToken"].ToString();
        //    string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
        //    var resultList = new Result<string>();
        //    try
        //    {
        //        //var resultList = _ICBOAPIList.GetData();
        //        //string authToken = "Q0w7c0Nqn5phzoSgnP4wFs6XCb2qIWMbWGTZCLGrhfaeLY2HPSBEl5Jt1sjGmA_UEbIKWPZspBHXXj_6jJUjviCNEXp4TQ0_f6GndkBsuzW8XogcJ49HmzqGQcBfmWjuYcaU4dOIkK-it6yMzaQZQRY3zpTLQbx7-t5-1QOdJ5F0qdfORzlBtjrh1sb7mKDB5vv3dj7OqlYDBciUskLbnyJ-d9F4kTurJb5mLNfw2rU1GO_nfndVhSGW3j-W67_v7dBqp9Ir1tcq3d-nyK3kW0aWMDUnpZY0pPoU07nwLIc";
        //        //string authToken = "J5Dl9BJt39KNlEZTONKdviMaXGqJn0D1SQpugKx4Ui6On4Cx_4Q1JLUCEguDTTc3-bxGBOHM-VLZXan3LoKFjikbDN7_S-h52iPq19tWfHRzrF-is9eYt_fvnabJOjYIjaI4V2K8DF-pZzS9j8D15k6WuxatHew7dMV2q4ll6ykRwQyyCtwL_G8LUfLptvO6Os7bcT5Or-ti0yHjlbaHidvwrPpdQM4_n7lc3Hn9t3inZkugk5dQMRzSHDNR3GvaDIRQdEVvhozrwvf6mEex6bcC1D4we_lvMmHRqsxewxc";
        //        string authToken = "hVE7K-9NJQc3K9xG1KO1m7a09v4eZ7lRsSuGMEoY8ZHoFAUHzj8XnuvLRxFwz1kKU0p4YjLPkpFshu7kCPrWtUozwpE-nxqO1naTu8RALUhYUQgnFG5D9MrPGnGfxwnkXRoq6UKJ8vnD6-icFRAjY8kHWx-K_BgxL8MErn0Mz0WvG7mXO7msrGccG19La7hayNYTr9GGcfZVR53tu5NyzO2A7TRycxXphVNSI6yKhL3-9Syh2GyiNA7cvFPC3OO_autFmOFxl2Olzie3WQeXb0QDaceZu4luAg_S7kQHBlg";
        //        string api_url_param = "http://mahaparwanaapi.mahaitgov.in/api/MahaParwanaMergeApi/GetMergingApiDetails";
        //        //var response0 = await CallGetAsyncAPI0<object>(authToken, api_url_param);

        //        HttpClient client = new HttpClient();
        //        client.DefaultRequestHeaders.Add("Authorization", authToken);
        //        string json = await client.GetStringAsync(api_url_param);

        //        //using (HttpClient client = new HttpClient())
        //        //{
        //        //    // Note: this code assumes that the `postman.uipath.rocks` receives
        //        //    // a **Bearer** token. If it receives another kind of authentication
        //        //    // scheme, you should use it instead of "Bearer".
        //        //    client.DefaultRequestHeaders.Authorization
        //        //                 = new AuthenticationHeaderValue("Bearer", authToken);
        //        //    await client.GetStringAsync("http://mahaparwanaapi.mahaitgov.in/api/MahaParwanaMergeApi/GetMergingApiDetails");
        //        //}
        //        dynamic customersList = JsonConvert.DeserializeObject(json);
        //        return Ok(customersList);
        //    }
        //    catch (Exception ex)
        //    {
        //        // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
        //        //return BadRequest(new { message = ex.Message, isException = true });
        //        return BadRequest(JsonConvert.SerializeObject(operation));
        //    }
        //}

        //private async Task<HttpResponseMessage> CallGetAsyncAPI0<T>(string accesstoken, string APIUrl)
        //{
        //    _httpClient = _httpClientFactory.CreateClient();
        //   // _httpClient.BaseAddress = new Uri(_baseUrl);
        //    _httpClient.DefaultRequestHeaders.Accept.Clear();
        //    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
        //    _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //    var response = await _httpClient.GetAsync(APIUrl);
        //    //using (var sread = new StreamReader(response))
        //    //using (var jsonText = new JsonTextReader(sread))
        //    //{
        //    //    var serialiser = new JsonSerializer();
        //    //    return serialiser.Deserialize<T>(jsonText);
        //    //}
        //    return response;
        //}
        [HttpPost, Route("GetProcurementTednerComponentDetails")]
        public IActionResult GetProcurementTednerComponentDetails(ProcurementTenderComponentDetails obj)
        {
            //string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProcurementTednerComponentDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetProcurementCBOFormForwardDetaildata")]
        public IActionResult GetProcurementCBOFormForwardDetaildata(CBOFormActionModel model)
        {
            string authToken = Request.Headers["authToken"].ToString();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProcurementCBOFormForwardDetaildata(model);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetProcurementDistrictWiseCBOReport")]
        public IActionResult GetProcurementDistrictWiseCBOReport(ProcurementDistrictWiseCBOReport obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProcurementDistrictWiseCBOReport(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpPost, Route("GetCboDetailsforTraining")]
        public IActionResult GetCboDetailsforTraining(cbodetails obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCboDetailsforTraining(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetESlipDefaultCBODetails")]
        public IActionResult GetESlipDefaultCBODetails(CBOCommonDetails model)
        {
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetESlipDefaultCBODetails(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpGet, Route("getESlipPaymentofNature")]
        public IActionResult getESlipPaymentofNature()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.getESlipPaymentofNature();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("GetESlipTenderListData")]
        public IActionResult GetESlipTenderListData(DropdownModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetESlipTenderListData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("saveESlipDetails")]
        public IActionResult saveESlipDetails(EslipModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.saveESlipDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #region Scrutiny view activity checklist

        [HttpPost, Route("GetCBOApplicationCheckList")]
        public IActionResult GetCBOApplicationCheckList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOApplicationCheckList(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetTurnoverfrombusinessList")]
        public IActionResult GetTurnoverfrombusinessList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetTurnoverfrombusinessList(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteTurnoverfrombusinessList")]
        public IActionResult DeleteTurnoverfrombusinessList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteTurnoverfrombusinessList(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCBOAgriculturalproducedetailsList")]
        public IActionResult GetCBOAgriculturalproducedetailsList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetCBOAgriculturalproducedetailsList(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteCBOAgriculturalproducedetailsList")]
        public IActionResult DeleteCBOAgriculturalproducedetailsList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.DeleteCBOAgriculturalproducedetailsList(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }



        [HttpPost, Route("InsertCBOApplicationCheckList")]
        public IActionResult InsertCBOApplicationCheckList(CBOApplicationCheckListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.AddUpdateCBOApplicationCheckList(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion
        [HttpPost, Route("GetESlipDataList")]
        public IActionResult GetESlipDataList(DropdownModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetESlipDataList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetEslipforView")]
        public IActionResult GetEslipforView(EslipModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetEslipforView(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetDownloadEslipforView1")]
        //public async Task<IActionResult> GetDownloadEslipforView(EslipModel obj)
        public async Task<IActionResult> GetDownloadEslipforView1(EslipModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = await _ICBOAPIList.GetDownloadEslipforView(obj);
                //if (resultList.IsSuccess && resultList.Data != null)
                //{
                //    return Ok(JsonConvert.SerializeObject(resultList));
                //}
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertProcurementStagesDetailsScrutityActivityLevel")]
        public IActionResult InsertProcurementStagesDetailsScrutityActivityLevel(ProcurementStagesModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertProcurementStagesDetailsScrutityActivityLevel(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetDownloadEslipforView")]
        //public async Task<IActionResult> GetDownloadEslipforView(EslipModel obj)
        public IActionResult GetDownloadEslipforView(EslipModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var filenameurlforprint = "test15";
            try
            {
                //var resultList = new Result<string>();
                //resultList = await _ICBOAPIList.GetDownloadEslipforView(obj);
                //if (resultList.IsSuccess && resultList.Data != null)
                //{
                //    return Ok(JsonConvert.SerializeObject(resultList));
                //}
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                //return Ok(JsonConvert.SerializeObject(resultList));

                var jString = JsonConvert.SerializeObject(obj);
                //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                var resultList = new Result<string>();
                var filenameurl = "";
                
                //string checkPath = "";
                //checkPath = Path.Combine(_hostingEnvironment.WebRootPath, "CBOAttachments");
                try
                {
                    filenameurlforprint = "testing15";
                    var param = new List<NpgsqlParameter>();
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Bigint, ParameterDirection.Input, obj.id));
                    param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
                    resultList = _resultListDI.SelectResult("cbo.fneslipmastercrud", param);
                    if (!string.IsNullOrEmpty(resultList.Data))
                    {
                        filenameurlforprint = "testing16";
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
                                         expensesdetails = dr.expensesdetails
                                     }).ToList();
                        var fd = JsonConvert.SerializeObject(query);
                        resultList.Data = fd;

                        // read parameters from the webpage
                        //string htmlString = "<html><head><style> .textcolor{color:yellow;}</style></head><body><p class='textcolor'>Hello World from selectpdf.com.</p></body></html>";
                        //string baseUrl = "";
                        filenameurlforprint = "test5";
                        //filenameurlforprint = _hostingEnvironment.WebRootPath;
                        //if (!Directory.Exists(checkPath))
                        //{
                        //    DirectoryInfo di = Directory.CreateDirectory(checkPath);
                        //}
                        filenameurlforprint = "test6";
                        //string baseUrl = Path.Combine(_hostingEnvironment.WebRootPath, "CBOAttachments");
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
                        htmlString.Append("<table class='table table-responsive table-bordered' style='margin-bottom:14%;'> ");
                        htmlString.Append("<thead>");
                        htmlString.Append("<tr><th colspan='10' class='text-center'>Bank Payment Requisition Form</th></tr>");
                        htmlString.Append("</thead>");
                        htmlString.Append("<tbody>");
                        htmlString.Append("<tr>");
                        htmlString.Append("<th colspan='1'>Name of the CBO</th>");
                        htmlString.Append("<td colspan='4'>" + query[0].cboname + "</td>");
                        htmlString.Append("<th colspan='2'>District</th>");
                        htmlString.Append("<td colspan='3'>" + query[0].districtname + "</td>");
                        htmlString.Append("</tr>");

                        htmlString.Append("<tr>");
                        htmlString.Append("<th colspan='1'>E-slip Generation</th>");
                        htmlString.Append("<td colspan='4'>" + query[0].workstartdate?.ToString("dd/MM/yyyy") + "</td>");
                        htmlString.Append("<th colspan='2'>Loan/ No Loan case</th>");
                        var isloancase = query[0].isloancase == true ? "Yes" : "No";
                        htmlString.Append("<td colspan='3'>" + isloancase + "</td>");
                        htmlString.Append("</tr>");

                        htmlString.Append("<tr>");
                        htmlString.Append("<th colspan='10' class='text-center title'>Loan taken from</th>");
                        htmlString.Append("</tr>");

                        htmlString.Append("<tr>");
                        htmlString.Append("<th colspan='1'>Name of the Bank</th>");
                        htmlString.Append("<td colspan='4'>" + query[0].bankname + "</td>");
                        htmlString.Append("<th colspan='2'>Name of the branch</th>");
                        htmlString.Append("<td colspan='3'>" + query[0].branchname + "</td>");
                        htmlString.Append("</tr>");

                        htmlString.Append("<tr>");
                        htmlString.Append("<th colspan='1'>Amount of loan taken</th>");
                        htmlString.Append("<td colspan='4'>" + query[0].loanamount + "</td>");
                        htmlString.Append("<th colspan='2'>Current Account No.</th>");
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
                        htmlString.Append("<th colspan='1'>Labour Insurance (optional)</th>");
                        htmlString.Append("<td colspan='4'>" + query[0].labourinsurance + "</td>");
                        htmlString.Append("<th colspan='2'>Retentions</th>");
                        htmlString.Append("<td colspan='3'>" + query[0].retentions + "</td>");
                        htmlString.Append("</tr>");

                        htmlString.Append("<tr>");
                        htmlString.Append("<th colspan='1'>Other (Please specify)</th>");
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

                        htmlString.Append("<span style='margin-top:10%;'><h5>Declaration</h5></span>");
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

                        string fileName = new Random().Next(100000, 1000000).ToString() + ".Pdf";
                        filenameurl = query[0].cbonumber + "_" + fileName + "";
                        filenameurlforprint = "test19";
                        filenameurlforprint = SaveFileInFolderEslip(htmlString.ToString(), filenameurlforprint, filenameurl, _hostingEnvironment.WebRootPath);

                        //string pdf_page_size = "1";
                        //PdfPageSize pageSize = (PdfPageSize)Enum.Parse(typeof(PdfPageSize), pdf_page_size, true);
                        ////string pdf_orientation = DdlPageOrientation.SelectedValue;
                        ////PdfPageOrientation pdfOrientation =
                        ////    (PdfPageOrientation)Enum.Parse(typeof(PdfPageOrientation),
                        ////    pdf_orientation, true);
                        //int webPageWidth = 1024;
                        //try
                        //{
                        //    webPageWidth = Convert.ToInt32(webPageWidth);
                        //}
                        //catch { }

                        //int webPageHeight = 0;
                        //try
                        //{
                        //    webPageHeight = Convert.ToInt32(webPageHeight);
                        //}
                        //catch { }

                        //// instantiate a html to pdf converter object
                        //HtmlToPdf converter = new HtmlToPdf();
                        //// set converter options
                        //converter.Options.PdfPageSize = pageSize;
                        ////converter.Options.PdfPageOrientation = pdfOrientation;
                        //converter.Options.WebPageWidth = webPageWidth;
                        //converter.Options.WebPageHeight = webPageHeight;
                        //// create a new pdf document converting an url
                        ////PdfDocument doc = converter.ConvertHtmlString(htmlString.ToString(), baseUrl);
                        //PdfDocument doc = converter.ConvertHtmlString(htmlString.ToString(), checkPath);
                        //// save pdf document
                        ////doc.Save(Response, false, "Sample.pdf");
                        ////doc.Save("Sample.pdf");
                        ////doc.Save(baseUrl + "/"+ query[0].cbonumber + "_" + DateTime.Now +".pdf");
                        //string fileName = new Random().Next(100000, 1000000).ToString() + ".Pdf";
                        //filenameurlforprint = query[0].cbonumber + "_" + fileName + "";
                        ////filenameurl = baseUrl + "/" + query[0].cbonumber + "_" + fileName + "";
                        //var destinationPath = Path.Combine(checkPath, filenameurlforprint);
                        ////filePath = Path.Combine(destinationPath, fileName);
                        ////doc.Save(filenameurl);
                        //await Task.Run(() => doc.Save(filenameurlforprint));
                        //// close pdf document
                        ////doc.Close();
                        //await Task.Run(() => doc.Close());
                    }
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    resultList.Message = ex.Message;
                }

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                //return BadRequest(new { message = ex.Message, isException = true });
            }
            return Ok(JsonConvert.SerializeObject(filenameurlforprint));
            //return filenameurlforprint;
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
        private string SaveFileInFolderEslip(string htmlString, string fileName,string Ofilename, string WebRootPath)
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

                //var destinationPath = Path.Combine(checkPath, fileName);
                //filePath = Path.Combine(checkPath, fileName);
                //System.IO.File.WriteAllBytes(destinationPath, file);

                string pdf_page_size = "1";
                PdfPageSize pageSize = (PdfPageSize)Enum.Parse(typeof(PdfPageSize), pdf_page_size, true);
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

                // instantiate a html to pdf converter object
                HtmlToPdf converter = new HtmlToPdf();
                // set converter options
                converter.Options.PdfPageSize = pageSize;   
                converter.Options.WebPageWidth = webPageWidth;
                converter.Options.WebPageHeight = webPageHeight;
                // create a new pdf document converting an url
                PdfDocument doc = converter.ConvertHtmlString(htmlString.ToString(), checkPath);
                // save pdf document
                //doc.Save(Response, false, "Sample.pdf");
                //doc.Save("Sample.pdf");
                //doc.Save(baseUrl + "/"+ query[0].cbonumber + "_" + DateTime.Now +".pdf");
                //string fileName = new Random().Next(100000, 1000000).ToString() + ".Pdf";
                //filenameurlforprint = query[0].cbonumber + "_" + fileName + "";
                filePath = Ofilename;
                //filenameurl = baseUrl + "/" + query[0].cbonumber + "_" + fileName + "";
                doc.Save(htmlString);
                //await Task.Run(() => doc.Save(filenameurlforprint));
                // close pdf document
                doc.Close();
                //await Task.Run(() => doc.Close());
            }
            return filePath;
        }
    }
}