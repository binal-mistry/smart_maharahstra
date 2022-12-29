using GrievanceMS.Areas.GrievanceLodgeAppeal.Interface;
using GrievanceMS.Areas.GrievanceLodgeAppeal.Models;
using GrievanceMS.Areas.GrievanceLodgeStatus.Models;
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

namespace GrievanceMS.Areas.GrievanceLodgeAppeal.Service
{
    public class GrievanceAppealService : IGrievanceAppeal
    {
        string page = "GrievanceAppealService";
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public GrievanceAppealService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<DataTable> GetUserwiseGrievanceList(GrievanceStatusModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_phoneno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.contactno));
                param.Add(_baseRepository.PrepareCommand("@p_grievancecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grievancecode));

                resultList = _resultListDI.InsertUpdateResult("Grievance.FnGetUserWiseGrievanceStatus", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> LodgeAppealGrievance(GrievanceAppealModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var funobj = new CommonFunctions();
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var RealmID = "Smart_Maharashtra";
            var RoleName = "";
            var requestUrl = "";
            try
            {
                if(obj.levelid == 1)
                    RoleName = Constant.RoleNames.DIUAppellate;
                else if(obj.levelid == 2)
                    RoleName = Constant.RoleNames.RIUAppellate;
                else if (obj.levelid == 3)
                    RoleName = Constant.RoleNames.PIUAppellate;
                else if (obj.levelid == 4)
                    RoleName = Constant.RoleNames.PCMUAppellate;

                var authToken = funobj.GenerateProductAdminToken();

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
                            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                            param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));
                            param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.statusid));
                            param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userremarks));
                            if (!string.IsNullOrEmpty(obj.attachment))
                                param.Add(_baseRepository.PrepareCommand("@p_attachment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attachment));

                            param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                            resultList = _resultListDI.InsertUpdateResult("Grievance.FnUpdateGrievanceStatus", param);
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
