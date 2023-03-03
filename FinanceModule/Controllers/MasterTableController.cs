using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinanceModule.Interface;
using FinanceModule.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;

namespace FinanceModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterTableController : ControllerBase
    {
        //Created by Maharshi on 22-02-2023
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IMasterTable _IMasterTable;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "MasterTableController";

        public MasterTableController(ICustomLogger customLogger, IMasterTable masterModule, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IMasterTable = masterModule;
        }

        #region Implementing Unit
        [HttpPost, Route("GetImplementingUnit")]
        public IActionResult GetImplementingUnit(ImplementingUnitModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.GetImplementingUnit(obj);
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

        [HttpPost, Route("AddImplementingUnit")]
        public IActionResult AddImplementingUnit(ImplementingUnitModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.AddImplementingUnit(obj);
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

        [HttpPost, Route("UpdateImplementingUnit")]
        public IActionResult UpdateImplementingUnit(ImplementingUnitModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.UpdateImplementingUnit(obj);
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

        [HttpPost, Route("DeleteImplementingUnit")]
        public IActionResult DeleteImplementingUnit(ImplementingUnitModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.DeleteImplementingUnit(obj);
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

        #region Component Master
        [HttpPost, Route("GetComponentMasterData")]
        public IActionResult GetComponentMasterData(ComponentMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.GetComponentMasterData(obj);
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

        [HttpPost, Route("AddComponentMasterData")]
        public IActionResult AddComponentMasterData(ComponentMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.AddComponentMasterData(obj);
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

        [HttpPost, Route("UpdateComponentMasterData")]
        public IActionResult UpdateComponentMasterData(ComponentMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.UpdateComponentMasterData(obj);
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

        [HttpPost, Route("DeleteComponentMasterData")]
        public IActionResult DeleteComponentMasterData(ComponentMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.DeleteComponentMasterData(obj);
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

        #region Sub Component Master
        [HttpPost, Route("GetSubComponentMasterData")]
        public IActionResult GetSubComponentMasterData(SubComponentMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.GetSubComponentMasterData(obj);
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

        [HttpPost, Route("AddSubComponentMasterData")]
        public IActionResult AddSubComponentMasterData(SubComponentMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.AddSubComponentMasterData(obj);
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

        [HttpPost, Route("UpdateSubComponentMasterData")]
        public IActionResult UpdateSubComponentMasterData(SubComponentMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.UpdateSubComponentMasterData(obj);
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

        [HttpPost, Route("DeleteSubComponentMasterData")]
        public IActionResult DeleteSubComponentMasterData(SubComponentMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.DeleteSubComponentMasterData(obj);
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

        #region Activity Master
        [HttpPost, Route("GetActivityMasterData")]
        public IActionResult GetActivityMasterData(ActivityMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.GetActivityMasterData(obj);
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

        [HttpPost, Route("AddActivityMasterData")]
        public IActionResult AddActivityMasterData(ActivityMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.AddActivityMasterData(obj);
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

        [HttpPost, Route("UpdateActivityMasterData")]
        public IActionResult UpdateActivityMasterData(ActivityMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.UpdateActivityMasterData(obj);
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

        [HttpPost, Route("DeleteActivityMasterData")]
        public IActionResult DeleteActivityMasterData(ActivityMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.DeleteActivityMasterData(obj);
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

        #region Sub Activity Master
        [HttpPost, Route("GetSubActivityMasterData")]
        public IActionResult GetSubActivityMasterData(SubActivityMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.GetSubActivityMasterData(obj);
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

        [HttpPost, Route("AddSubActivityMasterData")]
        public IActionResult AddSubActivityMasterData(SubActivityMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.AddSubActivityMasterData(obj);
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

        [HttpPost, Route("UpdateSubActivityMasterData")]
        public IActionResult UpdateSubActivityMasterData(SubActivityMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.UpdateSubActivityMasterData(obj);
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

        [HttpPost, Route("DeleteSubActivityMasterData")]
        public IActionResult DeleteSubActivityMasterData(SubActivityMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.DeleteSubActivityMasterData(obj);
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

        #region Sub Activity Mapping Master
        [HttpPost, Route("GetSubActivityMappingMasterData")]
        public IActionResult GetSubActivityMappingMasterData(SubActivityMappingMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.GetSubActivityMappingMasterData(obj);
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

        [HttpPost, Route("AddSubActivityMappingMasterData")]
        public IActionResult AddSubActivityMappingMasterData(SubActivityMappingMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.AddSubActivityMappingMasterData(obj);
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

        [HttpPost, Route("UpdateSubActivityMappingMasterData")]
        public IActionResult UpdateSubActivityMappingMasterData(SubActivityMappingMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.UpdateSubActivityMappingMasterData(obj);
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

        [HttpPost, Route("DeleteSubActivityMappingMasterData")]
        public IActionResult DeleteSubActivityMappingMasterData(SubActivityMappingMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.DeleteSubActivityMappingMasterData(obj);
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

        #region Dropdown APIs
        [HttpPost, Route("GetAllDropDownList")]
        public IActionResult GetAllDropDownList(SubActivityMappingMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IMasterTable.GetAllDropdown(obj);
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
    }
}