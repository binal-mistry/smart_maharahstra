using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class OrgStructureMasterService : IOrgStructureMaster
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public OrgStructureMasterService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }
        public Result<DataTable> GetOrgStructure(List<OrgStructureModel> OrgStructData)
        {
            var jstring = JsonConvert.SerializeObject(OrgStructData);
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@p_action", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 1));
            param.Add(_baseRepository.PrepareCommand("@p_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, jstring));
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.spcrudorganizationstructuremaster", param);
            return resultList;

        }

        public Result<string> GetUserOrgStructure(string userId)
        {

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@p_action", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userId));
            param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

            var resultList = _resultListDI.SelectResult("usermanagement.spcruduserorgstructuremapping", param);
            return resultList;
        }
        public Result<DataTable> CreateUserOrgStructure(UserDomainOrgModel OrgStructData)
        {

            var param = new List<NpgsqlParameter>();
            var orgidlist = string.Join(",", OrgStructData.domainlist[0].orgidlist);
            param.Add(_baseRepository.PrepareCommand("@p_action", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, OrgStructData.userid));
            param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, orgidlist));
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.spcruduserorgstructuremapping", param);
            return resultList;
        }
        public Result<DataTable> UpdateUserOrgStructure(UserDomainOrgModel OrgStructData)
        {
            var param = new List<NpgsqlParameter>();
            var orgidlist = string.Join(",", OrgStructData.domainlist[0].orgidlist);
            param.Add(_baseRepository.PrepareCommand("@p_action", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, OrgStructData.userid));
            param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, orgidlist));
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.spcruduserorgstructuremapping", param);
            return resultList;
        }
        //public Result<DataTable> CreateUserOrgStructure(List<OrgStructureModel> OrgStructData)
        //{
        //    OrgStructData = CheckIsParent(OrgStructData);
        //    var jstring = string.Empty;
        //    for (int i = 0; i < OrgStructData.Count; i++)
        //    {
        //        if (OrgStructData[i].parentseqno == 0)
        //        {
        //            OrgStructData[i].isparent = true;
        //        }
        //        else
        //        {

        //            OrgStructData[i].isparent = false;
        //        }

        //        if (OrgStructData[i].organizationstructureid == 1)
        //        {
        //            jstring = jstring + "," + JsonConvert.SerializeObject(OrgStructData[i]);
        //        }
        //        else
        //        {
        //            jstring = string.Empty;
        //        }
        //    }
        //    //var jstring = JsonConvert.SerializeObject(OrgStructData);
        //    if (jstring != string.Empty)
        //    {
        //        jstring = jstring.Substring(1);
        //        jstring = "[" + jstring + "]";
        //    }
        //    var param = new List<NpgsqlParameter>();

        //    param.Add(_baseRepository.PrepareCommand("@p_action", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 1));
        //    param.Add(_baseRepository.PrepareCommand("@p_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, jstring));
        //    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

        //    var resultList = _resultListDI.InsertUpdateResult("usermanagement.spcrudorganizationstructuremaster", param);
        //    return resultList;

        //}
        //public Result<DataTable> UpdateUserOrgStructure(List<OrgStructureModel> OrgStructData)
        //{
        //    OrgStructData = CheckIsParent(OrgStructData);

        //    var jstring = string.Empty;

        //    for (int i = 0; i < OrgStructData.Count; i++)
        //    {
        //        OrgStructData[i].isparent = true;
        //        if (OrgStructData[i].organizationstructureid != 0)
        //        {
        //            jstring = jstring + "," + JsonConvert.SerializeObject(OrgStructData[i]);
        //        }
        //        else
        //        {
        //            jstring = string.Empty;
        //        }
        //    }
        //    if (jstring != string.Empty)
        //    {
        //        jstring = jstring.Substring(1);
        //        jstring = "[" + jstring + "]";
        //    }
        //    //var jstring = JsonConvert.SerializeObject(OrgStructData);
        //    var param = new List<NpgsqlParameter>();

        //    param.Add(_baseRepository.PrepareCommand("@p_action", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 3));
        //    param.Add(_baseRepository.PrepareCommand("@p_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, jstring));
        //    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

        //    var resultList = _resultListDI.InsertUpdateResult("usermanagement.spcrudorganizationstructuremaster", param);
        //    return resultList;

        //}

        //public List<OrgStructureModel> CheckIsParent(List<OrgStructureModel> OrgStructData)
        //{
        //    List<OrgStructureModel> OrgStructDataFinal = new List<OrgStructureModel>();
        //    List<OrgStructureModel> OrgStructDatacheck = new List<OrgStructureModel>();
        //    OrgStructDatacheck = OrgStructData;

        //    foreach (var x in OrgStructDatacheck)
        //    {

        //        OrgStructureModel orgstructrow = new OrgStructureModel();
        //        orgstructrow.organizationstructureid = x.organizationstructureid;
        //        orgstructrow.organizationstructurename = x.organizationstructurename;
        //        orgstructrow.orglevelno = x.orglevelno;
        //        orgstructrow.boundary = x.boundary;
        //        orgstructrow.seqno = x.seqno;
        //        orgstructrow.parentseqno = x.parentseqno;
        //        orgstructrow.clientid = x.clientid;
        //        orgstructrow.userid = x.userid;
        //        orgstructrow.domainid = x.domainid;
        //        orgstructrow.levelno = x.levelno;
        //        orgstructrow.parentorganizationstructureid = x.parentorganizationstructureid;
        //        if (x.seqno != 0 && OrgStructData.Where(d => d.parentseqno != 0 && d.parentseqno == x.seqno).Count() > 0)
        //        {
        //            orgstructrow.isparent = true;
        //        }
        //        else
        //        {
        //            orgstructrow.isparent = false;
        //        }
        //        orgstructrow.createdby = x.createdby;
        //        orgstructrow.modifiedby = x.modifiedby;

        //        OrgStructDataFinal.Add(orgstructrow);
        //    }

        //    return OrgStructDataFinal;
        //}
    }
}
