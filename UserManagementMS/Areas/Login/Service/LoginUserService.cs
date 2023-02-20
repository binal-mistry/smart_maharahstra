using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using UserManagementMS.Areas.Login.Interface;
using UserManagementMS.Areas.Shared;
using UserManagementMS.Areas.Shared.Models;

namespace UserManagementMS.Areas.Login.Service
{
    public class LoginUserService : ILoginUserService
    {
        string page = "LoginUserService";
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public LoginUserService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public List<LoginActiveUserModel> LoginActiveUser()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var funobj = new CommonFunctions();
            var param = new List<NpgsqlParameter>();
            //var resultList = "";
            var resultList = new Result<DataTable>();
            DataTable dt = new DataTable();
            List<LoginActiveUserModel> UserList = new List<LoginActiveUserModel>();
            //var requestUrl = "";
            try
            {
                var authToken = funobj.GenerateProductAdminToken();

               var requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/GetActiveLoginUserData";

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
                            var data = JsonConvert.DeserializeObject<string>(apiResponse);
                             UserList = JsonConvert.DeserializeObject<List<LoginActiveUserModel>>(data);

                            //return data;

                            //string v_AssignUsers = "";
                            //var properties = new List<string>();
                            //for (int i = 0; i < menus.Count; i++)
                            //{
                            //    properties.Add(menus[i].id);
                            //}
                            //v_AssignUsers = string.Join(",", properties);

                            //param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                            //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                            //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                            //param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GrievanceID));
                            //param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StatusId));
                            //param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));
                            //if (obj.DistrictId != 0)
                            //    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));

                            //if (!string.IsNullOrEmpty(obj.ExpertUserId))
                            //    param.Add(_baseRepository.PrepareCommand("@p_expertuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExpertUserId));

                            //if (!string.IsNullOrEmpty(obj.Attachment))
                            //    param.Add(_baseRepository.PrepareCommand("@p_attachments", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Attachment));

                            //param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                            //resultList = _resultListDI.InsertUpdateResult("Grievance.FnUpdateGrievanceStatus", param);


                        }
                    }
                }
                return UserList;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation,"");
                //resultList.Message = ex.Message;
                return null;
            }
            return UserList;
        }
    }
}
