using GrievanceMS.Areas.AdminGrievance.Models;
using GrievanceMS.Areas.GrievanceReport.Interface;
using GrievanceMS.Areas.GrievanceReport.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceReport.Service
{
    public class GrievanceReportService : IGrievanceReport
    {
        string page = "GrievanceReportService";
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        //private string KeycloakConnectionString = "Server=10.195.202.66;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private string KeycloakConnectionString = "Server=10.10.250.2;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        //private string KeycloakConnectionString = "Server=10.0.2.94;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        string token = string.Empty;
        string refresh_token = string.Empty;

        public GrievanceReportService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> GetGrievanceReportData(GrievanceReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceReportData", param);

                if (!string.IsNullOrEmpty(resultList.Data))
                {
                    var param2 = new List<NpgsqlParameter>();
                    var resultList2 = new Result<string>();

                    var GrievanceHistoryTbl = new DataTable();
                    var UserDetails = new DataTable();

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
                                     currentdigoffcername = dr.currentdigoffcername,
                                     processflow = dr.processflow,
                                     lastaddedremarks = dr.lastaddedremarks,
                                     rolename = gauResult?.rolename ?? ""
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
    }
}
