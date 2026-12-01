using ExcelDataReader;
using FinanceModule.Interface;
using FinanceModule.Models;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace FinanceModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditModuleController : ControllerBase
    {
        //Created by DeepPatel on 15-03-2023
        private readonly INpgRepository _baseRepository;
        private readonly IAuditModule _IAuditModule;
        private readonly IBaseRepository baseRepository = new BaseRepository();
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IResultListDI _resultListDI;
        string page = "AuditModuleController";

        public AuditModuleController(ICustomLogger customLogger, IAuditModule auditModule, IHostingEnvironment environment, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IAuditModule = auditModule;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }
        #region Audit Office Master
        [HttpPost, Route("AddAuditOfficeMasterData")]
        public IActionResult AddAuditOfficeMasterData(AuditOfficeMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.AddAuditOfficeMasterData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Audit office saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Audit office already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Audit office already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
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

        [HttpPost, Route("GetAuditOfficeMasterData")]
        public IActionResult GetAuditOfficeMasterData(AuditOfficeMaster auditOfficeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(auditOfficeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditOfficeMasterData(auditOfficeMasterModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("UpdateAuditOfficeMasterData")]
        public IActionResult UpdateAuditOfficeMasterData(AuditOfficeMaster auditOfficeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(auditOfficeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.UpdateAuditOfficeMasterData(auditOfficeMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Audit office updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Audit office already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Audit office already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Banner";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteAuditOfficeMasterData")]
        public IActionResult DeleteAuditOfficeMasterData(AuditOfficeMaster auditOfficeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(auditOfficeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.DeleteAuditOfficeMasterData(auditOfficeMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Audit office deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Shift";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Banner";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Banner";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Office Master
        [HttpPost, Route("AddOfficeMasterData")]
        public IActionResult AddOfficeMasterData(OfficeMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.AddOfficeMasterData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Office saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Office already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Office already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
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

        [HttpPost, Route("GetOfficeMasterData")]
        public IActionResult GetOfficeMasterData(OfficeMaster officeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(officeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetOfficeMasterData(officeMasterModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("UpdateOfficeMasterData")]
        public IActionResult UpdateOfficeMasterData(OfficeMaster officeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(officeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.UpdateOfficeMasterData(officeMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Office updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Office already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Office already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Banner";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteOfficeMasterData")]
        public IActionResult DeleteOfficeMasterData(OfficeMaster officeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(officeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.DeleteOfficeMasterData(officeMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Office deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Shift";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Banner";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Banner";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Account Center Master
        [HttpPost, Route("GetAccountCenterMasterData")]
        public IActionResult GetAccountCenterMasterData(AccountCenterMaster accountCenterMasterModel)
        {
            var jString = JsonConvert.SerializeObject(accountCenterMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAccountCenterMasterData(accountCenterMasterModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddAccountCenterMasterData")]
        public IActionResult AddAccountCenterMasterData(AccountCenterMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.AddAccountCenterMasterData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Account Center saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Account Center already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Account Center already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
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

        [HttpPost, Route("UpdateAccountCenterMasterData")]
        public IActionResult UpdateAccountCenterMasterData(AccountCenterMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.UpdateAccountCenterMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Account Center updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Account Center already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Account Center already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Banner";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteAccountCenterMasterData")]
        public IActionResult DeleteAccountCenterMasterData(AccountCenterMaster officeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(officeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.DeleteAccountCenterMasterData(officeMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Account center deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Shift";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Banner";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Banner";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion


        #region Office Section Master
        [HttpPost, Route("GetOfficeSectionMasterData")]
        public IActionResult GetOfficeSectionMasterData(OfficeSectionMaster officesectionMasterModel)
        {
            var jString = JsonConvert.SerializeObject(officesectionMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetOfficeSectionMasterData(officesectionMasterModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddOfficeSectionMasterData")]
        public IActionResult AddOfficeSectionMasterData(OfficeSectionMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.AddOfficeSectionMasterData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Office section saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Role and Section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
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

        [HttpPost, Route("UpdateOfficeSectionMasterData")]
        public IActionResult UpdateOfficeSectionMasterData(OfficeSectionMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.UpdateOfficeSectionMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Office section updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Role and Section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Banner";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteOfficeSectionMasterData")]
        public IActionResult DeleteOfficeSectionMasterData(OfficeSectionMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.DeleteOfficeSectionMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Office section deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Shift";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Banner";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Banner";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion


        #region Audit Schedule
        [HttpPost, Route("GetAuditScheduleData")]
        public IActionResult GetAuditScheduleData(AuditSchedule obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditScheduleData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("InsertAuditScheduleData")]
        public IActionResult InsertAuditScheduleData(AuditSchedule obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.InsertAuditScheduleData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Audit schedule saved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Audit schedule already exists for same quater";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Audit schedule already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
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

        [HttpPost, Route("UpdateAuditScheduleData")]
        public IActionResult UpdateAuditScheduleData(AuditSchedule obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.UpdateAuditScheduleData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Audit schedule updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Audit schedule already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Audit schedule already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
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

        [HttpGet, Route("GetAuditorType")]
        public IActionResult GetAuditorType(string userid)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userid));
                var resultList = ResultList.SelectResult("masterms.fnauditschedule", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Audit Para
        [HttpPost, Route("GetAuditParaData")]
        public IActionResult GetAuditParaData(AuditSchedule obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditParaData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet, Route("DownloadAuditParaTemplate")]
        public async Task<IActionResult> DownloadAuditParaTemplate([FromQuery] string file)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/AuditParaUpload");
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

        [HttpPost]
        [Route("UploadAuditParaData")]
        public async Task<IActionResult> UploadAuditParaData()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            #region Variable Declaration
            string message = "";
            DataSet dsexcelRecords = new DataSet();
            IExcelDataReader reader = null;
            #endregion

            try
            {
                DataTable csvdataTable = new DataTable();
                //var formCollection = await Request.ReadFormAsync();
                var formCollection = Request.Form;
                AuditPara auditpara = JsonConvert.DeserializeObject<AuditPara>(formCollection["attachment"]);
                var file = formCollection.Files.First();
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/AuditParaUpload");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                #region Get File Size
                //long fileSizeInBytes = file.Length;
                // Convert the bytes to Kilobytes (1 KB = 1024 Bytes)
                //long fileSizeInKB = fileSizeInBytes / 1024;
                //string fileSizeInKB_New = string.Concat(fileSizeInKB + " " + "KB");

                // Convert the KB to MegaBytes (1 MB = 1024 KBytes)
                //long fileSizeInMB = fileSizeInKB / 1024;
                //string fileSizeInMB_New = string.Concat(fileSizeInMB + " " + "MB");
                #endregion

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
                                message = "The file format is not supported.";

                            dsexcelRecords = reader.AsDataSet();
                            reader.Close();

                            if (dsexcelRecords != null && dsexcelRecords.Tables.Count > 0)
                            {
                                DataTable dtAuditParaRecords = dsexcelRecords.Tables[0];
                                DataRow row = dtAuditParaRecords.Rows[0];
                                DataRow row1 = dtAuditParaRecords.Rows[2];
                                dtAuditParaRecords.Rows.Remove(row);
                                dtAuditParaRecords.Rows.Remove(row1);
                          
                                for (var i = 1; i < dtAuditParaRecords.Rows.Count; i++)
                                {
                                    try
                                    {
                                        var isEmpty = dtAuditParaRecords.Rows[i].ItemArray.All(c => c is DBNull);
                                        if(!isEmpty)
                                        {
                                            int cntr = 0;
                                            List<string> errors = new List<string>();
                                            string concat = null;
                                            var param = new List<NpgsqlParameter>();

                                            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                                            param.Add(_baseRepository.PrepareCommand("@p_accountingcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, auditpara.AccountingCenterId));
                                            param.Add(_baseRepository.PrepareCommand("@p_randomno", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, auditpara.randomtempno));
                                            param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                                            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, auditpara.UserId));
                                            param.Add(_baseRepository.PrepareCommand("@p_quaterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(auditpara.auditquarter)));

                                            //if(fileSizeInMB < 1)
                                            //{
                                            //    param.Add(_baseRepository.PrepareCommand("@p_filesize", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileSizeInKB_New));
                                            //}
                                            //else
                                            //{
                                            //    param.Add(_baseRepository.PrepareCommand("@p_filesize", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileSizeInMB_New));
                                            //}

                                            //  if (!(dtAuditParaRecords.Rows[0].ItemArray[1] is DBNull) && dtAuditParaRecords.Rows[0].ItemArray[1] != null)
                                            if (dtAuditParaRecords.Rows[0].ItemArray[1].ToString().Length == 0)
                                            {
                                                cntr += 1;
                                                errors.Add("Enter Valid Audit Reference No");
                                                concat = string.Join(",", errors);
                                            }
                                            else
                                            {
                                                param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[0].ItemArray[1].ToString().Trim()));
                                            }

                                            //if (dtAuditParaRecords.Rows[i].ItemArray[0].ToString().GetType() != typeof(string))
                                            //{
                                            //    cntr += 1;
                                            //    errors.Add("Enter Valid Bill No");
                                            //    concat = string.Join(",", errors);
                                            //}
                                            //else
                                            //{
                                            param.Add(_baseRepository.PrepareCommand("@p_billno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[0].ToString()));
                                            //}

                                            if (dtAuditParaRecords.Rows[i].ItemArray[1] == null || dtAuditParaRecords.Rows[i].ItemArray[1] == DBNull.Value && 
                                              !(dtAuditParaRecords.Rows[i].ItemArray[1] is DateTime
                                                || dtAuditParaRecords.Rows[i].ItemArray[1] is double
                                               )) // dtAuditParaRecords.Rows[i].ItemArray[1].ToString().Length != 0 && dtAuditParaRecords.Rows[i].ItemArray[1].GetType() != typeof(DateTime
                                            {
                                                cntr += 1;
                                                errors.Add("Enter Valid Bill Date");
                                                concat = string.Join(",", errors);
                                                param.Add(_baseRepository.PrepareCommand("@p_billdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[1]));
                                            }
                                            else
                                            {
                                                if(dtAuditParaRecords.Rows[i].ItemArray[1].ToString() != "")
                                                    param.Add(_baseRepository.PrepareCommand("@p_billdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Parse(dtAuditParaRecords.Rows[i].ItemArray[1].ToString()).ToString("yyyy-MM-dd hh:mm:ss")));
                                            }

                                            //if (dtAuditParaRecords.Rows[i].ItemArray[2].ToString().GetType() != typeof(string))
                                            //{
                                            //    cntr += 1;
                                            //    errors.Add("Enter Valid Audit PFMS No");
                                            //    concat = string.Join(",", errors);
                                            //}
                                            //else
                                            //{
                                            param.Add(_baseRepository.PrepareCommand("@p_pfmsno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[2].ToString()));
                                            //}

                                            if (dtAuditParaRecords.Rows[i].ItemArray[3].ToString().Length == 0)
                                            {
                                                cntr += 1;
                                                errors.Add("Para No is Mendatory");
                                                concat = string.Join(",", errors);
                                            }
                                            else
                                            {
                                                param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[3]));
                                            }

                                            if (dtAuditParaRecords.Rows[i].ItemArray[4].ToString().Length == 0)
                                            {
                                                cntr += 1;
                                                errors.Add("Audit Category is Mendatory");
                                                concat = string.Join(",", errors);
                                            }
                                            else
                                            {
                                                param.Add(_baseRepository.PrepareCommand("@p_auditcategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[4]));
                                            }

                                            if (dtAuditParaRecords.Rows[i].ItemArray[5].ToString().Length == 0)
                                            {
                                                cntr += 1;
                                                errors.Add("Audit Section is Mendatory");
                                                concat = string.Join(",", errors);
                                            }
                                            else
                                            {
                                                param.Add(_baseRepository.PrepareCommand("@p_auditsection", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[5].ToString().Replace(" ", "")));
                                            }

                                            if (dtAuditParaRecords.Rows[i].ItemArray[6].ToString().Length == 0)
                                            {
                                                cntr += 1;
                                                errors.Add("Audit Title is Mendatory");
                                                concat = string.Join(",", errors);
                                            }
                                            else
                                            {
                                                param.Add(_baseRepository.PrepareCommand("@p_auditparatitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[6]));
                                            }

                                            if (dtAuditParaRecords.Rows[i].ItemArray[7].ToString().Length == 0)
                                            {
                                                cntr += 1;
                                                errors.Add("Audit Description is Mendatory");
                                                concat = string.Join(",", errors);
                                            }
                                            else
                                            {
                                                param.Add(_baseRepository.PrepareCommand("@p_auditdescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[7]));
                                            }

                                            //if (dtAuditParaRecords.Rows[i].ItemArray[8].ToString().Length == 0)
                                            //{
                                            //    cntr += 1;
                                            //    errors.Add("Severity is Mendatory");
                                            //    concat = string.Join(",", errors);
                                            //}
                                            //else
                                            //{
                                            param.Add(_baseRepository.PrepareCommand("@p_severity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[8]));
                                            //}

                                            //if (dtAuditParaRecords.Rows[i].ItemArray[9].ToString().Length == 0)
                                            //{
                                            //    cntr += 1;
                                            //    errors.Add("Para Amount is Mendatory");
                                            //    concat = string.Join(",", errors);
                                            //}
                                            if (dtAuditParaRecords.Rows[i].ItemArray[9].ToString().Length != 0 && dtAuditParaRecords.Rows[i].ItemArray[9].GetType() != typeof(Double))
                                            {
                                                cntr += 1;
                                                errors.Add("Enter Valid Para Amount");
                                                concat = string.Join(",", errors);
                                                //param.Add(_baseRepository.PrepareCommand("@p_paraamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[9]));
                                            }
                                            else
                                            {                                              
                                                param.Add(_baseRepository.PrepareCommand("@p_paraamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[9]));
                                            }

                                            if (cntr == 0)
                                            {
                                                var status = "success";
                                                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, status));
                                            }
                                            else
                                            {
                                                var status1 = "fail";
                                                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, status1));
                                            }

                                            if (errors.Count != 0)
                                            {
                                                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, concat));
                                            }

                                            var output = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);

                                            if (output.Data.Rows.Count > 0 && output.Data.Rows[0][0].ToString() == "1")
                                            {
                                                message = "Audit Para Uploaded Successfully";
                                                //return Created("", UtilityHelper.SerializeObject(message));
                                            }
                                            else
                                            {
                                                    message = "Something Went Wrong!, The Excel file uploaded has failed.";
                                                //return BadRequest(JsonConvert.SerializeObject(message));
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                                        //return BadRequest(new { message = ex.Message });
                                    }
                                }
                                message = "Success";
                                return Ok(JsonConvert.SerializeObject(message));
                            }
                            else
                                message = "Selected file is empty.";
                            return Ok(JsonConvert.SerializeObject(message));
                        }
                        else
                            message = "Invalid File.";
                        return BadRequest(JsonConvert.SerializeObject(message));
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //return BadRequest(new { message = ex.Message });
                return null;
            }
        }

        [HttpPost, Route("GetAuditParaTempData")]
        public IActionResult GetAuditParaTempData(AuditParaTemp obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditParaTempData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("ProcessAuditParaData")]
        public IActionResult ProcessAuditParaData(AuditParaTemp obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.ProcessAuditParaData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Data Processed Successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Data already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Data already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("GetUploadFailedData")]
        public IActionResult GetUploadFailedData(AuditParaTemp obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetUploadFailedData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddReassignData")]
        public IActionResult AddReassignData(AuditParaReassign obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.AddReassignData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Reassigned successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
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

        [HttpPost, Route("AddComplianceDataAuditee")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
        public async Task<IActionResult> AddComplianceDataAuditee()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                IFormFile file = null;
                var fileName = "";
                var formCollection = await Request.ReadFormAsync();
                AuditParaCompliance obj = JsonConvert.DeserializeObject<AuditParaCompliance>(formCollection["attachment"]);
                if (formCollection.Files.Count > 0)
                {
                    file = formCollection.Files.First();
                }
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ComplianceUpload");
                var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (file != null && file.Length > 0)
                {
                    fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                    var fullPath = Path.Combine(originalDirectory, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                }
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
                param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
                param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
                param.Add(_baseRepository.PrepareCommand("@p_complianceamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.complianceamount));
                param.Add(_baseRepository.PrepareCommand("@p_complianceremarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.complianceremarks));
                param.Add(_baseRepository.PrepareCommand("@p_compliancedocument", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                param.Add(_baseRepository.PrepareCommand("@p_auditstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditstatus));
                param.Add(_baseRepository.PrepareCommand("@p_complianceraisedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Compliance Added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "compliance data");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("AddComplianceDataNOD")]
        public async Task<IActionResult> AddComplianceDataNOD()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                IFormFile file = null;
                var fileName = "";
                var formCollection = await Request.ReadFormAsync();
                AuditParaCompliance obj = JsonConvert.DeserializeObject<AuditParaCompliance>(formCollection["attachment"]);
                if (formCollection.Files.Count > 0)
                {
                    file = formCollection.Files.First();
                }
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ComplianceUpload");
                var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (file != null && file.Length > 0)
                {
                    fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                    var fullPath = Path.Combine(originalDirectory, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                }
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 15));
                param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
                param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
                param.Add(_baseRepository.PrepareCommand("@p_complianceactionbynod", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.complianceactionnod));
                param.Add(_baseRepository.PrepareCommand("@p_complianceremarksnod", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.complianceremarksnod));
                param.Add(_baseRepository.PrepareCommand("@p_compliancedocnod", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                param.Add(_baseRepository.PrepareCommand("@p_auditstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditstatus));
                param.Add(_baseRepository.PrepareCommand("@p_complianceactionby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Compliance Added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "compliance data");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("AddComplianceDataAuditor")]
        public async Task<IActionResult> AddComplianceDataAuditor()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                IFormFile file = null;
                var fileName = "";
                var formCollection = await Request.ReadFormAsync();
                AuditParaCompliance obj = JsonConvert.DeserializeObject<AuditParaCompliance>(formCollection["attachment"]);
                if (formCollection.Files.Count > 0)
                {
                    file = formCollection.Files.First();
                }
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ComplianceUpload");
                var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (file != null && file.Length > 0)
                {
                    fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                    var fullPath = Path.Combine(originalDirectory, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                }

                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));
                param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
                param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
                param.Add(_baseRepository.PrepareCommand("@p_auditoraction", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditoraction));
                param.Add(_baseRepository.PrepareCommand("@p_compliancedetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.compliancedetails));
                param.Add(_baseRepository.PrepareCommand("@p_compliancedocauditor", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                param.Add(_baseRepository.PrepareCommand("@p_complianceansweredby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_auditdescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditdescription));
                var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Compliance Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Office section already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));


            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "compliance data");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet]
        [Route("DownloadComplianceFile")]
        public async Task<IActionResult> DownloadComplianceFile([FromQuery] string file)
        {
            var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ComplianceUpload");
            var OriginalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);
            var filePath = Path.Combine(OriginalDirectory, file);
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

        [HttpPost, Route("AddClarificationDataAuditee")]
        public async Task<IActionResult> AddClarificationDataAuditee()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                IFormFile file = null;
                var fileName = "";
                var formCollection = await Request.ReadFormAsync();
                AuditParaClarification obj = JsonConvert.DeserializeObject<AuditParaClarification>(formCollection["attachment"]);
                if (formCollection.Files.Count > 0)
                {
                    file = formCollection.Files.First();
                }
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ClarificationUpload");
                var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (file != null && file.Length > 0)
                {
                    fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                    var fullPath = Path.Combine(originalDirectory, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                }
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
                param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
                param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
                //    param.Add(_baseRepository.PrepareCommand("@p_clarificationamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.clarificationamount));
                param.Add(_baseRepository.PrepareCommand("@p_clarificationreason", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.clarificationreason));
                param.Add(_baseRepository.PrepareCommand("@p_clarificationdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.clarificationdetails));
                param.Add(_baseRepository.PrepareCommand("@p_clarificationdocauditee", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                param.Add(_baseRepository.PrepareCommand("@p_auditstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditstatus));
                param.Add(_baseRepository.PrepareCommand("@p_clarificationraisedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Clarification Raised and Send to Nodel Officer Successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Clarification already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Clarification already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "compliance data");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("AddClarificationDataNOD")]
        public async Task<IActionResult> AddClarificationDataNOD()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                IFormFile file = null;
                var fileName = "";
                var formCollection = await Request.ReadFormAsync();
                AuditParaClarification obj = JsonConvert.DeserializeObject<AuditParaClarification>(formCollection["attachment"]);
                if (formCollection.Files.Count > 0)
                {
                    file = formCollection.Files.First();
                }
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ClarificationUpload");
                var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (file != null && file.Length > 0)
                {
                    fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                    var fullPath = Path.Combine(originalDirectory, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                }
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));
                param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
                param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
                param.Add(_baseRepository.PrepareCommand("@p_clarificationnodaction", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.clarificationnodaction));
                param.Add(_baseRepository.PrepareCommand("@p_clarificationnodremarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.clarificationnodremarks));
                param.Add(_baseRepository.PrepareCommand("@p_clarificationdocnod", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                param.Add(_baseRepository.PrepareCommand("@p_auditstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditstatus));
                param.Add(_baseRepository.PrepareCommand("@p_clarificationactionby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Clarification Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Clarification already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Clarification already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "compliance data");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet]
        [Route("DownloadClarificationFile")]
        public async Task<IActionResult> DownloadClarificationFile([FromQuery] string file)
        {
            var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ClarificationUpload");
            var OriginalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);
            var filePath = Path.Combine(OriginalDirectory, file);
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

        [HttpPost, Route("AddClarificationDataAuditor")]
        public async Task<IActionResult> AddClarificationDataAuditor()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                IFormFile file = null;
                var fileName = "";
                var formCollection = await Request.ReadFormAsync();
                AuditParaClarification obj = JsonConvert.DeserializeObject<AuditParaClarification>(formCollection["attachment"]);
                if (obj.clarificationcount == null || obj.clarificationcount == 0)   //First Clarification
                {
                    if (formCollection.Files.Count > 0)
                    {
                        file = formCollection.Files.First();
                    }
                    var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ClarificationUpload");
                    var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    if (file != null && file.Length > 0)
                    {
                        fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                        var fullPath = Path.Combine(originalDirectory, fileName);
                        var dbPath = Path.Combine(folderName, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }
                    var param = new List<NpgsqlParameter>();
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 10));
                    param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
                    param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
                    param.Add(_baseRepository.PrepareCommand("@p_clarification1auditor", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.clarification1auditor));
                    param.Add(_baseRepository.PrepareCommand("@p_clarificationdoc1auditor", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                    param.Add(_baseRepository.PrepareCommand("@p_clarificationansweredby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        //return Ok(JsonConvert.SerializeObject(resultList));
                        if (resultList.Data.Rows[0][0].ToString() == "1")
                        {
                            resultList.Message = "Clarification Updated successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "2")
                        {
                            resultList.Message = "Clarification already exists";
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "3")
                        {
                            resultList.Message = "Clarification already exists";
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while updating Banner";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    return BadRequest(JsonConvert.SerializeObject(resultList));

                }
                else if (obj.clarificationcount == 1)  //Second Clarification
                {
                    if (formCollection.Files.Count > 0)
                    {
                        file = formCollection.Files.First();
                    }
                    var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ClarificationUpload");
                    var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    if (file != null && file.Length > 0)
                    {
                        fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                        var fullPath = Path.Combine(originalDirectory, fileName);
                        var dbPath = Path.Combine(folderName, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }
                    var param = new List<NpgsqlParameter>();
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 10));
                    param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
                    param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
                    param.Add(_baseRepository.PrepareCommand("@p_clarification2auditor", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.clarification2auditor));
                    param.Add(_baseRepository.PrepareCommand("@p_clarificationdoc2auditor", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                    param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        //return Ok(JsonConvert.SerializeObject(resultList));
                        if (resultList.Data.Rows[0][0].ToString() == "1")
                        {
                            resultList.Message = "Clarification Updated successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "2")
                        {
                            resultList.Message = "Clarification already exists";
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "3")
                        {
                            resultList.Message = "Clarification already exists";
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while updating Banner";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    return BadRequest(JsonConvert.SerializeObject(resultList));

                }
                else  //Third Clarification
                {
                    if (formCollection.Files.Count > 0)
                    {
                        file = formCollection.Files.First();
                    }
                    var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ClarificationUpload");
                    var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    if (file != null && file.Length > 0)
                    {
                        fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                        var fullPath = Path.Combine(originalDirectory, fileName);
                        var dbPath = Path.Combine(folderName, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }
                    var param = new List<NpgsqlParameter>();
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 10));
                    param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
                    param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
                    param.Add(_baseRepository.PrepareCommand("@p_clarification3auditor", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.clarification3auditor));
                    param.Add(_baseRepository.PrepareCommand("@p_clarificationdoc3auditor", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                    param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        //return Ok(JsonConvert.SerializeObject(resultList));
                        if (resultList.Data.Rows[0][0].ToString() == "1")
                        {
                            resultList.Message = "Clarification Updated successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "2")
                        {
                            resultList.Message = "Clarification already exists";
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "3")
                        {
                            resultList.Message = "Clarification already exists";
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while updating Banner";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                return Ok();
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "compliance data");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetClarificationDetailsData")]
        public IActionResult GetClarificationDetailsData(AuditParaClarificationData obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetClarificationDetailsData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("UpdateAuditParaLock")]
        public IActionResult UpdateAuditParaLock(AuditPara obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.UpdateAuditParaLock(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Audit Para updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Audit Para already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Audit Para already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Banner";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetNodClarificationData")]
        public IActionResult GetNodClarificationData(AuditParaClarificationNODData obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetNodClarificationData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("GetNodComplianceData")]
        public IActionResult GetNodComplianceData(AuditParaClarificationNODData obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetNodComplianceData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("GetViewComplianceData")]
        public IActionResult GetViewComplianceData(AuditParaCompliance obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetViewComplianceData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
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

        #region Auditor Authorization
        [HttpPost, Route("GetAuditorAuthorizationData")]
        public IActionResult GetAuditorAuthorizationData(AuditAuthorization obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditorAuthorizationData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("UpdateAuditorAuthorization")]
        public IActionResult UpdateAuditorAuthorization(AuditAuthorization obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.UpdateAuditorAuthorization(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Auditor Aprroved successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Auditor already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Auditor already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Banner";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Compliance Certificate
        [HttpPost, Route("SaveComplianceCertificateData")]
        public async Task<IActionResult> SaveComplianceCertificateData()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var formCollection = await Request.ReadFormAsync();
                ComplianceCertificate obj = JsonConvert.DeserializeObject<ComplianceCertificate>(formCollection["attachment"]);
                var file = formCollection.Files.First();
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ComplianceCertificate");
                var originalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                    var fullPath = Path.Combine(originalDirectory, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    var param = new List<NpgsqlParameter>();
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.audityear));
                    param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
                    param.Add(_baseRepository.PrepareCommand("@p_compliancecertificate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                    param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    var resultList = _resultListDI.InsertUpdateResult("masterms.fncompliancecertificatecrud", param);
                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        //return Ok(JsonConvert.SerializeObject(resultList));
                        if (resultList.Data.Rows[0][0].ToString() == "1")
                        {
                            resultList.Message = "Compliance Certificate Uploaded successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "2")
                        {
                            resultList.Message = "Compliance Certificate already exists";
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "3")
                        {
                            resultList.Message = "Compliance Certificate already exists";
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while updating Banner";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                return null;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "compliance data");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetComplianceCertificateData")]
        public IActionResult GetComplianceCertificateData(ComplianceCertificate obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetComplianceCertificateData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("DeleteComplianceCertificateData")]
        public IActionResult DeleteComplianceCertificateData(ComplianceCertificate obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.DeleteComplianceCertificateData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Compliance Certificate deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Certificate";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Certificate";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Certificate";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Certificate";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet]
        [Route("DownloadComplianceCertificate")]
        public async Task<IActionResult> DownloadComplianceCertificate([FromQuery] string file)
        {
            var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "AuditAttachments/ComplianceCertificate");
            var OriginalDirectory = Path.Combine(Directory.GetCurrentDirectory(), folderName);
            var filePath = Path.Combine(OriginalDirectory, file);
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
        #endregion


        #region View Audit Schedule
        [HttpPost, Route("GetViewAuditCount")]
        public IActionResult GetViewAuditCount(CommonAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetViewAuditCount(obj);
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

        [HttpGet, Route("GetAuditSectionList")]
        public IActionResult GetAuditSectionList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _IAuditModule.GetAuditSectionList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetAuditActivityRoadmapData")]
        public IActionResult GetAuditActivityRoadmapData(AuditActivityRoadmap obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditActivityRoadmapData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        #region Audit Report
        [HttpPost, Route("GetComplianceWiseAuditReport")]
        public IActionResult GetComplianceWiseAuditReport(AuditReport obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetComplianceWiseAuditReport(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("GetAuditParaDetailCenterWise")]
        public IActionResult GetAuditParaDetailCenterWise(AuditReport obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditParaDetailCenterWise(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("GetSectionWiseAuditReportData")]
        public IActionResult GetSectionWiseAuditReportData(AuditReport obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetSectionWiseAuditReportData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("GetAuditParaDetailSectionWise")]
        public IActionResult GetAuditParaDetailSectionWise(AuditReport obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditParaDetailSectionWise(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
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

        [HttpPost, Route("GetCommonDashboardData")]
        public IActionResult GetCommonDashboardData(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetCommonDashboardData(obj);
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

        [HttpPost, Route("GetBoxDetails")]
        public IActionResult GetBoxDetails(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetBoxDetails(obj);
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

        [HttpPost, Route("GetAuditAccountCenterListForPIU")]
        public IActionResult GetAuditAccountCenterListForPIU(CommonAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditAccountCenterListForPIU(obj);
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

        [HttpGet, Route("GetPIUsList")]
        public IActionResult GetPIUsList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _IAuditModule.GetPIUsList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #region Audit Dashboard - PCMU

        [HttpPost, Route("GetAuditeeSectionCount")]
        public IActionResult GetAuditeeSectionCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditeeSectionCount(obj);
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

        [HttpPost, Route("GetAuditCategoryCount")]
        public IActionResult GetAuditCategoryCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditCategoryCount(obj);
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

        [HttpPost, Route("GetMaxAuditParaCount")]
        public IActionResult GetMaxAuditParaCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetMaxAuditParaCount(obj);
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

        [HttpPost, Route("GetAuditAmtVSCompliedAmt")]
        public IActionResult GetAuditAmtVSCompliedAmt(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditAmtVSCompliedAmt(obj);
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

        [HttpPost, Route("GetAuditParavsCompliance")]
        public IActionResult GetAuditParavsCompliance(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditParavsCompliance(obj);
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

        [HttpPost, Route("GetAuditParaCount")]
        public IActionResult GetAuditParaCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditParaCount(obj);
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
        
        [HttpPost, Route("DeleteAuditPara")]
        public IActionResult DeleteAuditPara(AuditPara obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.DeleteAuditPara(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        

        [HttpPost, Route("GetAuditQuaterList")]
        public IActionResult GetAuditQuaterList(AuditPara obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _IAuditModule.GetAuditQuaterList(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        
       [HttpPost, Route("TrashAuditPara")]
       public IActionResult TrashAuditPara(AuditPara obj)
       {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.TrashAuditPara(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet, Route("GetAuditorUserDetail")]
        public IActionResult GetAuditorUserDetail()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditModule.GetAuditorUserDetail();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
