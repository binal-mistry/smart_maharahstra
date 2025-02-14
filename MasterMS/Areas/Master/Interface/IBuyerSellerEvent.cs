using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface IBuyerSellerEvent
    {
        Result<DataTable> SaveBuyerSellerEventData(BuyerSellerEventModel obj);
        Result<DataTable> DeleteBuyerSellerEvent(BuyerSellerEventModel obj);
        Result<string> GetBuyerSellerEventDetail(BuyerSellerEventModel obj);
        Result<string> GetCropwiseBuyerSellerReportData(BuyerSellerEventModel obj);
        Result<string> GetDistrictwiseBuyerSellerReportData(BuyerSellerEventModel obj);
        Result<string> GetCompleteEventDetail(BuyerSellerEventModel obj);
        Result<DataTable> SaveCompleteEventData(BuyerSellerEventModel obj);
        Result<DataTable> RemoveCompleteEventDetail(CompleteEvenetModel obj);
        Result<string> GetNameOfFpc();
        Result<string> GetSellerCboBasicDetails(string cbocode);
        Result<DataTable> SaveSellerRegistrationDetail(SellerRegistrationModel obj);
        Result<DataTable> SaveBuyerRegistrationDetail(BuyerSellerRegistrationModel obj);
        Result<string> GetBuyerSellerQuater();
    }
}
