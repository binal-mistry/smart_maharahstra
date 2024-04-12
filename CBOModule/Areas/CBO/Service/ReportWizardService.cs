using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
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
using System.Net.Http;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Service
{
    public class ReportWizardService: IReportWizard
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "ReportWizard";
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;

        public ReportWizardService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
        }

        public Result<string> GetReportWizardData(ReportWizardModel obj)
        {
            var param = new List<NpgsqlParameter>();
             param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if(!string.IsNullOrEmpty(obj.cboname))
                param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboname));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.formid));

            if (!string.IsNullOrEmpty(obj.columnlst))
            {
                param.Add(_baseRepository.PrepareCommand("@p_columnlst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input,obj.columnlst));
            }
            if (!string.IsNullOrEmpty(obj.columnlst))
                param.Add(_baseRepository.PrepareCommand("@p_column_type", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.columntype));
            //if (!string.IsNullOrEmpty(obj.district))
            //    param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
            var resultList = _resultListDI.SelectResult("cbo.fngetreportwizarddata", param);
            return resultList;
        }
    }
}
