using MasterMS.Areas.Master.Interfaces;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Area.Master.Controller
{
    [Route("[controller]")]
    [ApiController]
    //[CustomeAuthorization]
    public class CityController : ControllerBase
    {

        //Created by Swati on 09-1-2019
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IDepartmentMaster _IDepartmentMaster;
        ICustomLogger _customLogger;
        string page = "City Master";
        public CityController(ICustomLogger customLogger, IDepartmentMaster IDepartmentMaster)
        {
            _customLogger = customLogger;
            _IDepartmentMaster = IDepartmentMaster;
        }

        //[Authorize]
        [HttpPost, Route("GetCityData")]
        public IActionResult GetCityData(CityModel citymodle)
        {
            var jString = JsonConvert.SerializeObject(citymodle);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Bigint, ParameterDirection.Input, Convert.ToInt64(User.Identity.Name)));
                param.Add(baseRepository.PrepareCommand("@p_datetimeformat", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, citymodle.datetimeformat));
                param.Add(baseRepository.PrepareCommand("@p_lan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, citymodle.lan));
                param.Add(baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Bigint, ParameterDirection.Input, Convert.ToInt64(citymodle.clientId)));

                var resultList = ResultList.SelectResult("fncitymastercrud", param);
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

        [HttpPost, Route("GetDepartmentMasterData")]
        public IActionResult GetDepartmentMasterData(DepartmentMasterModel departmentModel)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "GetDepartmentMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IDepartmentMaster.FetchDepartmentMasterData(departmentModel);
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
