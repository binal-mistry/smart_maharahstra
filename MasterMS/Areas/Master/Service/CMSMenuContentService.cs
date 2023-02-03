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
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SmartMaharashtra.Database.Domain;

namespace MasterMS.Areas.Master.Service
{
    public class CMSMenuContentService : ICMSMenuContent
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private IHostingEnvironment _hostingEnvironment;
        public CMSMenuContentService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHostingEnvironment environment)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
            _hostingEnvironment = environment;
        }

        public Result<DataTable> AddMouDetails(MouMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@datajson_moudetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmoumastercrud", param);
            return resultList;
        }

        public Result<string> GetMouMasterDetails()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            
            var resultList = _resultListDI.SelectResult("masterms.fngetmoumasterdetails", param);
            return resultList;
        }

        public Result<string> getAllMouType()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            var resultList = _resultListDI.SelectResult("masterms.fngetmoumasterdetails", param);
            return resultList;
        }

        public Result<DataTable> DeleteMouDetails(MouMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@datajson_moudetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmoumastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateMouDetails(MouMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@datajson_moudetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmoumastercrud", param);
            return resultList;
        }

        public Result<string> GetMouMasterDetailById(int id)
        {
            var results = new Result<string>();
            var param = new List<NpgsqlParameter>();
            var modelData = new List<MouMasterModel>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, id));

            var resultList = _resultListDI.SelectResult("masterms.fngetmoumasterdetails", param);

            foreach(var data in JsonConvert.DeserializeObject<List<MouMasterModel>>(resultList.Data))
            {
               data.documenturl = Path.Combine(_hostingEnvironment.WebRootPath, "CMSAttachments",data.docupload);
                modelData.Add(data);
            }
            results.Data = JsonConvert.SerializeObject(modelData);
            results.Message = resultList.Message;
            results.Exception = resultList.Exception;
            results.IsSuccess = resultList.IsSuccess;
            return results;
        }
    }
}
