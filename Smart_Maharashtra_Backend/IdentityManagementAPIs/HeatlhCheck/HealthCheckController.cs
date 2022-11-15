using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.HeatlhCheck
{
    [Route("[controller]")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        [HttpGet, Route("HealthCheck")]
        public IActionResult HealthCheck()
        {
            return Ok("{\"status\":\"Success\"}");
        }
    }
}
