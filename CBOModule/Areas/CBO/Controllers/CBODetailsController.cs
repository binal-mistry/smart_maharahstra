using CBOModule.Areas.CBO.Interface;

using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Hosting;
using SmartMaharashtra.Business.Logger.ELK;
using System;

using System;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CBODetailsController : ControllerBase
    {
        private readonly ICBODetails _ICBODetails;
        private readonly ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        public CBODetailsController(ICBODetails iCBODetails, ICustomLogger customLogger, IHostingEnvironment environment)
        {
            _ICBODetails = iCBODetails;
            _customLogger = customLogger;
            _hostingEnvironment = environment;
        }

        [ApiKeyAuth]
        [HttpGet, Route("GetCBOandProposalSanctionDetails")]
        public IActionResult GetCBOandProposalSanctionDetails()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBODetails.GetCBOandProposalSanctionDetails();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
    }
}
