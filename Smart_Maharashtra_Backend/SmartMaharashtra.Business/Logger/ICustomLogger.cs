using SmartMaharashtra.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartMaharashtra.Business.Logger.ELK
{
    public interface ICustomLogger
    {
        public void Errorlog(string page, string stackTrace, string message, string operation, string jString, string UserId = "", string ClientId="", string domainName = "");
        public void Transactionlog(string page, string operation, string jString, string domainName);
        public void AcitivityLog(string page, string operation, string jString, string domainName, string UserId ="", string ClientId ="");

        public void Transactionlog(Log  objlog);


    }
}
