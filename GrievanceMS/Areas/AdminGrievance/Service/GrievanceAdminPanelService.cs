using GrievanceMS.Areas.AdminGrievance.Interface;
using GrievanceMS.Areas.AdminGrievance.Models;
using GrievanceMS.Areas.GrievanceLodge.Models;
using GrievanceMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
using System.Net.Http;
using System.Text;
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
        //private string KeycloakConnectionString = "Server=10.195.202.66;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private string KeycloakConnectionString = "Server=10.45.30.101;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        string token = string.Empty;
        string refresh_token = string.Empty;

        public GrievanceAdminPanelService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList,
            IOptions<SMSSettings> smsSettings, IOptions<EmailSettings> emailsettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.smsSettings = smsSettings.Value;
            Constant.EmailSettings = emailsettings.Value;
        }

        public Result<string> GetUserwiseGrievanceList(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            var resultList1 = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleid));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceDetailList", param);

                if (!string.IsNullOrEmpty(resultList.Data))
                {
                    var param2 = new List<NpgsqlParameter>();
                    var resultList2 = new Result<string>();

                    var GrievanceHistoryTbl = new DataTable();
                    var UserDetails = new DataTable();
                    GrievanceHistoryTbl = resultList1.Data;

                    param2.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));
                    resultList2 = _resultListDI.SelectResultCustom("public.fngetalluserdata", param2, KeycloakConnectionString);

                    var data = JsonConvert.DeserializeObject<List<GrievanceAdminPanelModel>>(resultList.Data);
                    var Userdata = JsonConvert.DeserializeObject<List<UserDetailModel>>(resultList2.Data);

                    var query = (from dr in data
                                 join UM in Userdata on dr.currentdigoffcer equals UM.id into gau
                                 from gauResult in gau.DefaultIfEmpty()
                                 select new
                                 {
                                     srno = dr.srno,
                                     id = dr.id,
                                     grievancecode = dr.grievancecode,
                                     name = dr.name,
                                     districtname = dr.districtname,
                                     isresidencemh = dr.isresidencemh,
                                     grievanceraiseddate = dr.grievanceraiseddate,
                                     mode = dr.mode,
                                     grievancecloseddate = dr.grievancecloseddate,
                                     levelid = dr.levelid,
                                     districtid = dr.districtid,
                                     grievancenature = dr.grievancenature,
                                     grievancestagelevel = dr.grievancestagelevel,
                                     naturename = dr.naturename,
                                     grievancedescription = dr.grievancedescription,
                                     assigntoofficer = dr.assigntoofficer,
                                     actiontaken = dr.actiontaken,
                                     actiontakendate = dr.actiontakendate,
                                     statusid = dr.statusid,
                                     statuscode = dr.statuscode,
                                     statusname = dr.statusname,
                                     isassigntoyou = dr.isassigntoyou,
                                     allowtoaction = dr.allowtoaction,
                                     isreplayed = dr.isreplayed,
                                     reopned = dr.reopned,
                                     currentdigoffcer = dr.currentdigoffcer,
                                     currentdigoffcername = gauResult?.name ?? "",
                                     processflow = dr.processflow,
                                     lastaddedremarks = dr.lastaddedremarks,
                                     rolename = gauResult?.rolename ?? "",
                                     showrevertbtn = dr.showrevertbtn,
                                     reopenlevelid = dr.reopenlevelid,
                                     attachment = dr.attachment,
                                     grievancefor = dr.grievancefor,
                                     grievancename = dr.grievancename
                                 }).ToList();

                    var fd = JsonConvert.SerializeObject(query);
                    resultList.Data = fd;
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
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleid));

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
            var param2 = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            var resultList1 = new Result<DataTable>();
            var resultList2 = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));

                //resultList1 = _resultListDI.InsertUpdateResult("Grievance.FnGetGrievanceHistoryLog", param);
                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceHistoryLog", param);
                if (!string.IsNullOrEmpty(resultList.Data))
                {
                    var GrievanceHistoryTbl = new DataTable();
                    var UserDetails = new DataTable();
                    GrievanceHistoryTbl = resultList1.Data;

                    param2.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));

                    resultList2 = _resultListDI.SelectResultCustom("public.fngetalluserdata", param2, KeycloakConnectionString);

                    var data = JsonConvert.DeserializeObject<List<GrievanceHistoryModel>>(resultList.Data);
                    var Userdata = JsonConvert.DeserializeObject<List<UserDetailModel>>(resultList2.Data);
                    var query = (from dr in data
                                 join UM in Userdata on dr.grievanceassigneduser equals UM.id into gau
                                 from gauResult in gau.DefaultIfEmpty()
                                 join UM1 in Userdata on dr.createdby equals UM1.id into cb
                                 from cbResult in cb.DefaultIfEmpty()
                                 join FUM in Userdata on dr.forwardeduserid equals FUM.id into fum
                                 from fumResult in fum.DefaultIfEmpty()
                                 join RUM in Userdata on dr.revertuserid equals RUM.id into rum
                                 from rumResult in rum.DefaultIfEmpty()
                                 join TRNS in Userdata on dr.transferuserid equals TRNS.id into trns
                                 from trnsResult in trns.DefaultIfEmpty()
                                 join AUM in Userdata on dr.assigntoofficer equals AUM.id into aum
                                 from aumResult in aum.DefaultIfEmpty()
                                 join EUM in Userdata on dr.escalatedlevelofficer equals EUM.id into eum
                                 from escResult in eum.DefaultIfEmpty()
                                 select new //List<GrievanceHistoryModel>()
                                 {
                                     grievancedetailid = dr.grievancedetailid,
                                     grievanceid = dr.grievanceid,
                                     grievancecode = dr.grievancecode,
                                     name = dr.name,
                                     address = dr.address,
                                     districtname = dr.districtname,
                                     talukaname = dr.talukaname,
                                     villagename = dr.villagename,
                                     pincode = dr.pincode,
                                     correspondenceaddress = dr.correspondenceaddress,
                                     emailid = dr.emailid,
                                     mobileno = dr.mobileno,
                                     raiseduserattachment = dr.raiseduserattachment,
                                     naturename = dr.naturename,
                                     mode = dr.mode,
                                     grievancedescription = dr.grievancedescription,
                                     createdon = dr.createdon,
                                     levelid = dr.levelid,
                                     levelname = dr.levelname,
                                     escalatedlevel = dr.escalatedlevel,
                                     statusname = dr.statusname,
                                     remarks = dr.remarks,
                                     attachment = dr.attachment,
                                     designatedofficer = gauResult?.name ?? cbResult?.name,
                                     forwardedtolevel = dr.forwardedtolevel,
                                     forwardedtoofficer = dr.statusid == 3 ? dr.forwardedtoofficer + " " + fumResult?.name ?? "" : "N/A",
                                     revertedtolevel = dr.revertedtolevel,
                                     revertedtoofficer = dr.statusid == 4 ? dr.revertedtoofficer + " " + rumResult?.name ?? "" : "N/A",
                                     transferredtodistrict = dr.transferredtodistrict,
                                     transfertoofficer = dr.statusid == 5 ? dr.transfertoofficer + " " + trnsResult?.name ?? "" : "N/A",
                                     assigntoofficer = dr.statusid == 6 && dr.isreplayed == false ? aumResult?.name ?? "" : "N/A",
                                     escalatedlevelofficer = escResult?.name ?? "N/A",
                                     escalatedoffname = dr.escalatedlevelofficer,
                                 }).ToList();

                    var fd = JsonConvert.SerializeObject(query);
                    resultList.Data = fd;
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
                if (obj.StatusId == 3)
                {
                    // Status =  3 is Forwarding
                    if (obj.isReopened)
                    {
                        if (obj.LevelId == 1)
                            RoleName = Constant.RoleNames.RIUAppellate;
                        else if (obj.LevelId == 2)
                            RoleName = Constant.RoleNames.PIUAppellate;
                        else if (obj.LevelId == 3)
                            RoleName = Constant.RoleNames.PCMUAppellate;
                    }
                    else
                    {
                        if (obj.LevelId == 1)
                            RoleName = Constant.RoleNames.RIURedressal;
                        else if (obj.LevelId == 2)
                            RoleName = Constant.RoleNames.PIURedressal;
                        else if (obj.LevelId == 3)
                            RoleName = Constant.RoleNames.PCMURedressal;
                    }

                }
                else if (obj.StatusId == 4)
                {
                    // Status =  4 is Reverting
                    if (obj.isReopened)
                    {
                        if (obj.LevelId == 4)
                            RoleName = Constant.RoleNames.PIUAppellate;
                        else if (obj.LevelId == 3)
                            RoleName = Constant.RoleNames.RIUAppellate;
                        else if (obj.LevelId == 2)
                            RoleName = Constant.RoleNames.DIUAppellate;
                    }
                    else
                    {
                        if (obj.LevelId == 4)
                            RoleName = Constant.RoleNames.PIURedressal;
                        else if (obj.LevelId == 3)
                            RoleName = Constant.RoleNames.RIURedressal;
                        else if (obj.LevelId == 2)
                            RoleName = Constant.RoleNames.DIURedressal;
                    }

                }
                else if (obj.StatusId == 5)
                {
                    // Status =  5 is Transferring 
                    if (obj.isReopened)
                    {
                        if (obj.LevelId == 1)
                            RoleName = Constant.RoleNames.DIUAppellate;
                        else if (obj.LevelId == 2)
                            RoleName = Constant.RoleNames.RIUAppellate;
                        else if (obj.LevelId == 3)
                            RoleName = Constant.RoleNames.PIUAppellate;
                        else if (obj.LevelId == 4)
                            RoleName = Constant.RoleNames.PCMUAppellate;
                    }
                    else
                    {
                        if (obj.LevelId == 1)
                            RoleName = Constant.RoleNames.DIURedressal;
                        else if (obj.LevelId == 2)
                            RoleName = Constant.RoleNames.RIURedressal;
                        else if (obj.LevelId == 3)
                            RoleName = Constant.RoleNames.PIURedressal;
                        else if (obj.LevelId == 4)
                            RoleName = Constant.RoleNames.PCMURedressal;
                    }
                }
                else if (obj.StatusId == 6 || obj.StatusId == 2)
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GrievanceID));
                    param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StatusId));
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));
                    if (!string.IsNullOrEmpty(obj.Attachment))
                        param.Add(_baseRepository.PrepareCommand("@p_attachment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Attachment));
                    if (obj.DistrictId != 0)
                        param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));


                    if (!string.IsNullOrEmpty(obj.ExpertUserId))
                        param.Add(_baseRepository.PrepareCommand("@p_expertuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExpertUserId));



                    //param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                    resultList = _resultListDI.InsertUpdateResult("grievance.fnupdategrievancestatus", param);

                    if (obj.StatusId == 2)
                    {
                        string strMessage = "Grievance Id- " + resultList.Data.Rows[0]["grievancecode"].ToString() + " Closed.SMART_AMNEX";
                        var d = Constant.smsSettings.SendSMS(strMessage, resultList.Data.Rows[0]["v_mobileno"].ToString());

                        var param2 = new List<NpgsqlParameter>();
                        var resultList2 = new Result<DataTable>();

                        param2.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));
                        param2.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                        resultList2 = _resultListDI.InsertUpdateResultCustom("Public.FnGetUserAttribute", param2, KeycloakConnectionString);

                        resultList.Data.Rows[0]["authorityname"] = resultList2.Data.Rows[0]["username"];

                        var email = SendEmailNotification(resultList.Data, resultList.Data.Rows[0]["emailid"].ToString(), obj.StatusId);
                        resultList.Data.Rows[0]["username"] = resultList2.Data.Rows[0]["username"];
                        email = SendEmailNotification(resultList.Data, resultList2.Data.Rows[0]["assigneduseremail"].ToString(), obj.StatusId);
                    }
                    else if (obj.StatusId == 6)
                    {
                        var param2 = new List<NpgsqlParameter>();
                        var resultList2 = new Result<DataTable>();

                        param2.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));
                        param2.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, resultList.Data.Rows[0]["v_assignuserid"].ToString()));

                        resultList2 = _resultListDI.InsertUpdateResultCustom("Public.FnGetUserAttribute", param2, KeycloakConnectionString);

                        string strMessage = "Grievance Id-" + resultList.Data.Rows[0]["grievancecode"].ToString() + " Assign to " + resultList2.Data.Rows[0]["username"].ToString() + " SMART_AMNEX";
                        var d = Constant.smsSettings.SendSMS(strMessage, resultList2.Data.Rows[0]["value"].ToString());

                        resultList.Data.Rows[0]["authorityname"] = resultList2.Data.Rows[0]["username"].ToString();
                        var email = SendEmailNotification(resultList.Data, resultList2.Data.Rows[0]["assigneduseremail"].ToString(), obj.StatusId);
                    }

                }

                if (obj.StatusId != 6 && obj.StatusId != 2)
                {
                    authToken = GenerateProductAdminToken();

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

                                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.LevelId));

                                param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                                if(obj.accountcenterid > 0)
                                    param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));

                                resultList = _resultListDI.InsertUpdateResult("Grievance.FnUpdateGrievanceStatus", param);

                                if (resultList.Data.Rows.Count > 0)
                                {
                                    var param2 = new List<NpgsqlParameter>();
                                    var resultList2 = new Result<DataTable>();
                                    string strMessage = "";
                                    string GrievanceCode = resultList.Data.Rows[0]["grievancecode"].ToString();
                                    string LevelName = resultList.Data.Rows[0]["levelname"].ToString();

                                    param2.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));
                                    param2.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, resultList.Data.Rows[0]["v_assignuserid"].ToString()));

                                    resultList2 = _resultListDI.InsertUpdateResultCustom("Public.FnGetUserAttribute", param2, KeycloakConnectionString);

                                    if (obj.StatusId == 3)
                                    {
                                        //Forwarded
                                        strMessage = "Grievance Id-" + GrievanceCode + " Forwarded to Next " + LevelName + " level. SMART_AMNEX";
                                    }
                                    else if (obj.StatusId == 4)
                                    {
                                        //Reverted
                                        strMessage = "Grievance Id-" + GrievanceCode + " Reverted to " + LevelName + " level. SMART_AMNEX";
                                    }
                                    else if (obj.StatusId == 5)
                                    {
                                        //Transfer
                                        var LevelDis = LevelName + "-" + resultList.Data.Rows[0]["v_districtname"].ToString();
                                        strMessage = "Grievance Id-" + GrievanceCode + " transfer to " + LevelDis + " level. SMART_AMNEX";
                                    }

                                    if (resultList2.Data.Rows.Count > 0)
                                    {
                                        //for (var i = 0; i < resultList2.Data.Rows.Count; i++)
                                        //{
                                        //    var d = Constant.smsSettings.SendSMS(strMessage, resultList2.Data.Rows[i]["value"].ToString());
                                        //}

                                        var emailids = string.Join(",", resultList2.Data.Rows.OfType<DataRow>().Select(r => r[2].ToString()));
                                        var usernames = string.Join(",", resultList2.Data.Rows.OfType<DataRow>().Select(r => r[1].ToString()));

                                        resultList.Data.Rows[0]["username"] = usernames;
                                        var email = SendEmailNotification(resultList.Data, emailids, obj.StatusId);
                                    }
                                }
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

        public Result<string> GetPopupNotificationData(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGetPopupNotificationData", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        string GenerateProductAdminToken()
        {
            var jString = "";
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            //DataTable PRoductAdminDetails = GetProductMasterDetails();
            //if (PRoductAdminDetails.Rows.Count > 0)
            //{
            using (System.Net.Http.HttpClient client = new System.Net.Http.HttpClient())
            {
                try
                {
                    byte[] passwordbytes = Convert.FromBase64String(Constant.IDAMConfigurationConfig.password);
                    string password = Encoding.UTF8.GetString(passwordbytes);
                    KeyCloakLoginModel keyCloakLoginModel = new KeyCloakLoginModel();
                    keyCloakLoginModel.realm_id = Convert.ToString(Constant.IDAMConfigurationConfig.MasterRealmId);
                    keyCloakLoginModel.client_id = Convert.ToString(Constant.IDAMConfigurationConfig.idmproductclientid);
                    keyCloakLoginModel.client_secret = Convert.ToString(Constant.IDAMConfigurationConfig.idmproductclientsecret);
                    keyCloakLoginModel.username = Convert.ToString(Constant.IDAMConfigurationConfig.idmusername);
                    keyCloakLoginModel.password = password;
                    keyCloakLoginModel.grant_type = "password";
                    var httpContentGenerateAccess = new StringContent(JsonConvert.SerializeObject(keyCloakLoginModel), Encoding.UTF8, "application/json");
                    var loginresponse = client.PostAsync(_baseUrl + "api/Token/GenerateAccess", httpContentGenerateAccess).Result;
                    if (loginresponse.IsSuccessStatusCode)
                    {
                        var contents = loginresponse.Content.ReadAsStringAsync().Result;
                        KeyCloakLoginResponseModel responseToken = JsonConvert.DeserializeObject<KeyCloakLoginResponseModel>(contents);
                        token = responseToken.accessToken;
                        refresh_token = responseToken.refreshToken;
                        return responseToken.accessToken;
                    }
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                }

            }
            //}
            return null;
        }

        private int SendEmailNotification(DataTable data, string EmailIds, int GrievanceStatusId)
        {
            int isSent = 0;

            var ToEmailIds = "";
            var EmailSubject = "";
            var EmailContent = "";
            //var CcEmailIds = "niraj5@amnex.com,foram4@amnex.com";
             var CcEmailIds = "social.pcmu.smart@gmail.com,cbosmartmis@gmail.com";


            if (!string.IsNullOrEmpty(EmailIds))
                ToEmailIds = EmailIds;
            else
                ToEmailIds = data.Rows[0]["useremailid"].ToString();

            // EmailContent = "<HTML><BODY>Dear <b>" + data.Rows[0]["username"] + ",</b>";
            EmailContent = "<HTML><BODY>Dear <b> Sir/Madem,</b>";
            if (GrievanceStatusId == 2)
            {
                //When Grievance is Closed
                EmailSubject = "Grievance Id-" + data.Rows[0]["grievancecode"] + " Closed";
                EmailContent = EmailContent + "<p>Grievance Id:" + data.Rows[0]["grievancecode"] + " has been closed.";
                EmailContent = EmailContent + "<p>Grievance Details :</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Grievance Id</th><th>Grievance Initiation Date</th><th>Authority Name</th><th>Level</th></tr>" +
                    "<tr><td>" + 1 + "</td><td>" + data.Rows[0]["grievancecode"] + "</td><td>" + data.Rows[0]["createdon"] + "</td><td>" + data.Rows[0]["authorityname"] + "</td><td>" + data.Rows[0]["levelname"] + "</td></tr></table>";
            }
            else if (GrievanceStatusId == 3)
            {
                //When Grievance is Forwarded
                EmailSubject = "Grievance Id-" + data.Rows[0]["grievancecode"] + " Forwarded to Next " + data.Rows[0]["levelname"] + " level ";
                EmailContent = EmailContent + "<p>Grievance Id:" + data.Rows[0]["grievancecode"] + " has been forwarded to you.";
                EmailContent = EmailContent + "<p>Grievance Details :</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Grievance Id</th><th>Nature of Grievance</th><th>Grievance Description</th></tr>" +
                    "<tr><td>" + 1 + "</td><td>" + data.Rows[0]["grievancecode"] + "</td><td>" + data.Rows[0]["grievancenaturename"] + "</td><td>" + data.Rows[0]["grievancedescription"] + "</td></tr></table>";
            }
            else if (GrievanceStatusId == 4)
            {
                //When Grievance is Reverted
                EmailSubject = "Grievance Id-" + data.Rows[0]["grievancecode"] + " Reverted to " + data.Rows[0]["levelname"] + " level ";
                EmailContent = EmailContent + "<p>Grievance Id:" + data.Rows[0]["grievancecode"] + " has been reverted to you.";
                EmailContent = EmailContent + "<p>Grievance Details :</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Grievance Id</th><th>Nature of Grievance</th><th>Grievance Description</th></tr>" +
                    "<tr><td>" + 1 + "</td><td>" + data.Rows[0]["grievancecode"] + "</td><td>" + data.Rows[0]["grievancenaturename"] + "</td><td>" + data.Rows[0]["grievancedescription"] + "</td></tr></table>";
            }
            else if (GrievanceStatusId == 5)
            {
                //When Grievance is Transfer
                EmailSubject = "Grievance Id-" + data.Rows[0]["grievancecode"] + " Transfer to " + data.Rows[0]["levelname"] + " level ";
                EmailContent = EmailContent + "<p>Grievance Id:" + data.Rows[0]["grievancecode"] + " has been transfer to you.";
                EmailContent = EmailContent + "<p>Grievance Details :</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Grievance Id</th><th>Nature of Grievance</th><th>Grievance Description</th></tr>" +
                    "<tr><td>" + 1 + "</td><td>" + data.Rows[0]["grievancecode"] + "</td><td>" + data.Rows[0]["grievancenaturename"] + "</td><td>" + data.Rows[0]["grievancedescription"] + "</td></tr></table>";
            }
            else if (GrievanceStatusId == 6)
            {
                //When Grievance is Assign
                EmailSubject = "Grievance Id-" + data.Rows[0]["grievancecode"] + " Assign to " + data.Rows[0]["authorityname"];
                EmailContent = EmailContent + "<p>Grievance Id:" + data.Rows[0]["grievancecode"] + " has been assign to you.";
                EmailContent = EmailContent + "<p>Grievance Details :</p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Grievance Id</th><th>Nature of Grievance</th><th>Grievance Description</th></tr>" +
                    "<tr><td>" + 1 + "</td><td>" + data.Rows[0]["grievancecode"] + "</td><td>" + data.Rows[0]["grievancenaturename"] + "</td><td>" + data.Rows[0]["grievancedescription"] + "</td></tr></table>";
            }

            EmailContent = EmailContent + "<br><span>This is an auto-generated email from the PCMU Department – SMART Website.</span><br>";
            EmailContent = EmailContent + "<span>Please do not reply to this email as it is system-generated.</span><br><br>";
            EmailContent = EmailContent + "<span>Thank you,</span>";
            EmailContent = EmailContent + "<p><b>PCMU – SMART Office, Pune</b></p>";
            EmailContent = EmailContent + "</BODY></HTML>";

            try
            {
                isSent = Constant.EmailSettings.SendEmail(ToEmailIds, CcEmailIds, "", EmailContent, EmailSubject);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                return 0;
            }
            return isSent;
        }
    }
}
