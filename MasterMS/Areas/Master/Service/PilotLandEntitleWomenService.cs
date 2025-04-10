using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class PilotLandEntitleWomenService : IPilotLandEntitleWomen
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private IHostingEnvironment _hostingEnvironment;
        public PilotLandEntitleWomenService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHostingEnvironment environment)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
            _hostingEnvironment = environment;
        }
        public Result<string> GetPilotLandEntitleWomenData(PilotLandEntitleWomenModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
           
            var resultList = _resultListDI.SelectResult("masterms.fnpilotlandentitlewomencrud", param);
            return resultList;
        }
        public Result<DataTable> AddPilotLandEntitleWomenData(PilotLandEntitleWomenModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_pilotlanentitledetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.PilotLandEntitleWomenDetailModel)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnpilotlandentitlewomencrud", param);
            return resultList;
        }

        
    }
}
