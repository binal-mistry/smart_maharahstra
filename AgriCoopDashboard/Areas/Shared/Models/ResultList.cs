using AgriCoopDashboard.Areas.Shared.Models;
using Npgsql;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using SmartMaharashtra.Database.Domain;

namespace AgriCoopDashboard.Areas.Shared.Models
{
    public static class ResultList
    {
        static IBaseRepository baseRepository = new BaseRepository();

        public static Result<DataTable> InsertUpdateResult(string functionName, List<NpgsqlParameter> parameters)
        {
            var resultList = new Result<DataTable>()
            {
                Data = new DataTable()
            };
            //var result = baseRepository.ExecuteScalar(functionName, parameters);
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

        /// <summary>
        /// When SP returns the Table then use this method.
        /// Chnages done on 31-12-2019 By Maharshi
        /// </summary>
        /// <param name="functionName">DbFunction name</param>
        /// <param name="parameters">List of input parameters</param>
        /// <returns>Values as string</returns>
        public static Result<string> SelectResultCustom(string functionName, List<NpgsqlParameter> parameters)
        {
            var resultList = new Result<string>();

            var result = baseRepository.ExecuteDataTableResultCustom(functionName, parameters);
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

        public static Result<string> SelectResult(string functionName, List<NpgsqlParameter> parameters)
        {
            var resultList = new Result<string>();

            var result = baseRepository.ExecuteDataTableResult(functionName, parameters);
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

        public static async Task<Result<string>> SelectResultAsync(string functionName, List<NpgsqlParameter> parameters)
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


        public static Result<List<T>> SelectResultToModel<T>(string functionName, List<NpgsqlParameter> parameters)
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

        public class logo
        {
            public string loginlogourl { get; set; }
        }

        public class headerlogo
        {
            public string headerlogourl { get; set; }
        }
    }
}
