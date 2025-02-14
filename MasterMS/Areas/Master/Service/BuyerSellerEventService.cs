using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Models;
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
    public class BuyerSellerEventService : IBuyerSellerEvent
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public BuyerSellerEventService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
        }

        public Result<DataTable> DeleteBuyerSellerEvent(BuyerSellerEventModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbuyersellereventdata", param);
            return resultList;
        }

        public Result<string> GetBuyerSellerEventDetail(BuyerSellerEventModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if(obj.userid != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            var resultList = ResultList.SelectResult("masterms.fnbuyersellereventdata", param);
            return resultList;
        }

        public Result<string> GetCropwiseBuyerSellerReportData(BuyerSellerEventModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
            var resultList = ResultList.SelectResult("masterms.fncropwiswbuyersellereventdata", param);
            return resultList;
        }

        public Result<string> GetDistrictwiseBuyerSellerReportData(BuyerSellerEventModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
            var resultList = ResultList.SelectResult("masterms.fndistrictwiswbuyersellereventdata", param);
            return resultList;
        }

        public Result<string> GetCompleteEventDetail(BuyerSellerEventModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_completeeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.completeeventid));
            var resultList = ResultList.SelectResult("masterms.fnbuyersellereventdata", param);
            return resultList;
        }        

        public Result<DataTable> SaveBuyerSellerEventData(BuyerSellerEventModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@datajson_buyersellereventdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbuyersellereventdata", param);
            return resultList;
        }

        public Result<DataTable> SaveCompleteEventData(BuyerSellerEventModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@datajson_buyersellercompleteeventdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.completeEventDetails)));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbuyersellereventdata", param);
            return resultList;
        }

        public Result<DataTable> RemoveCompleteEventDetail(CompleteEvenetModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_completeeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventmasterid));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbuyersellereventdata", param);
            return resultList;
        }

        public Result<string> GetNameOfFpc()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            var resultList = ResultList.SelectResult("masterms.fnsellerregistrationdata", param);
            return resultList;
        }
        public Result<string> GetSellerCboBasicDetails(string cbocode)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, cbocode));

            var resultList = ResultList.SelectResult("masterms.fnsellerregistrationdata", param);
            return resultList;
        }
        public Result<DataTable> SaveSellerRegistrationDetail(SellerRegistrationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@datajson_sellerregistrationdata", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.sellerRegistrationDetail)));
            param.Add(_baseRepository.PrepareCommand("@datajson_sellermonthwisequantitydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.sellermonthwisequantitydetails)));
            param.Add(_baseRepository.PrepareCommand("@datajson_sellertradingqtydata", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.tradingQuantityModel)));
            param.Add(_baseRepository.PrepareCommand("@datajson_sellersoldqtydata", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.soldQuantityModel)));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsellerregistrationdata", param);
            return resultList;
        }


        public Result<DataTable> SaveBuyerRegistrationDetail(BuyerSellerRegistrationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@datajson_buyerregistrationdata", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.BuyerRegistrationModel)));
            param.Add(_baseRepository.PrepareCommand("@datajson_monthwisequantitydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.monthwisequantitydetail)));
            param.Add(_baseRepository.PrepareCommand("@datajson_procurementpolicydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.ProcurementPolicyModel)));
            param.Add(_baseRepository.PrepareCommand("@datajson_buyertradingqtydata", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.TradingQuantityModel)));
            //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fninsertbuyersellerregistrationdata", param);
            return resultList;
        }

        public Result<string> GetBuyerSellerQuater()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            var resultList = ResultList.SelectResult("masterms.fnsellerregistrationdata", param);
            return resultList;
        }
    }
}
