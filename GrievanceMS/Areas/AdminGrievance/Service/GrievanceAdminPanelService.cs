using GrievanceMS.Areas.AdminGrievance.Interface;
using GrievanceMS.Areas.AdminGrievance.Models;
using GrievanceMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using static GrievanceMS.Areas.Classes.CommonModels;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace GrievanceMS.Areas.AdminGrievance.Service
{
    public class GrievanceAdminPanelService : IGrievanceAdminPanel
    {
        string page = "GrievanceAdminPanelService";
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public GrievanceAdminPanelService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> GetUserwiseGrievanceList(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceDetailList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        
        public Result<string> GetAssignedGrievanceCount(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceDetailCount", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetGrievanceHistoryLog(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceHistoryLog", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> UpdateGrievanceStatus(UpdateGrievanceStatusModel obj, string authToken, string refreshTokens)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var funobj = new CommonFunctions();
            var RealmID = "Smart_Maharashtra";
            var RoleName = "";
            var requestUrl = "";
            try
            {
                if(obj.StatusId == 3)
                {
                    // Status =  3 is Forwarding
                    if (obj.LevelId == 1)
                        RoleName = Constant.RoleNames.RIURedressal;
                    else if (obj.LevelId == 2)
                        RoleName = Constant.RoleNames.PIURedressal;
                    else if (obj.LevelId == 3)
                        RoleName = Constant.RoleNames.PCMURedressal;
                } 
                else if(obj.StatusId == 4)
                {
                    // Status =  4 is Reverting
                    if (obj.LevelId == 4)
                        RoleName = Constant.RoleNames.PIURedressal;
                    else if (obj.LevelId == 3)
                        RoleName = Constant.RoleNames.RIURedressal;
                    else if (obj.LevelId == 2)
                        RoleName = Constant.RoleNames.DIURedressal;
                }
                else if (obj.StatusId == 5)
                {
                    // Status =  5 is Transferring 
                    if (obj.LevelId == 1)
                        RoleName = Constant.RoleNames.DIURedressal;
                    else if (obj.LevelId == 2)
                        RoleName = Constant.RoleNames.RIURedressal;
                    else if (obj.LevelId == 3)
                        RoleName = Constant.RoleNames.PIURedressal;
                    else if (obj.LevelId == 4)
                        RoleName = Constant.RoleNames.PCMURedressal;
                }
                else if(obj.StatusId == 6 || obj.StatusId == 2)
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GrievanceID));
                    param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StatusId));
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));
                    if (obj.DistrictId != 0)
                        param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));

                    if (!string.IsNullOrEmpty(obj.ExpertUserId))
                        param.Add(_baseRepository.PrepareCommand("@p_expertuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExpertUserId));

                    if (!string.IsNullOrEmpty(obj.Attachment))
                        param.Add(_baseRepository.PrepareCommand("@p_attachments", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Attachment));

                    //param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                    resultList = _resultListDI.InsertUpdateResult("Grievance.FnUpdateGrievanceStatus", param);
                } 
                else
                {
                    //var authToken = funobj.GenerateProductAdminToken();

                    requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + RoleName + "&RealmID=" + RealmID;

                    var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                    httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "GET";

                    using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                    {
                        if (httpResponse.StatusCode == HttpStatusCode.OK)
                        {
                            using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                var apiResponse = reader.ReadToEnd();
                                var menus = Conversion.ConvertJSonToObject<List<UserMenuModelIDAM>>(apiResponse).ToList();

                                string v_AssignUsers = "";
                                var properties = new List<string>();
                                for (int i = 0; i < menus.Count; i++)
                                {
                                    properties.Add(menus[i].id);
                                }
                                v_AssignUsers = string.Join(",", properties);

                                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                                param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GrievanceID));
                                param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StatusId));
                                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));
                                if (obj.DistrictId != 0)
                                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));

                                if (!string.IsNullOrEmpty(obj.ExpertUserId))
                                    param.Add(_baseRepository.PrepareCommand("@p_expertuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExpertUserId));

                                if (!string.IsNullOrEmpty(obj.Attachment))
                                    param.Add(_baseRepository.PrepareCommand("@p_attachments", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Attachment));

                                param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                                resultList = _resultListDI.InsertUpdateResult("Grievance.FnUpdateGrievanceStatus", param);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
    }
}
