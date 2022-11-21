using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using MasterMS.Areas.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
//using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using static GrievanceMS.Areas.Classes.CommonModels;

namespace GrievanceMS.Areas.Shared
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllDropdownAPIController : ControllerBase
    {
        //Created by Maharshi on 16-11-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        ICustomLogger _customLogger;
        string page = "All Dropdown API";

        public AllDropdownAPIController(ICustomLogger customLogger)
        {
            _customLogger = customLogger;
        }

        //[Authorize]
        [HttpPost, Route("GetStateList")]
        public IActionResult GetStateList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                //param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // ErrorLog.InsertErrorLog(Convert.ToInt64(User.Identity.Name), "", ex);
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetDistrictList")]
        public IActionResult GetDistrictList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
                param.Add(baseRepository.PrepareCommand("@p_stateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.stateid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // ErrorLog.InsertErrorLog(Convert.ToInt64(User.Identity.Name), "", ex);
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetTalukaList")]
        public IActionResult GetTalukaList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
                param.Add(baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // ErrorLog.InsertErrorLog(Convert.ToInt64(User.Identity.Name), "", ex);
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetVillageList")]
        public IActionResult GetVillageList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
                param.Add(baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.talukaid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // ErrorLog.InsertErrorLog(Convert.ToInt64(User.Identity.Name), "", ex);
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("VerifyOTP")]
        public IActionResult VerifyOTP(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
                param.Add(baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.talukaid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // ErrorLog.InsertErrorLog(Convert.ToInt64(User.Identity.Name), "", ex);
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
    }
}