using FinanceModule.Interface;
using FinanceModule.Models;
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
using System.Net.Http;
using System.Threading.Tasks;

namespace FinanceModule.Service
{
    public class FinanceDashboardService : IFinanceDashboard
    {
        string page = "FinanceDashboardService";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        string token = string.Empty;
        string refresh_token = string.Empty;

        public FinanceDashboardService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<DataTable> GetCategoryWiseData(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if(!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));

                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetCategoryWiseData_Chart", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetCategoryWiseData_BarChart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseData_BarChart", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetComponentWiseData_HoriBarChart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseData_BarChart", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetAccountingCenterList(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            if (obj.ImplementingUnit == "65b7f452-aab1-4c04-a7f8-d0def8c4aafb" || obj.ImplementingUnit == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.ImplementingUnit == "11354b88-3879-45a1-b316-6c49d4c5adbe" ||
                obj.ImplementingUnit == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.ImplementingUnit == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.ImplementingUnit == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" ||
                obj.ImplementingUnit == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.ImplementingUnit == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.ImplementingUnit == "dd29b42d-6c81-4f9a-bea1-daa00af850b3")
            {
                obj.ImplementingUnit = "Other PIU";
                //RoleName = "DIU-Accountant";
            }

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
    }
}
