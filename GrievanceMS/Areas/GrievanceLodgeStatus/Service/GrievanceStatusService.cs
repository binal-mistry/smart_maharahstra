using GrievanceMS.Areas.GrievanceLodgeStatus.Interface;
using GrievanceMS.Areas.GrievanceLodgeStatus.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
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
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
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
    }
}
