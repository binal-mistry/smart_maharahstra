using GrievanceMS.Areas.AdminGrievance.Models;
using GrievanceMS.Areas.GrievanceLodgeStatus.Interface;
using GrievanceMS.Areas.GrievanceLodgeStatus.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceLodgeStatus.Service
{
    public class GrievanceStatusService : ILodgeGrievanceStatus
    {
        string page = "GrievanceStatusService";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        
        //private string KeycloakConnectionString = "Server=10.195.202.62;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private string KeycloakConnectionString = "Server=10.0.2.94;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";

        public GrievanceStatusService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<DataTable> GetUserWiseGrievances(GrievanceStatusModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var GetGrievanceData = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_phoneno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.contactno));
                if(!string.IsNullOrEmpty(obj.grievancecode))
                    param.Add(_baseRepository.PrepareCommand("@p_grievancecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grievancecode));

                GetGrievanceData = _resultListDI.SelectResult("Grievance.FnGetUserWiseGrievanceStatus", param);
                if (!string.IsNullOrEmpty(GetGrievanceData.Data))
                {
                    var GetUserResult = new Result<string>();
                    var param2 = new List<NpgsqlParameter>();

                    param2.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));

                    GetUserResult = _resultListDI.SelectResultCustom("public.fngetalluserdata", param2, KeycloakConnectionString);

                    var data = JsonConvert.DeserializeObject<List<GrievanceStatusModel>>(GetGrievanceData.Data);
                    var Userdata = JsonConvert.DeserializeObject<List<UserDetailModel>>(GetUserResult.Data);
                    var query = (from dr in data
                                 join UM in Userdata on dr.designatedofficer equals UM.id into gau
                                 from dumResult in gau.DefaultIfEmpty()
                                 select new //List<GrievanceHistoryModel>()
                                 {
                                     srno = dr.srno,
                                     grievanceid = dr.grievanceid,
                                     grievancecode = dr.grievancecode,
                                     name = dr.name,
                                     grievancenature = dr.grievancenature,
                                     naturename = dr.naturename,
                                     grievancedescription = dr.grievancedescription,
                                     createdon = dr.createdon,
                                     levelname = dr.levelname,
                                     statusid = dr.statusid,
                                     statusname = dr.statusname,
                                     mobileno = dr.mobileno,
                                     designatedofficer = dumResult?.name ?? "",
                                     attachement = dr.attachement,
                                     attachementname = dr.attachementname
                                 }).ToList();

                    var fd = Conversion.ToDataTable(query);
                    resultList.Data = fd;
                    resultList.IsSuccess = true;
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
