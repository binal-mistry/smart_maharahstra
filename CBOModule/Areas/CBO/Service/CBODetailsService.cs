using CBOModule.Areas.CBO.Interface;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;

namespace CBOModule.Areas.CBO.Service
{
    public class CBODetailsService : ICBODetails
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        public CBODetailsService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
        }

        public Result<DataTable> GetCBOandProposalSanctionDetails()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fngetcboandproposalsanctiondetails", param);
            return resultList;
        }
    }
}
