using SmartMaharashtra.Database.Domain.Common;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace SmartMaharashtra.Database.Domain
{
    public interface INpgDBHelper
    {
        #region Execute DataReader without Result format
        public object ExecuteScalar(string queryText, string connectionString, List<NpgsqlParameter> parameterList, int timeOut = 3000);
        public object ExecuteScalar(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        public DataSet ExecuteDataSet(string queryText, string connectionString, List<NpgsqlParameter> parameterList, int timeOut = 3000);
        public DataTable ExecuteDataTable(string queryText, string connectionString, List<NpgsqlParameter> parameterList, int timeOut = 3000);
        public DataSet ExecuteDataSet(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        public DataTable ExecuteDataTable(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        public DataTable FetchResultFromCursorDataTable(string cursorName, NpgsqlConnection connection);
        public DataSet FetchResultFromCursorDataset(string cursorName, NpgsqlConnection connection);
        public NpgsqlParameter PrepareCommand(string parameterName, NpgsqlTypes.NpgsqlDbType parameterType, ParameterDirection direction, object value);
        #endregion

        #region Execute DataReader with Result format

        public Result<object> ExecuteScalarResult(string queryText, string connectionString, List<NpgsqlParameter> parameterList, int timeOut = 3000);
        public Result<object> ExecuteScalarResult(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        public Result<DataSet> ExecuteDataSetResult(string queryText, string connectionString, List<NpgsqlParameter> parameterList, int timeOut = 3000);
        public Result<DataTable> ExecuteDataTableResult(string queryText, string connectionString, List<NpgsqlParameter> parameterList, string connectionstring = "", int timeOut = 3000);
        public Result<DataTable> ExecuteDataTableResultCustom(string queryText, string connectionString, List<NpgsqlParameter> parameterList, string connectionstring = "", int timeOut = 3000);
        public Result<DataTable> ExecuteDataTableResult_New(string queryText, string connectionString, List<NpgsqlParameter> parameterList, string connectionstring = "", int timeOut = 3000);
        public Result<DataSet> ExecuteDataSetResult(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        public Result<DataTable> ExecuteDataTableResult(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        public Result<DataTable> FetchResultFromCursorDataTableResult(string cursorName, NpgsqlConnection connection);
        public Result<DataTable> FetchResultFromCursorDataTableResultCustom(NpgsqlCommand command);
        public Result<DataSet> FetchResultFromCursorDatasetResult(string cursorName, NpgsqlConnection connection);
        public Result<NpgsqlParameter> PrepareCommandResult(string parameterName, NpgsqlTypes.NpgsqlDbType parameterType, ParameterDirection direction, object value);
        #endregion

        #region Execute DataReader Async & Result

        Task<Result<object>> ExecuteScalarAsync(string queryText, string connectionString, List<NpgsqlParameter> parameterList, int timeOut = 3000);
        Task<Result<object>> ExecuteScalarAsync(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        Task<Result<DataSet>> ExecuteDataSetAsync(string queryText, string connectionString, List<NpgsqlParameter> parameterList, int timeOut = 3000);
        Task<Result<DataTable>> ExecuteDataTableAsync(string queryText, string connectionString, List<NpgsqlParameter> parameterList, int timeOut = 3000);
        Task<Result<DataSet>> ExecuteDataSetAsync(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        Task<Result<DataTable>> ExecuteDataTableAsync(string queryText, string connectionString, NpgsqlParameter parameter, int timeOut = 3000);
        Task<Result<DataTable>> FetchResultFromCursorDataTableAsync(string cursorName, NpgsqlConnection connection);
        Task<Result<DataSet>> FetchResultFromCursorDatasetAsync(string cursorName, NpgsqlConnection connection);
        public Result<NpgsqlParameter> PrepareCommandAsync(string parameterName, NpgsqlTypes.NpgsqlDbType parameterType, ParameterDirection direction, object value);
        #endregion

        public DataTable BulkInsert<T>(string queryText, string connectionString, List<T> dataList, string CompositeTypeName, string parametername, List<NpgsqlParameter> parameter) where T : new();

    }
}
