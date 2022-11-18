using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserManagementMS.Areas.Shared.Models;

namespace UserManagementMS.Areas.ClientConfiguration.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [CustomeAuthorization]
    public class ClientConfigurationController : ControllerBase
    {
    }
}
