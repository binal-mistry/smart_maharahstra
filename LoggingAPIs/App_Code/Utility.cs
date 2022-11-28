using System;
using Microsoft.AspNetCore.Http;
using LoggingAPIs.DataAcessLayer;
using System.Diagnostics;

namespace LoggingAPIs
{
    public static class Utility
    {

        /// <summary>
        /// Insert Error and it's details inside database.
        /// </summary>
        /// <param name="pageID">PageID based on value of object Enums.Pages type.</param>
        /// <param name="ex">Exception Object</param>
        /// <returns>True / False</returns>
        public static bool LogError(string pagename, Exception ex, string methodName)
        {
            try
            {
                clsErrorLogs errorLogs = new clsErrorLogs();
                errorLogs.LogError(1, null, ex.StackTrace, string.Format("{0}-{1}", pagename, methodName), ex.InnerException != null ? ex.InnerException.ToString() : ex.Message);
                return true;
            }
            //DB INSERT WITH EXECUTE NON QUERY
            catch(Exception e)
            {
                string eas = e.Message;
                return false;
            }
        }
        /// <summary>
        /// Return line number from the exception object.
        /// </summary>
        /// <param name="ex">Exception Object</param>
        /// <returns>Line Number as Integer</returns>
        public static int GetExceptionLineNumber(Exception ex)
        {
            try
            {
                return new StackTrace(ex, true).GetFrame(0).GetFileLineNumber();
            }
            catch
            {
                return 0;
            }
        }
    }
    }

