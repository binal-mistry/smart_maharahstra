using FinanceModule.Interface;
using FinanceModule.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace FinanceModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditModuleMobileController : ControllerBase
    {
        private readonly INpgRepository _baseRepository;
        private readonly IAuditModule _IAuditModule;
        private readonly IBaseRepository baseRepository = new BaseRepository();
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IResultListDI _resultListDI;
        string page = "AuditModuleController";

        public AuditModuleMobileController(ICustomLogger customLogger, IAuditModule auditModule, IHostingEnvironment environment, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IAuditModule = auditModule;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }
        [HttpPost, Route("GetPCMUAuditParaDashboardData")]
        public IActionResult GetPCMUAuditParaDashboardData(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            AuditParaDetails AuditParaCountObj = new AuditParaDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultList = new Result<string>();
            try
            {
                if(obj.chk == 1)
                     resultList = _IAuditModule.GetAuditParaCount(obj);
                else if(obj.chk == 2)
                    resultList = _IAuditModule.GetAuditParavsCompliance(obj);
                else if (obj.chk == 3)
                    resultList = _IAuditModule.GetAuditeeSectionCount(obj);
                else if (obj.chk == 4)
                    resultList = _IAuditModule.GetAuditCategoryCount(obj);
                else if (obj.chk == 5)
                    resultList = _IAuditModule.GetAuditAmtVSCompliedAmt(obj);
                else if (obj.chk == 6)
                    resultList = _IAuditModule.GetMaxAuditParaCount(obj);
                else if (obj.chk == 7)
                    resultList = _IAuditModule.GetDistrictWiseAuditParaCount(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //var output = null;// new List<string>();
                     //output = JsonConvert.DeserializeObject<List<AuditParaCountDetail>>(resultList.Data);
                    if (obj.chk != 5)
                    {
                        var output = JsonConvert.DeserializeObject<List<AuditParaCountDetail>>(resultList.Data);
                        AuditParaCountObj.AuditParaCountDetail = output;
                    }
                    else
                    {
                        var output = JsonConvert.DeserializeObject<List<AuditAmountDetail>>(resultList.Data);
                        AuditParaCountObj.AuditAmountDetail = output;
                    }
                        

                    result1.data = AuditParaCountObj;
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
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }

        }

    }
}
