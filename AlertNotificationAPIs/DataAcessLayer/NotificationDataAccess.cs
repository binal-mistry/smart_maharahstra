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
using Microsoft.Extensions.Configuration;
using Nancy.Json;
using System.Net;
using System.Net.Http;
using System.Text;

namespace AlertNotificationAPIs.DataAcessLayer
{
    public class NotificationDataAccess
    {
        //comman work to be written

        #region Common Properties

        BaseDataAccess dbConnection; // for database connection
        DataSet ds;
        DataTable dt;
        string page = "Notification";
        CommanDataAccess CDA = new CommanDataAccess();
        #endregion


        // define data methods

        #region DataAccess Methods

        // Method to get Notification
        public DataTable GetNotification(string p_Id, out bool status)
        {
            dt = new DataTable();
            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            string spName = "public.\"spgetnotificationstatus\"";
            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_Id,'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_Id", NpgsqlDbType.Text, p_Id);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);
                    if (ds != null && ds.Tables[1].Rows.Count > 0)
                    {
                        dt= ds.Tables[1];
                    }
                }
            }
            catch (Exception ex)
            {             
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(),  ex.Message.ToString(), Operation, p_Id);
                status = false;
            }
           
            return dt;
        }

        // Method to create Notification
        public DataTable CreateNotification(List<NotificationModel> p_json, string modetype, out bool status)
        {          
            ds = new DataSet();
            status = true;
            dt = new DataTable();
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(p_json);
            string spName = "public.\"spcreatenotification\"";

            try
            {
               using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_json,:modetype,'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_json", NpgsqlDbType.Json, jstring);
                    dbConnection.AddInParameter(dbCommand, "modetype", NpgsqlDbType.Varchar, modetype);
                    
                          ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null )
                    {
                        dt = ds.Tables[1];
                        return dt;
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


    }
}
