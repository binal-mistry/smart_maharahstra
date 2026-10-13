using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Master.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIReportController : ControllerBase
    {
        private readonly AIReportService _reportService;
        private readonly IGenerateAIReport _IGenerateAIReport;
        private readonly ILogger<AIReportController> _logger;

        public AIReportController(
            AIReportService reportService,
            ILogger<AIReportController> logger, IGenerateAIReport iGenerateAIReport)
        {
            _reportService = reportService;
            _logger = logger;
            _IGenerateAIReport = iGenerateAIReport;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromBody] AIReportRequestModel request)
        {
            try
            {
                var result = _IGenerateAIReport.GenerateAsync(request);
                
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "AI report request rejected.");

                return BadRequest(new AIReportResponseModel
                {
                    Success = false,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI report generation failed.");

                return StatusCode(500, new AIReportResponseModel
                {
                    Success = false,
                    Error = "Unable to generate the report. Please check "
                        + "the server logs or try again later."
                });
            }
        }
    }
}
