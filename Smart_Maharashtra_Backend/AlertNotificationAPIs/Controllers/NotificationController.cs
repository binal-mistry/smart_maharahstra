using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AlertNotificationAPIs.Model;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Text;
//using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using AlertNotificationAPIs.DataAcessLayer;



namespace AlertNotificationAPIs.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        NotificationDataAccess NDA = new NotificationDataAccess();

        /// <summary>
        /// Gets  Notifications status.
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/notification/status
        ///    
        ///    Sample Request Body : 
        ///    
        ///    [203]
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        ///  <response code="500">Internal Server Error</response>
        [HttpPost, Route("status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
          
       public IActionResult Get([FromBody] List<int> id)
        {
            bool status;
            string p_id = String.Join(",", id.Select(p => p.ToString()).ToArray());
            DataTable dt = NDA.GetNotification(p_id, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }

        /// <summary>
        /// Add notifications Data.
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/notification/add
        ///    
        ///    Sample Request Body : 
        ///    
        ///    [
        ///         {
        ///             "IdentificationCode":13,
        ///             "SMS":
        ///             [{
        ///                     "NotificationType":"SMS",
        ///                     "MobileNo":7877004564,
        ///                     "Message":"your latest "
        ///                     
        ///             }],
        ///             "WhatsApp":
        ///             [{
        ///                     "NotificationType":"WhatsApp",
        ///                     "MobileNo":"+919726760746",
        ///                     "Message":"latest",
        ///                     "Attachments":["file.xls"]
        ///             }],
        ///             "Email":
        ///             [{
        ///                     "NotificationType":"Email",
        ///                     "emailto":["suchita@amnex.com"],
        ///                     "emailcc":["suchita@amnex.com"],
        ///                     "emailBcc":["dhrumin@amnex.com"],
        ///                     "Message":"your file has been uploaded",
        ///                     "Attachments":["file.xls"]
        ///             }],
        ///             "status":""
        ///          }
        ///     ]
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        ///  <response code="500">Internal Server Error</response>
        [HttpPost, Route("add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Post([FromBody]List<NotificationModel> ConfigM)
        {
            bool status;
            if (ConfigM == null)
            {
                return NotFound();
            }       
            DataTable ds = NDA.CreateNotification(ConfigM,"createnotification", out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(ds);           
        }

    }
}
