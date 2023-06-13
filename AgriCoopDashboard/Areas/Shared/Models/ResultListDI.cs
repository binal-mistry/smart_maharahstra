using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AgriCoopDashboard.Areas.Shared.Services;

namespace AgriCoopDashboard.Areas.Shared.Models
{
    public class ResultListDI : IResultListDI
    {
        private readonly INpgRepository baseRepository;
        public ResultListDI(IEnumerable<INpgRepository> _baseRepository)
        {
            baseRepository = _baseRepository.ElementAt(0); // 0 for MASTER Database
        }

        public Result<DataTable> InsertUpdateResult(string functionName, List<NpgsqlParameter> parameters)
        {
            var resultList = new Result<DataTable>()
            {
                Data = new DataTable()
            };

            var result = baseRepository.ExecuteDataTableResult(functionName, parameters);
            if (result.IsSuccess)
            {
                resultList.Data = result.Data;
            }
            else
            {
                resultList.Exception = result.Exception;
            }
            resultList.IsSuccess = result.IsSuccess;
            resultList.RowCount = result.RowCount;
            resultList.Message = result.Message;

            return resultList;
        }

        public Result<DataTable> InsertUpdateResultCustom(string functionName, List<NpgsqlParameter> parameters, string connectionstring = "")
        {
            var resultList = new Result<DataTable>()
            {
                Data = new DataTable()
            };

            var result = baseRepository.ExecuteDataTableResult_New(functionName, parameters, connectionstring);
            if (result.IsSuccess)
            {
                resultList.Data = result.Data;
            }
            else
            {
                resultList.Exception = result.Exception;
            }
            resultList.IsSuccess = result.IsSuccess;
            resultList.RowCount = result.RowCount;
            resultList.Message = result.Message;

            return resultList;
        }
        public Result<string> SelectResultCustom(string functionName, List<NpgsqlParameter> parameters, string connectionstring = "")
        {
            var resultList = new Result<string>();

            var result = baseRepository.ExecuteDataTableResultCustom(functionName, parameters, connectionstring);
            if (result.IsSuccess)
            {
                resultList.Data = Conversion.ConvertDataTabletoJson(result.Data);
            }
            else
            {
                resultList.Exception = result.Exception;
            }

            resultList.IsSuccess = result.IsSuccess;
            resultList.RowCount = result.RowCount;
            resultList.Message = result.Message;

            return resultList;
        }

        public Result<string> SelectResult(string functionName, List<NpgsqlParameter> parameters, string connectionstring = "")
        {
            var resultList = new Result<string>();

            var result = baseRepository.ExecuteDataTableResult(functionName, parameters, connectionstring);
            if (result.IsSuccess)
            {
                resultList.Data = Conversion.ConvertDataTabletoJson(result.Data);
            }
            else
            {
                resultList.Exception = result.Exception;
            }
            resultList.IsSuccess = result.IsSuccess;
            resultList.RowCount = result.RowCount;
            resultList.Message = result.Message;

            return resultList;
        }

        public async Task<Result<string>> SelectResultAsync(string functionName, List<NpgsqlParameter> parameters)
        {
            var resultList = new Result<string>();

            var result = await baseRepository.ExecuteDataTableAsync(functionName, parameters);
            if (result.IsSuccess)
            {
                resultList.Data = Conversion.ConvertDataTabletoJson(result.Data);
            }
            else
            {
                resultList.Exception = result.Exception;
            }
            resultList.IsSuccess = result.IsSuccess;
            resultList.RowCount = result.RowCount;
            resultList.Message = result.Message;

            return resultList;
        }


        public Result<List<T>> SelectResultToModel<T>(string functionName, List<NpgsqlParameter> parameters)
        {
            var resultList = new Result<List<T>>();

            var result = baseRepository.ExecuteDataTableResult(functionName, parameters);
            if (result.IsSuccess)
            {
                resultList.Data = Conversion.ConvertDataTabletoList<T>(result.Data);
            }
            else
            {
                resultList.Exception = result.Exception;
            }
            resultList.IsSuccess = result.IsSuccess;
            resultList.RowCount = result.RowCount;
            resultList.Message = result.Message;

            return resultList;
        }

        public DataSet getDataBy_SqlCommand_CB(NpgsqlCommand cmd)
        {
            NpgsqlConnection cn = new NpgsqlConnection("Server=10.195.96.44;Port=2433;User Id=postgres;Password=AmneX#2$@AM!;Database=Product_AVLS");
            DataSet dt = new DataSet();
            try
            {
                if (cn.State == ConnectionState.Closed)
                {
                    cn.Open();
                }
                cmd.CommandTimeout = 100;
                cmd.Connection = cn;
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
            finally
            {
                closeConnection(cn, cmd);
            }
        }

        #region CloseConnection
        public void closeConnection(NpgsqlConnection cn, NpgsqlCommand cmd)
        {
            if (cn.State == ConnectionState.Open)
            {
                cn.Close();
            }
            cmd.Dispose();
        }
        #endregion
    }
}
