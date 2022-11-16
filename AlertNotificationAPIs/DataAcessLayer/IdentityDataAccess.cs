using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Npgsql;
using AlertNotificationAPIs.Base;
using System.Data;
using System.Data.Common;
using AlertNotificationAPIs.Model;
using NpgsqlTypes;
using Nancy.Json;
using System.Net;
using System.Text;

namespace AlertNotificationAPIs.DataAcessLayer
{
    public class IdentityDataAccess
    {
        //comman work to be written
        #region Common Properties
       
        BaseDataAccess dbConnection; // for database connection       
        //NpgsqlCommand dbCmd = new NpgsqlCommand();  // for postresg command 
        string page = "Identity";
        CommanDataAccess CDA = new CommanDataAccess();
        #endregion

        #region DataAccess Methods

        public DataTable GetIdentity(IdentityModel p_json, out bool status)
        {
            DataSet ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(p_json);
            string spName = "public.\"spgetidentity\"";
            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_identificationcode,'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, p_json.identificationcode);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);
                    if (ds != null)
                    {
                        return ds.Tables[1];
                    }                    
                }
            }
            catch (Exception ex)
            {
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
                status = false;
            }
            return ds.Tables[1];
        }

        public DataTable DeleteIdentity(IdentityModel identitydata, out bool status)
        {
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(identitydata);
            string spName = "public.\"spdeleteidentity\"";

            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_identificationcode,:p_createdby,'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, identitydata.identificationcode);
                    // dbConnection.AddInParameter(dbCommand, "p_createdby", NpgsqlDbType.Integer, identitydata.createdby);
                    dbConnection.AddInParameter(dbCommand, "p_createdby", NpgsqlDbType.Integer,1);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables[1].Rows.Count > 0)
                    {
                        dt= ds.Tables[1];
                        // to send data in Transaction log
                        CDA.Transactionlog(page, Operation, jstring.ToString(), identitydata.identificationcode.ToString());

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


        public DataTable CreateIdentity(IdentityModel p_json, out bool status)
        {

            DataSet ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(p_json);
            string spName = "public.\"spcreateidentity\"";

            var p_param4 = JsonConvert.SerializeObject(p_json.param4);

            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_modulename,:p_createdby,:p_param1,:p_param2,:p_param3,:p_param4,'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_modulename", NpgsqlDbType.Varchar, p_json.modulename);
                    //dbConnection.AddInParameter(dbCommand, "p_createdby", NpgsqlDbType.Integer, p_json.createdby);
                    dbConnection.AddInParameter(dbCommand, "p_createdby", NpgsqlDbType.Integer, 1);
                    dbConnection.AddInParameter(dbCommand, "p_param1", NpgsqlDbType.Text, p_json.param1);
                    dbConnection.AddInParameter(dbCommand, "p_param2", NpgsqlDbType.Text, p_json.param2);
                    dbConnection.AddInParameter(dbCommand, "p_param3", NpgsqlDbType.Text, p_json.param3);
                    dbConnection.AddInParameter(dbCommand, "p_param4", NpgsqlDbType.Json, p_param4);
                    // dbConnection.AddInParameter(dbCommand, "modetype", NpgsqlDbType.Varchar, modetype);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables[1].Rows.Count > 0)
                    {
                        return ds.Tables[1];
                    }
                }
            }
            catch (Exception ex)
            {
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
                status = false;
            }
            return ds.Tables[1];
        }
       

        public DataTable UpdateIdentity(IdentityModel identitydata, out bool status)
        {
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var p_param4 = JsonConvert.SerializeObject(identitydata.param4);
            var jstring = JsonConvert.SerializeObject(identitydata);
            string spName = "public.\"spupdateidentity\"";
            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_identificationcode,:p_modulename,:p_createdby,:p_param1, :p_param2, :p_param3, :p_param4,'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, identitydata.identificationcode);
                    dbConnection.AddInParameter(dbCommand, "p_modulename", NpgsqlDbType.Text, identitydata.modulename);
                    //dbConnection.AddInParameter(dbCommand, "p_createdby", NpgsqlDbType.Integer, identitydata.createdby);
                    dbConnection.AddInParameter(dbCommand, "p_createdby", NpgsqlDbType.Integer, 1);
                    dbConnection.AddInParameter(dbCommand, "p_param1", NpgsqlDbType.Text, identitydata.param1);
                    dbConnection.AddInParameter(dbCommand, "p_param2", NpgsqlDbType.Text, identitydata.param2);
                    dbConnection.AddInParameter(dbCommand, "p_param3", NpgsqlDbType.Text, identitydata.param3);
                    dbConnection.AddInParameter(dbCommand, "p_param4", NpgsqlDbType.Json,p_param4);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);
                    if (ds != null && ds.Tables[1].Rows.Count > 0)
                    {
                        dt= ds.Tables[1];
                        // to send data in Transaction log
                        CDA.Transactionlog(page, Operation, jstring.ToString(), identitydata.identificationcode.ToString());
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
