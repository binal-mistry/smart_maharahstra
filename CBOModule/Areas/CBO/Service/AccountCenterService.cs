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

namespace CBOModule.Areas.CBO.Service
{
    public class AccountCenterService : IAccountCenterWiseCBODataList
    {
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        string page = "Account Center Service";

        public AccountCenterService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
        }

        public Result<string> GetAccountCenterWiseCBOData(AccountCenterwiseCBODataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu));
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.diu));
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));

                resultList = _resultListDI.SelectResult("cbo.fngetaccountcenterwisecbodetail", param);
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
