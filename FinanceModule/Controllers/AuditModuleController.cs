using FinanceModule.Interface;
using FinanceModule.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditModuleController : ControllerBase
    {
        //Created by DeepPatel on 15-03-2023
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IAuditModule _IAuditModule;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "AuditModuleController";

        public AuditModuleController(ICustomLogger customLogger, IAuditModule auditModule, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IAuditModule = auditModule;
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
        #endregion

    }
}
