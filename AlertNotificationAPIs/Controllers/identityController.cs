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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using AlertNotificationAPIs.DataAcessLayer;

namespace AlertNotificationAPIs.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class identityController : ControllerBase
    {
        IdentityDataAccess MDA = new IdentityDataAccess();
        NotificationDataAccess NDA = new NotificationDataAccess();

        /// <summary>
        /// Gets a specific Identity .
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/identity/get
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///        "IdentificationCode" : 13
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("get")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Get([FromBody]IdentityModel identitydata)            //  input from json :  [1,2]   
        {
            bool status;
            if (identitydata == null)
            {
                return NotFound();
            }
            DataTable dt = MDA.GetIdentity(identitydata, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }



        // POST: api/Module
        /// <summary>
        /// Adds an Identity.
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/identity/add
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///        "modulename":"Raas_Rajasthan"
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost , Route("add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Post([FromBody] IdentityModel identitydata)
        {
            bool status;
            if (identitydata == null)
            {
                return NotFound();
            }
            
            DataTable dt = MDA.CreateIdentity(identitydata, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }

        /// <summary>
        /// Updates an Identity.
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/identity/update
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///        "identificationcode": 13,
        ///        "modulename":"Raas_Rajasthan_guj"
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult put([FromBody] IdentityModel identitydata)
        {
            bool status;
            if (identitydata == null)
            {
                return NotFound();
            }
            
            DataTable dt = MDA.UpdateIdentity(identitydata, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }


        /// <summary>
        /// Deletes Specific Identity.
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/identity/delete
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///        "IdentificationCode" : 13
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("delete")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Delete([FromBody] IdentityModel identitydata)
        {
            bool status;
            if (identitydata == null)
            {
                return NotFound();
            }
            DataTable dt = MDA.DeleteIdentity(identitydata, out status);
            if (status == false)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return new JsonResult(dt);
        }
    }
}
