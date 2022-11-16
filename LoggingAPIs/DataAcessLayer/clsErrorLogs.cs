using BlueBoxAPIs;
using LoggingAPIs.DataAccessLayer.Base;
using Newtonsoft.Json;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace LoggingAPIs.DataAcessLayer
{
    public class clsErrorLogs
    {
        private DataSet ds;
        private BaseDataAccess dbConnection;
        /// <summary>
        /// Sps the log error.
        /// </summary>
        /// <param name="objectID">The object identifier.</param>
        /// <param name="databaseID">The database identifier.</param>
        /// <param name="additionalInfo">The additional information.</param>
        /// <param name="procedureName">Name of the procedure.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>System.Int32.</returns>
        public int LogError(Nullable<int> objectID, Nullable<int> databaseID, string additionalInfo, string procedureName,  string errorMessage)
        {
            var objectIDParameter = objectID.HasValue ? objectID : 0;
            var databaseIDParameter = databaseID.HasValue ? databaseID : 0;
            var additionalInfoParameter = additionalInfo != null ? additionalInfo : null;
            var procedureNameParameter = procedureName != null ? procedureName : null;
            var errorMessageParameter = errorMessage != null ? errorMessage : null;
            int result = 0;
            dbConnection = new BaseDataAccess();

            string spName = "public.\"spLogError\"";

            using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_objectId, :p_databaseId, :p_additionalInfo, :p_procedureName, :p_errorMessage);"))
            {
                dbConnection.AddInParameter(dbCommand, "p_objectId", NpgsqlDbType.Integer, objectIDParameter);
                dbConnection.AddInParameter(dbCommand, "p_databaseId", NpgsqlDbType.Integer, databaseIDParameter);
                dbConnection.AddInParameter(dbCommand, "p_additionalInfo", NpgsqlDbType.Text, additionalInfoParameter);
                dbConnection.AddInParameter(dbCommand, "p_procedureName", NpgsqlDbType.Text, procedureNameParameter);
                dbConnection.AddInParameter(dbCommand, "p_errorMessage", NpgsqlDbType.Text, errorMessageParameter);
                result = dbConnection.ExecuteNonQuery(dbCommand, CommandType.Text);
            }
            return result;
        }
    }
}
