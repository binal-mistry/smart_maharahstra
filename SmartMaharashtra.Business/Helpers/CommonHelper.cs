using SmartMaharashtra.Business.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace SmartMaharashtra.Business.Helpers
{
    public static class CommonHelper
    {
        public static string ReturnURL(string striFileName)
        {
            string ReturnFilePath = string.Empty;
            try
            {

                foreach (var item in striFileName.Split(','))
                {
#if DEBUG
                    string fileFolder = Constant.siteConfiguration.SiteURLLocal;
#else
                    string fileFolder = Constant.siteConfiguration.SiteURLLive;
#endif

                    string fullpath = Path.Combine((fileFolder == null ? "" : fileFolder), (item == null ? "" : item));
                    ReturnFilePath += fullpath + ",";
                }

                if (ReturnFilePath != null)
                {
                    ReturnFilePath = ReturnFilePath.Remove(ReturnFilePath.Length - 1);
                }
                return ReturnFilePath;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public static int? isNullInt(int? Parameter)
        {
            return (string.IsNullOrEmpty(Convert.ToString(Parameter)) == true ? 0 : Parameter);
        }
        public static string isNullMultiInt(List<int> Parameter)
        {
            if (Parameter.Count >= 1)
            {
                var strdata = String.Join(",", (Parameter));
                return strdata;
            }
            return "0";
        }
        public static string isNullString(string Parameter)
        {
            return (string.IsNullOrEmpty(Convert.ToString(Parameter)) == true ? "'0'" : "'" + Parameter + "'");
            //return (string.IsNullOrEmpty(Convert.ToString(Parameter)) == true ? "''" : "'" + Parameter + "'");

        }

        public static string isNullStringCheck(string Parameter)
        {
            return (string.IsNullOrEmpty(Convert.ToString(Parameter)) == true ? "" : "" + Parameter + "");
            //return (string.IsNullOrEmpty(Convert.ToString(Parameter)) == true ? "''" : "'" + Parameter + "'");

        }

        public static string isEmptyString(string Parameter)
        {
            return (string.IsNullOrEmpty(Convert.ToString(Parameter)) == true ? "''" : "'" + Parameter + "'");
            //return (string.IsNullOrEmpty(Convert.ToString(Parameter)) == true ? "''" : "'" + Parameter + "'");

        }

    }
}
