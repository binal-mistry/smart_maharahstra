using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AlertNotificationAPIs.DataAcessLayer;
using AlertNotificationAPIs.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nancy;

namespace AlertNotificationAPIs.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigurationController : ControllerBase
    {
        ConfigurationDataAccess CDA = new ConfigurationDataAccess();

        #region Create Configuration

        /// <summary>
        /// Add Configurations  Details.
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/configuration/add
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///        "IdentificationCode":13,
        ///        "NotificationType" :"SMS",
        ///        "ConfigurationObject":{
        ///             "URL":"https://www.thetexting.com/rest/sms/json/message/send",
        ///             "api_key":"y4ay8a16uvidrmc",
        ///             "api_secret":"gwaujp4nzmwqy6o",
        ///             "to":"@to",
        ///             "text":"@message"
        ///        }
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("Add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Add([FromBody]ConfigurationModel ConfigurationData)
        {
            bool status;
            DataTable dt = CDA.CreateConfiguration(ConfigurationData, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }
        #endregion

        #region Get Configuration
        /// <summary>
        /// Gets Configuration Details.
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/Configuration/Get
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///         "IdentificationCode":13
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("Get")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Get([FromBody]ConfigurationModel ConfigurationData)
        {
            bool status;
            DataTable dt = CDA.GetConfiguration(ConfigurationData, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }
        #endregion

        #region Update Configuration
        /// <summary>
        /// Updates Configurations details.
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/configuration/update
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///        "IdentificationCode":13,
        ///        "NotificationType" :"SMS",
        ///        "ConfigurationObject":{
        ///             "URL":"https://www.thetexting.com/rest/sms/json/message/send",
        ///             "api_key":"y4ay8a16uvidrmc",
        ///             "api_secret":"gwaujp4nzmwqy6o",
        ///             "to":"@to",
        ///             "text":"@message"
        ///        }
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("Update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Update([FromBody]ConfigurationModel ConfigurationData)
        {
            bool status;
            DataTable dt = CDA.UpdateConfiguration(ConfigurationData, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }
        #endregion

        #region Delete Configuration
        /// <summary>
        /// Deletes a specific Configuration.
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/Configuration/delete
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///        "IdentificationCode":1
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("Delete")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Delete([FromBody]ConfigurationModel ConfigurationData)
        {
            bool status;
            DataTable dt = CDA.DeleteConfiguration(ConfigurationData, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }
        #endregion
    }
}