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
            if (!string.IsNullOrEmpty(obj.formid))
                param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.formid));

            if (!string.IsNullOrEmpty(obj.columnlst))
            {
                param.Add(_baseRepository.PrepareCommand("@p_columnlst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input,obj.columnlst.TrimStart(',').TrimEnd(',')));
            }
            if (!string.IsNullOrEmpty(obj.columntype))
                param.Add(_baseRepository.PrepareCommand("@p_column_type", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.columntype.TrimStart(',').TrimEnd(',')));
            if (obj.table_lst != null && obj.table_lst.Count > 0)
                param.Add(_baseRepository.PrepareCommand("@p_table_name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.table_lst)));
            if (!string.IsNullOrEmpty(obj.selectedtable))
                param.Add(_baseRepository.PrepareCommand("@p_table_name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.selectedtable));
            if (!string.IsNullOrEmpty(obj.filtercolumn))
                param.Add(_baseRepository.PrepareCommand("@p_filter_column", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filtercolumn));
            if (!string.IsNullOrEmpty(obj.filteroperator))
                param.Add(_baseRepository.PrepareCommand("@p_filter_operator", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filteroperator));
            if (!string.IsNullOrEmpty(obj.filtervalue))
                param.Add(_baseRepository.PrepareCommand("@p_filter_value", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filtervalue));
            var resultList = _resultListDI.SelectResult("cbo.fngetreportwizarddata_test", param);
            return resultList;
        }
    }
}
