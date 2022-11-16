using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AlertNotificationAPIs.DataAcessLayer;
using AlertNotificationAPIs.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Npgsql;

namespace AlertNotificationAPIs.Controllers
{
    [Produces("application/json")]
    [Route("api/Template")]
    [ApiController]
    public class TemplateController : ControllerBase
    {

        TemplateDataAccess TDA = new TemplateDataAccess();

        #region comented Template

        //#region Create Template
        ///// <summary>
        /////  Adds a Template.
        ///// </summary>
        ///// <remarks>
        /////    Method : POST
        ///// 
        /////    URL : */api/Template/add
        /////    
        /////    Sample Request Body : 
        /////    
        /////    {
        /////        "IdentificationCode":13,
        /////        "TemplateName":"Raas Template",
        /////        "TemplateBody":
        /////             [
        /////                  {
        /////                     "Test":"Test new"
        /////                  },
        /////                  {
        /////                     "Test2":"Test2"
        /////                  }
        /////             ],
        /////        "param1":"Test",
        /////        "param2":"Test2",
        /////        "param3":"Test3",
        /////        "param4":
        /////             {
        /////                 "Test1":"Test1"
        /////             }
        /////    }
        /////
        ///// </remarks>
        ///// <response code="200">OK</response>
        ///// <response code="400">Bad Request</response>
        /////  <response code="500">Internal Server Error</response>
        //[HttpPost, Route("Add")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public IActionResult Add([FromBody]TemplateModel TemplateData)
        // {
        //    bool status;
        //    DataTable dt = TDA.CreateTemplate(TemplateData, out status);
        //    if (status == false)
        //    {
        //        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        //    }
        //    return new JsonResult(dt);
        //}
        //#endregion

        //#region Get Template
        ///// <summary>
        ///// Get details of  specific Template.
        ///// </summary>
        ///// <remarks>
        /////    Method : POST
        ///// 
        /////    URL : */api/Template/get
        /////    
        /////    Sample Request Body : 
        /////    
        /////    {
        /////        "templateidentification":22,
        /////        "identificationcode":13
        /////    }
        /////
        ///// </remarks>
        ///// <response code="200">OK</response>
        ///// <response code="400">Bad Request</response>
        /////  <response code="500">Internal Server Error</response>
        //[HttpPost, Route("Get")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public IActionResult Get([FromBody]TemplateModel TemplateData)
        //{
        //    bool status;
        //    DataTable dt = TDA.GetTemplate(TemplateData, out status);
        //    if (status == false)
        //    {
        //        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        //    }
        //    return new JsonResult(dt);
        //}
        //#endregion

        //#region Update Template
        ///// <summary>
        ///// Updates a specific Template.
        ///// </summary>
        ///// <remarks>
        /////    Method : POST
        ///// 
        /////    URL : */api/Template/update
        /////    
        /////    Sample Request Body : 
        /////    
        /////    {
        /////        "templateidentification": 22,
        /////        "IdentificationCode":13,
        /////        "TemplateName":"Raas Template Blue",
        /////        "TemplateBody":
        /////             [
        /////                  {
        /////                     "Test":"Test new"
        /////                  },
        /////                  {
        /////                     "Test2":"Test2"
        /////                  }
        /////             ],
        /////        "param1":"Test",
        /////        "param2":"Test2",
        /////        "param3":"Test3",
        /////        "param4":
        /////             {
        /////                 "Test1":"Test1"
        /////             }
        /////    }
        /////
        ///// </remarks>
        ///// <response code="200">OK</response>
        ///// <response code="400">Bad Request</response>
        /////  <response code="500">Internal Server Error</response>
        //[HttpPost, Route("Update")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public IActionResult Update([FromBody]TemplateModel TemplateData)
        //{
        //    bool status;
        //    DataTable dt = TDA.UpdateTemplate(TemplateData, out status);
        //    if (status == false)
        //    {
        //        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        //    }
        //    return new JsonResult(dt);
        //}
        //#endregion

        //#region Delete Template
        ///// <summary>
        ///// Deletes a specific Template.
        ///// </summary>
        ///// <remarks>
        /////    Method : POST
        ///// 
        /////    URL : */api/Template/delete
        /////    
        /////    Sample Request Body : 
        /////    
        /////    {
        /////        "templateidentification":22,
        /////        "identificationcode":13
        /////    }
        /////
        ///// </remarks>
        ///// <response code="200">OK</response>
        ///// <response code="400">Bad Request</response>
        /////  <response code="500">Internal Server Error</response>
        //[HttpPost, Route("Delete")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public IActionResult Delete([FromBody]TemplateModel TemplateData)
        //{
        //    bool status;
        //    DataTable dt = TDA.DeleteTemplate(TemplateData, out status);
        //    if (status == false)
        //    {
        //        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        //    }
        //    return new JsonResult(dt);
        //}
        //#endregion

        #endregion
    }
}