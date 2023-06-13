using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Shared.Services
{
    public interface IResultListDI
    {
        public  Result<DataTable> InsertUpdateResult(string functionName, List<NpgsqlParameter> parameters);

        public  Result<DataTable> InsertUpdateResultCustom(string functionName, List<NpgsqlParameter> parameters, string connectionstring = "");

        public  Result<string> SelectResultCustom(string functionName, List<NpgsqlParameter> parameters, string connectionstring = "");

        public  Result<string> SelectResult(string functionName, List<NpgsqlParameter> parameters, string connectionstring = "");

        Task<Result<string>> SelectResultAsync(string functionName, List<NpgsqlParameter> parameters);


        public  Result<List<T>> SelectResultToModel<T>(string functionName, List<NpgsqlParameter> parameters);

        public  DataSet getDataBy_SqlCommand_CB(NpgsqlCommand cmd);

        #region CloseConnection
        public  void closeConnection(NpgsqlConnection cn, NpgsqlCommand cmd);
        #endregion
    }
}
