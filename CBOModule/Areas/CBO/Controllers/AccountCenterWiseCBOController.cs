using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountCenterWiseCBOController : ControllerBase
    {

        private readonly IAccountCenterWiseCBODataList _accountCenterWiseCBODataList;
        ICustomLogger _customLogger;
        string page = "Account Center Wise CBO";
        public AccountCenterWiseCBOController(IAccountCenterWiseCBODataList accountCenterWiseCBODataList, ICustomLogger customLogger)
        {
            _accountCenterWiseCBODataList = accountCenterWiseCBODataList;
            _customLogger = customLogger;
        }

        [HttpPost, Route("GetAccountCenterWiseCBOData")]
        public IActionResult GetAccountCenterWiseCBOData(AccountCenterwiseCBODataModel accountCenterwiseCBODataModel)
        {
            var jString = JsonConvert.SerializeObject(accountCenterwiseCBODataModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _accountCenterWiseCBODataList.GetAccountCenterWiseCBOData(accountCenterwiseCBODataModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = JsonConvert.DeserializeObject<List<AccountCenterwiseCBODataModel>>(resultList.Data);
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
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }
    }
}
