using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    //[CustomeAuthorization]
    public class OrgStructureController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IOrgStructureMaster _IOrgStructureMaster;
        ICustomLogger _customLogger;
        string page = "OrgStructure Master";

        public OrgStructureController(ICustomLogger customLogger, IOrgStructureMaster IOrgStructureMaster)
        {
            _customLogger = customLogger;
            _IOrgStructureMaster = IOrgStructureMaster;
        }

        #region User Domain Org Structure Mapping

        #region Get User Domain OrgStructure Mapping by client and domainwise
        /// <summary>
        /// Gets User Domain OrgStructure Mapping.
        /// </summary>
        /// /// <remarks>
        ///    Method : GET
        /// 
        ///    URL : */api/UserManagement/GetUserDomainOrgStructure
        ///    
        ///    Sample Request Header : 
        ///    
        ///    
        ///         api/UserManagement/GetUserDomainOrgStructure?clientid=test1&domainid=1
        ///    
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpGet, Route("GetOrgStructure")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetOrgStructure(int clientid)
        {
            //bool status;

            //DataTable dt = IMDA.GetUserDomainOrgStructure(userid, domainid, out status);
            //if (status == false)
            //{
            //  Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            //}

            //bool status;
            string orgStructureJson = null;
            //var domainList = domainid.Split(",");
            DataTable DomainsDataTableList = new DataTable();

            //foreach (var item in domainList)
            //{


            //}

            List<OrgStructureModel> OrgStructData = new List<OrgStructureModel>();
            OrgStructData.Add(new OrgStructureModel() { clientid = clientid, domainid = 0 });

            var dt = _IOrgStructureMaster.GetOrgStructure(OrgStructData);
            if (dt.Data.Rows.Count != 0)
            {
                DataRow[] dr = dt.Data.Select(string.Format("recordexist ='{0}' ", 0));
                if (dr.Length > 0)
                {
                    DomainsDataTableList.Merge(dt.Data);
                }
            }


            //DataTable dt = OSMDA.GetorganizationStructureMaster(OrgStructData, out status);

            //if (status == false)
            //{
            //    Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            //}

            if (DomainsDataTableList != null)
            {
                //var menus = Conversion.ConvertJSonToObject<List<OrgStructureModel>>(dt).ToList();
                var serObj = JsonConvert.SerializeObject(DomainsDataTableList);
                var menus = JsonConvert.DeserializeObject<List<OrgStructureModel>>(serObj);
                //var parentMenus = menus.Where(x => x.isparent && x.parentseqno == 0);
                var parentMenus = menus.Where(x => x.isparent && x.parentseqno == 0);
                foreach (var root in parentMenus)
                    BuildOrgStructureTree(root, menus);

                orgStructureJson = JsonConvert.SerializeObject(parentMenus, Formatting.Indented);
            }

            return new JsonResult(orgStructureJson);
        }

        private IEnumerable<OrgStructureModel> BuildOrgStructureTree(OrgStructureModel current, List<OrgStructureModel> allItems)
        {
            var childs = allItems.Where(c => c.parentseqno == current.seqno && c.domainid == current.domainid).ToArray();
            foreach (var child in childs)
            {
                child.children = BuildOrgStructureTree(child, allItems);
            }
            current.children = childs;
            return childs;
            // return "";
        }
        #endregion

        #region Get User OrgStructure Mapping by userid
        /// <summary>
        /// Gets User OrgStructure Mapping.
        /// </summary>
        /// /// <remarks>
        ///    Method : GET
        /// 
        ///    URL : */api/UserManagement/GetUserOrgStructure
        ///    
        ///    Sample Request Header : 
        ///    
        ///    
        ///         api/UserManagement/GetUserOrgStructure?userid=test1
        ///    
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpGet, Route("GetUserOrgStructure")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetUserOrgStructure(string userid)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "GetUserOrgStructure";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IOrgStructureMaster.GetUserOrgStructure(userid);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return new JsonResult(resultList);
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }

        #endregion

        #region Create User Domain OrgStructure Mapping
        /// <summary>
        /// Create User Domain OrgStructure Mapping
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/UserManagement/CreateUserDomainOrgStructure
        ///    
        ///    Sample Request Body : 
        ///   {"userid" : "test4",  "domainlist": [{ "domainid": 1, "orgidlist" : [1,2,3] },{ "domainid": 2,   "orgidlist" : [5,6,7]}]}
        ///        
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("CreateUserOrgStructure")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateUserOrgStructure([FromBody] UserDomainOrgModel userDomainOrgModel)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "CreateUserOrgStructure";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IOrgStructureMaster.CreateUserOrgStructure(userDomainOrgModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return new JsonResult(resultList);
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Update User Domain OrgStructure Mapping
        /// <summary>
        /// Update User Domain OrgStructure Mapping
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/UserManagement/UpdateUserDomainOrgStructure
        ///    
        ///    Sample Request Body : 
        ///   {"userid" : "test4",  "domainlist": [{ "domainid": 1, "orgidlist" : [1,2,3] },{ "domainid": 2,   "orgidlist" : [5,6,7]}]}
        ///        
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("UpdateUserOrgStructure")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateUserOrgStructure([FromBody] UserDomainOrgModel userDomainOrgModel)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "UpdateUserOrgStructure";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IOrgStructureMaster.UpdateUserOrgStructure(userDomainOrgModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return new JsonResult(resultList);
                }
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion
        #endregion
    }
}
