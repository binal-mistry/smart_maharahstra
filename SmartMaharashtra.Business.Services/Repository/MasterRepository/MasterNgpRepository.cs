using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SmartMaharashtra.Business.Services.Repository
{
    public class MasterNgpRepository : INpgRepository
    {
        public INpgDBHelper _npgDBHelper;
        string _connectionString;
        public MasterNgpRepository(INpgDBHelper npgDBHelper)
        {
            _npgDBHelper = npgDBHelper;
            _connectionString = Constant.siteConfiguration.ConnectionMaster;
        }
        #region Execute DataReader without Result format
        public DataSet ExecuteDataSet(string queryText, List<NpgsqlParameter> parameterList, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataSet(queryText, _connectionString, parameterList, timeOut);
        }
        public DataSet ExecuteDataSet(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataSet(queryText, _connectionString, parameter, timeOut);
        }
        public DataTable ExecuteDataTable(string queryText, List<NpgsqlParameter> parameterList, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataTable(queryText, _connectionString, parameterList, timeOut);
        }
        public DataTable ExecuteDataTable(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataTable(queryText, _connectionString, parameter, timeOut);
        }
        public object ExecuteScalar(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteScalar(queryText, _connectionString, parameter, timeOut);
        }
        public object ExecuteScalar(string queryText, List<NpgsqlParameter> parameterList, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteScalar(queryText, _connectionString, parameterList, timeOut);
        }

        public NpgsqlParameter PrepareCommand(string parameterName, NpgsqlDbType parameterType, ParameterDirection direction, object value)
        {
            return _npgDBHelper.PrepareCommand(parameterName, parameterType, direction, value);
        }
        #endregion

        #region Execute DataReader with Result format
        public Result<object> ExecuteScalarResult(string queryText, List<NpgsqlParameter> parameterList, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteScalarResult(queryText, _connectionString, parameterList, timeOut);
        }
        public Result<object> ExecuteScalarResult(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteScalarResult(queryText, _connectionString, parameter, timeOut);
        }
        public Result<DataSet> ExecuteDataSetResult(string queryText, List<NpgsqlParameter> parameterList, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataSetResult(queryText, _connectionString, parameterList, timeOut);
        }
        public Result<DataTable> ExecuteDataTableResult(string queryText, List<NpgsqlParameter> parameterList, string connectionstring = "", int timeOut = 3000)
        {            
            return _npgDBHelper.ExecuteDataTableResult(queryText, _connectionString, parameterList, connectionstring, timeOut);
        }
        public Result<DataTable> ExecuteDataTableResultCustom(string queryText, List<NpgsqlParameter> parameterList, string connectionstring = "", int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataTableResultCustom(queryText, connectionstring, parameterList, _connectionString, timeOut);
            //Changed By Maharshi on 01-03-2023
            //return _npgDBHelper.ExecuteDataTableResultCustom(queryText, _connectionString, parameterList, connectionstring, timeOut);
        }
        public Result<DataTable> ExecuteDataTableResult_New(string queryText, List<NpgsqlParameter> parameterList, string connectionstring = "", int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataTableResult_New(queryText, connectionstring, parameterList, _connectionString, timeOut);
            //Changed By Maharshi on 01-03-2023
            //return _npgDBHelper.ExecuteDataTableResult_New(queryText, _connectionString, parameterList, connectionstring, timeOut);
        }
        public Result<DataSet> ExecuteDataSetResult(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataSetResult(queryText, _connectionString, parameter, timeOut);
        }
        public Result<DataTable> ExecuteDataTableResult(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            return _npgDBHelper.ExecuteDataTableResult(queryText, _connectionString, parameter, timeOut);
        }

        public Result<NpgsqlParameter> PrepareCommandResult(string parameterName, NpgsqlDbType parameterType, ParameterDirection direction, object value)
        {
            return _npgDBHelper.PrepareCommandResult(parameterName, parameterType, direction, value);
        }

        #region Execute DataReader Async & Result
        public async Task<Result<object>> ExecuteScalarAsync(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            return await _npgDBHelper.ExecuteScalarAsync(queryText, _connectionString, parameter, timeOut);
        }
        public async Task<Result<object>> ExecuteScalarAsync(string queryText, List<NpgsqlParameter> parameterList, int timeOut = 3000)
        {
            return await _npgDBHelper.ExecuteScalarAsync(queryText, _connectionString, parameterList, timeOut);
        }
        public async Task<Result<DataSet>> ExecuteDataSetAsync(string queryText, List<NpgsqlParameter> parameterList, int timeOut = 3000)
        {
            var data = await _npgDBHelper.ExecuteDataSetAsync(queryText, _connectionString, parameterList, timeOut);
            return data;

            // throw new NotImplementedException();
        }
        public async Task<Result<DataSet>> ExecuteDataSetAsync(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            //throw new NotImplementedException();
            var data = await _npgDBHelper.ExecuteDataSetAsync(queryText, _connectionString, parameter, timeOut);
            return data;
        }
        public async Task<Result<DataTable>> ExecuteDataTableAsync(string queryText, List<NpgsqlParameter> parameterList, int timeOut = 3000)
        {
            // throw new NotImplementedException();

            var data = await _npgDBHelper.ExecuteDataTableAsync(queryText, _connectionString, parameterList, timeOut);
            return data;
        }
        public async Task<Result<DataTable>> ExecuteDataTableAsync(string queryText, NpgsqlParameter parameter, int timeOut = 3000)
        {
            //throw new NotImplementedException();
            //return _npgDBHelper.ExecuteDataTable(queryText, _connectionString, parameter, timeOut);

            var data = await _npgDBHelper.ExecuteDataTableAsync(queryText, _connectionString, parameter, timeOut);
            return data;

        }

        public Result<NpgsqlParameter> PrepareCommandAsync(string parameterName, NpgsqlDbType parameterType, ParameterDirection direction, object value)
        {
            return _npgDBHelper.PrepareCommandAsync(parameterName, parameterType, direction, value);
        }

        #endregion
        //public DataTable BulkInsert<T>(string queryText,  List<T> dataList, string CompositeTypeName, string parametername, List<NpgsqlParameter> parameter)
        //{
        //    return _npgDBHelper.BulkInsert(queryText, dataList, CompositeTypeName, parametername, parameter);
        //}


        #endregion
    }
}
