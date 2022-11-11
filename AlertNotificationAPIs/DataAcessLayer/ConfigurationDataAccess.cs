using AlertNotificationAPIs.Base;
using AlertNotificationAPIs.Model;
using Nancy.Json;
using Newtonsoft.Json;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AlertNotificationAPIs.DataAcessLayer
{
    public class ConfigurationDataAccess
    {
        private DataSet ds;
        private BaseDataAccess dbConnection;
        string page = "Configuration";
        CommanDataAccess CDA = new CommanDataAccess();
        
        string transactionLoggingAPIUrl = Startup.LoggingAPIUrl + "log/transaction";

        #region Create Configuration
        public DataTable CreateConfiguration(ConfigurationModel ConfigurationData, out bool status)
        {
            DataTable dt = new DataTable();

            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(ConfigurationData);
            string spName = "public.\"spaddconfigurationdata\"";
            try
            {
                var configObjectString = JsonConvert.SerializeObject(ConfigurationData.ConfigurationObject);
                var param4String = JsonConvert.SerializeObject(ConfigurationData.param4);
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_identificationcode, :p_notificationtype, :p_configurationobject, :param1, :param2, :param3, :param4, 'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, ConfigurationData.IdentificationCode);
                    dbConnection.AddInParameter(dbCommand, "p_notificationtype", NpgsqlDbType.Text, ConfigurationData.NotificationType);
                    dbConnection.AddInParameter(dbCommand, "p_configurationobject", NpgsqlDbType.Json, configObjectString);
                    dbConnection.AddInParameter(dbCommand, "param1", NpgsqlDbType.Text, ConfigurationData.param1);
                    dbConnection.AddInParameter(dbCommand, "param2", NpgsqlDbType.Text, ConfigurationData.param2);
                    dbConnection.AddInParameter(dbCommand, "param3", NpgsqlDbType.Text, ConfigurationData.param3);
                    dbConnection.AddInParameter(dbCommand, "param4", NpgsqlDbType.Json, param4String);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
                    }                   
                }
            }
            catch (Exception ex)
            {
               string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
               CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
               status = false;
            }
            return dt;
        }
        #endregion

        #region Get Configuration
        public DataTable GetConfiguration(ConfigurationModel ConfigurationData, out bool status)
        {
            DataTable dt = new DataTable();

            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(ConfigurationData);
            string spName = "public.\"spgetconfigurationdata\"";
            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_identificationcode, :p_param1, 'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, ConfigurationData.IdentificationCode);
                    dbConnection.AddInParameter(dbCommand, "p_param1", NpgsqlDbType.Text, ConfigurationData.param1);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
                    }
                }
            }
            catch (Exception ex)
            {
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
                status = false;
            }
            return dt;
        }
        #endregion

        #region Update Configuration
        public DataTable UpdateConfiguration(ConfigurationModel ConfigurationData, out bool status)
        {
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            DataTable dt = new DataTable();
            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(ConfigurationData);
            string spName = "public.\"spupdateconfigurationdata\"";
            try
            {
                var configObjectString = JsonConvert.SerializeObject(ConfigurationData.ConfigurationObject);
                var param4String = JsonConvert.SerializeObject(ConfigurationData.param4);
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_identificationcode, :p_notificationtype, :p_configurationobject, :param1, :param2, :param3, :param4, 'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, ConfigurationData.IdentificationCode);
                    dbConnection.AddInParameter(dbCommand, "p_notificationtype", NpgsqlDbType.Text, ConfigurationData.NotificationType);
                    dbConnection.AddInParameter(dbCommand, "p_configurationobject", NpgsqlDbType.Json, configObjectString);
                    dbConnection.AddInParameter(dbCommand, "param1", NpgsqlDbType.Text, ConfigurationData.param1);
                    dbConnection.AddInParameter(dbCommand, "param2", NpgsqlDbType.Text, ConfigurationData.param2);
                    dbConnection.AddInParameter(dbCommand, "param3", NpgsqlDbType.Text, ConfigurationData.param3);
                    dbConnection.AddInParameter(dbCommand, "param4", NpgsqlDbType.Json, param4String);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
                        // to send data in Transaction log
                        CDA.Transactionlog(page, Operation, jstring.ToString(), ConfigurationData.IdentificationCode.ToString());
                    }
                }
            }
            catch (Exception ex)
            {             
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
                status = false;
            }
            return dt;
        }
        #endregion

        #region Delete Configuration
        public DataTable DeleteConfiguration(ConfigurationModel ConfigurationData, out bool status)
        {
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            DataTable dt = new DataTable();
            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(ConfigurationData);
            string spName = "public.\"spdeleteconfigurationdata\"";
            try
            {
                var param4String = JsonConvert.SerializeObject(ConfigurationData.param4);
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_identificationcode, :param1, :param2, :param3, :param4, 'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, ConfigurationData.IdentificationCode);
                    dbConnection.AddInParameter(dbCommand, "param1", NpgsqlDbType.Text, ConfigurationData.param1);
                    dbConnection.AddInParameter(dbCommand, "param2", NpgsqlDbType.Text, ConfigurationData.param2);
                    dbConnection.AddInParameter(dbCommand, "param3", NpgsqlDbType.Text, ConfigurationData.param3);
                    dbConnection.AddInParameter(dbCommand, "param4", NpgsqlDbType.Json, param4String);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
                        // to send data in Transaction log
                        CDA.Transactionlog(page, Operation, jstring.ToString(), ConfigurationData.IdentificationCode.ToString());
                     }
                }
            }
            catch (Exception ex)
            {              
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
                status = false;
            }
            return dt;
        }
        #endregion
    }
}
