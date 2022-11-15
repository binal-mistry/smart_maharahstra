using AlertNotificationAPIs.Base;
using AlertNotificationAPIs.Model;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Nancy.Json;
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

namespace AlertNotificationAPIs.DataAcessLayer
{
    public class TemplateDataAccess
    {
        private DataSet ds;
        private BaseDataAccess dbConnection;
        string page = "Template";
        CommanDataAccess CDA = new CommanDataAccess();
       

        #region Get Template
        public DataTable GetTemplate(TemplateModel TemplateData, out bool status)
        {
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            DataTable dt = new DataTable();

            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(TemplateData);
            string spName = "public.\"spgettemplatedata\"";
            try
            {
                

                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_templateidentification,:p_identificationcode,'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_templateidentification", NpgsqlDbType.Integer, TemplateData.TemplateIdentification);
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, TemplateData.IdentificationCode);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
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

        #region Create Template
        public DataTable CreateTemplate(TemplateModel TemplateData, out bool status)
        {
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            DataTable dt = new DataTable();
            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(TemplateData);
            string spName = "public.\"spaddtemplatedata\"";
            try
            {
                var dataString = JsonConvert.SerializeObject(TemplateData.TemplateBody);
                var param4String = JsonConvert.SerializeObject(TemplateData.param4);
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_identificationcode, :p_templatename, :p_templatebody, :param1, :param2, :param3, :param4, 'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, TemplateData.IdentificationCode);
                    dbConnection.AddInParameter(dbCommand, "p_templatename", NpgsqlDbType.Text, TemplateData.TemplateName);
                    dbConnection.AddInParameter(dbCommand, "p_templatebody", NpgsqlDbType.Json, dataString);
                    dbConnection.AddInParameter(dbCommand, "param1", NpgsqlDbType.Text, TemplateData.param1);
                    dbConnection.AddInParameter(dbCommand, "param2", NpgsqlDbType.Text, TemplateData.param2);
                    dbConnection.AddInParameter(dbCommand, "param3", NpgsqlDbType.Text, TemplateData.param3);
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
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
                status = false;
            }
            return dt;
        }
        #endregion

        #region Update Template
        public DataTable UpdateTemplate(TemplateModel TemplateData, out bool status)
        {
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            DataTable dt = new DataTable();
            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(TemplateData);
            string spName = "public.\"spupdatetemplatedata\"";
            try
            {
                var dataString = JsonConvert.SerializeObject(TemplateData.TemplateBody);
                var param4String = JsonConvert.SerializeObject(TemplateData.param4);
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_templateidentification, :p_identificationcode, :p_templatename, :p_TemplateBody, :param1, :param2, :param3, :param4, 'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_templateidentification", NpgsqlDbType.Integer, TemplateData.TemplateIdentification);
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, TemplateData.IdentificationCode);
                    dbConnection.AddInParameter(dbCommand, "p_templatename", NpgsqlDbType.Text, TemplateData.TemplateName);
                    dbConnection.AddInParameter(dbCommand, "p_TemplateBody", NpgsqlDbType.Json, dataString);
                    dbConnection.AddInParameter(dbCommand, "param1", NpgsqlDbType.Text, TemplateData.param1);
                    dbConnection.AddInParameter(dbCommand, "param2", NpgsqlDbType.Text, TemplateData.param2);
                    dbConnection.AddInParameter(dbCommand, "param3", NpgsqlDbType.Text, TemplateData.param3);
                    dbConnection.AddInParameter(dbCommand, "param4", NpgsqlDbType.Json, param4String);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
                        // to send data in Transaction log
                        CDA.Transactionlog(page, Operation, jstring.ToString(), TemplateData.TemplateIdentification.ToString());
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

        #region Delete Template
        public DataTable DeleteTemplate(TemplateModel TemplateData, out bool status)
        {
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            DataTable dt = new DataTable();
            ds = new DataSet();
            status = true;
            dbConnection = new BaseDataAccess();
            var jstring = JsonConvert.SerializeObject(TemplateData);
            string spName = "public.\"spdeletetemplatedata\"";
            try
            {
                var param4String = JsonConvert.SerializeObject(TemplateData.param4);
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_templateidentification,:p_identificationcode, :param1, :param2, :param3, :param4, 'ref1'); FETCH ALL IN \"ref1\";"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_templateidentification", NpgsqlDbType.Integer, TemplateData.TemplateIdentification);
                    dbConnection.AddInParameter(dbCommand, "p_identificationcode", NpgsqlDbType.Integer, TemplateData.IdentificationCode);
                    dbConnection.AddInParameter(dbCommand, "param1", NpgsqlDbType.Text, TemplateData.param1);
                    dbConnection.AddInParameter(dbCommand, "param2", NpgsqlDbType.Text, TemplateData.param2);
                    dbConnection.AddInParameter(dbCommand, "param3", NpgsqlDbType.Text, TemplateData.param3);
                    dbConnection.AddInParameter(dbCommand, "param4", NpgsqlDbType.Json, param4String);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
                        // to send data in Transaction log
                        CDA.Transactionlog(page, Operation, jstring.ToString() , TemplateData.TemplateIdentification.ToString());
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
