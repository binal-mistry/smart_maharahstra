using ExcelDataReader;
using FinanceModule.Interface;
using FinanceModule.Models;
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
                var folderName = Path.Combine("Resources");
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
            HttpResponseMessage ResponseMessage = null;
            //  var httpRequest = HttpContext.Current.Request;
            DataSet dsexcelRecords = new DataSet();
            IExcelDataReader reader = null;
            //  HttpPostedFile Inputfile = null;
            Stream FileStream1 = null;
            var length = 0;
            #endregion

            try
            {
                DataTable csvdataTable = new DataTable();
                //var formCollection = await Request.ReadFormAsync();
                var formCollection = Request.Form;
                AuditPara auditpara = JsonConvert.DeserializeObject<AuditPara>(formCollection["attachment"]);
                var file = formCollection.Files.First();
                var folderName = Path.Combine("Resources\\AuditParaUpload");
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
                        var filepath1 = @"D:\Projects\Smart_Maharashtra\BulkUpload1.xlsx";
                        var Inputfile = formCollection.Files[0];

                        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                        FileStream FileStream = System.IO.File.Open(fullPath, FileMode.Open, FileAccess.Read);
                        //using var fileStream = Inputfile.OpenReadStream();
                        //FileStream1 = FileStream.OpenReadStream();
                        //byte[] bytes = new byte[length];
                        if (Inputfile != null && FileStream != null)
                        {
                            if (Inputfile.FileName.EndsWith(".xls"))
                                reader = ExcelReaderFactory.CreateBinaryReader(FileStream);
                            else if (Inputfile.FileName.EndsWith(".xlsx"))
                                reader = ExcelReaderFactory.CreateOpenXmlReader(FileStream);
                            //  fileStream.Read(bytes, 0, (int)file.Length);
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
                                dtAuditParaRecords.Rows.Remove(row);
                                DataRow row1 = dtAuditParaRecords.Rows[0];
                                dtAuditParaRecords.Rows.Remove(row);
                                int cntr = 0;
                                for (var i = 1; i < dtAuditParaRecords.Rows.Count; i++)
                                {
                                    try
                                    {
                                        var param = new List<NpgsqlParameter>();
                                        List<string> errors = new List<string>();
                                        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                                        param.Add(_baseRepository.PrepareCommand("@p_accountingcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, auditpara.AccountingCenterId));
                                        param.Add(_baseRepository.PrepareCommand("@p_randomno", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, auditpara.randomtempno));
                                        param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                                        param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, auditpara.UserId));

                                        //  if (!(dtAuditParaRecords.Rows[0].ItemArray[1] is DBNull) && dtAuditParaRecords.Rows[0].ItemArray[1] != null)
                                        if (dtAuditParaRecords.Rows[0].ItemArray[1] == null)
                                        {
                                            cntr += 1;
                                            errors.Add("Enter Valid Audit Reference No");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[0].ItemArray[1]));
                                        }

                                        if (dtAuditParaRecords.Rows[i].ItemArray[0].GetType() != typeof(string))
                                        {
                                            cntr += 1;
                                            errors.Add("Enter Valid Bill No");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_billno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[0]));
                                        }

                                        param.Add(_baseRepository.PrepareCommand("@p_billdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[1]));

                                        if (dtAuditParaRecords.Rows[i].ItemArray[2].GetType() != typeof(string))
                                        {
                                            cntr += 1;
                                            errors.Add("Enter Valid Audit PFMS No");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_pfmsno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[2]));
                                        }   

                                        if (dtAuditParaRecords.Rows[i].ItemArray[3] == null)
                                        {
                                            cntr += 1;
                                            errors.Add("Para No is Mendatory");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[3]));
                                        }

                                        if (dtAuditParaRecords.Rows[i].ItemArray[4] == null)
                                        {
                                            cntr += 1;
                                            errors.Add("Audit Category is Mendatory");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_auditcategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[4]));
                                        }

                                        if (dtAuditParaRecords.Rows[i].ItemArray[5] == null)
                                        {
                                            cntr += 1;
                                            errors.Add("Audit Section is Mendatory");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_auditsection", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[5]));
                                        }

                                        if (dtAuditParaRecords.Rows[i].ItemArray[6] == null)
                                        {
                                            cntr += 1;
                                            errors.Add("Audit Title is Mendatory");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_auditparatitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[6]));
                                        }

                                        if (dtAuditParaRecords.Rows[i].ItemArray[7] == null)
                                        {
                                            cntr += 1;
                                            errors.Add("Audit Description is Mendatory");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_auditdescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[7]));
                                        }

                                        if (dtAuditParaRecords.Rows[i].ItemArray[8] == null)
                                        {
                                            cntr += 1;
                                            errors.Add("Severity is Mendatory");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_severity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[8]));
                                        }

                                        if (dtAuditParaRecords.Rows[i].ItemArray[9] == null || dtAuditParaRecords.Rows[i].ItemArray[9].GetType() != typeof(Double))
                                        {
                                            cntr += 1;
                                            errors.Add("Para Amount is Mendatory");
                                        }
                                        else
                                        {
                                            param.Add(_baseRepository.PrepareCommand("@p_paraamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, dtAuditParaRecords.Rows[i].ItemArray[9]));
                                        }                                                                                

                                        var output = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
                                        // return null;
                                        //if(output.Data.Rows[0][0].ToString() == "1") 
                                        //{
                                        //    message = "Audit Para Uploaded Successfully";
                                        //    return Created("", UtilityHelper.SerializeObject(message));
                                        //}
                                        //else
                                        //{
                                        //    message = "Something Went Wrong!, The Excel file uploaded has failed.";
                                        //    return BadRequest(JsonConvert.SerializeObject(message));                                            
                                        //}                                        
                                    }
                                    catch (Exception ex)
                                    {
                                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                                        return BadRequest(new { message = ex.Message });
                                    }
                                }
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
                // return BadRequest(new { message = ex.Message });
                return null;
            }
        }
        #endregion

    }
}
