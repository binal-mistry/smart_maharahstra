using MasterMS.Areas.Master.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    public class CMSDashboardController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICMSDashboard _ICMSDashboard;
        ICustomLogger _customLogger;

        public CMSDashboardController(ICustomLogger customLogger, ICMSDashboard ICMSDashboard)
        {
            _customLogger = customLogger;
            _ICMSDashboard = ICMSDashboard;
        }
    }
}
