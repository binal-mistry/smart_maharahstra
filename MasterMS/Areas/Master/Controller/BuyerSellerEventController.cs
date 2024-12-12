using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuyerSellerEventController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IBuyerSellerEvent _IBuyerSellerEvent;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly string _baseMasterAPIUrl = Constant.siteConfiguration.MasterAPIUrl;
        ICustomLogger _customLogger;
        string page = "Buyer Seller Event";

        public BuyerSellerEventController(ICustomLogger customLogger, IBuyerSellerEvent IBuyerSellerEvent, IHostingEnvironment environment, IConfiguration Configuration)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IBuyerSellerEvent = IBuyerSellerEvent;
        }

        [HttpPost, Route("SaveBuyerSellerEventData")]
        public IActionResult SaveBuyerSellerEventData(BuyerSellerEventModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IBuyerSellerEvent.SaveBuyerSellerEventData(obj);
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
    }
}
