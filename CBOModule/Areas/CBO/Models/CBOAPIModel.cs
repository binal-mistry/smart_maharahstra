using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOAPIModel
    {
        public int check { get; set; }
        public string UserId { get; set; }

        public string CBOUniqueCode { get; set; }
        public int CBOMasterTypeId { get; set; }

        public string CBOName { get; set; }
        public int CBOType { get; set; }
        public int PromotedBy { get; set; }
        public string CommunicationAddress { get; set; }
        public int ComDistrictdId { get; set; }
        public int ComTalukaId { get; set; }
        public int ComVillageId { get; set; }
        public string ComPincode { get; set; }

        public string AddressPerRegistration { get; set; }
        public int RegDistrictdId { get; set; }
        public int RegTalukaId { get; set; }
        public int RegVillageId { get; set; }
        public string RegPincode { get; set; }

        public string RDFirstName { get; set; }
        public string RDMiddleName { get; set; }
        public string RDLastName{ get; set; }
        public string RDAddress { get; set; }
        public int RDDistrictId{ get; set; }
        public int RDTalukaId{ get; set; }
        public int RDVillageId{ get; set; }
        public string RDPincode { get; set; }
        public string RDMobileNo { get; set; }
        public string RDEmailId { get; set; }
    
        public string CEOFirstName { get; set; }
        public string CEOMiddleName { get; set; }
        public string CEOLastName { get; set; }
        public string CEOAddress { get; set; }
        public int CEODistrictId{ get; set; }
        public int CEOTalukaId{ get; set; }
        public int CEOVillageId{ get; set; }
        public string CEOPincode { get; set; }
        public string CEOMobileNo { get; set; }
        public string CEOEmailId { get; set; }
        public int RegisteredCommunityOrg { get; set; }
        public int? GovAgencyId { get; set; }
        public string RegistrationDate { get; set; }
        public string RegistrationNo { get; set; }
        public string RegistrationCertificate { get; set; }
        public int ShareCapital { get; set; }

        public string ProductionChallengeProblem { get; set; }
        public string PostProductionChallengeProblem { get; set; }
        public string MarketChallengeProblem { get; set; }
        public string FinanceChallengeProblem { get; set; }
        public bool? F1ProvidedInfoStatus { get; set; }
    
        // All Format 1 Forms
        public List<SharholderModel> ShareholderForm { get; set; }

        public List<SharholderDetailModel> ShareholderDetailsForm { get; set; }
        public List<SharholderDetailModel> NonShareholderDetailsForm { get; set; }

        public string CBOBODForm { get; set; }
        public List<CBOFinancialDetailModel> CBOFinancialDetailsForm { get; set; }
        public string AnnualGeneralMeetingForm { get; set; }

        public string CropProductionShareholderForm { get; set; }
        public string CropProductionNonShareholderForm { get; set; }

        public string MarketableAggregationShareholdersForm { get; set; }
        public string MarketableAggregationNonShareholdersForm { get; set; }

        public string MovableImmovableAssetsForm { get; set; }

        public string MajorCommoditiesForm1 { get; set; }
        public string MajorCommoditiesForm2 { get; set; }
        public string MajorCommoditiesForm3 { get; set; }
        // All Format 1 Forms
    }

    public class SharholderModel
    {
        public int? Srno {get; set;}
        public string Year {get; set;}
        public double? TotalShareholders {get; set;}
        public double? TotalNonShareholders {get; set;}
    }

    public class SharholderDetailModel
    {
        public int ShareholderType { get; set; }
        public double? BeneficiariesOfCBO { get; set; }
        public double? LandHoldingMarginal { get; set; }
        public double? LandHoldingSmall { get; set; }
        public double? LandHoldingLarge { get; set; }
        public int? LandHoldingLess { get; set; }
        public int? Male { get; set; }
        public int? Female { get; set; }
        public int? SC { get; set; }
        public int? ST { get; set; }
        public int? NT { get; set; }
        public int? OBC { get; set; }
        public int? Other { get; set; }
        public string? Remarks { get; set; }
    }

    public class CBOFinancialDetailModel
    {
        public int? Id { get; set; }
        public int Srno { get; set; }
        public int? MasterId { get; set; }
        public string CBONumber { get; set; }
        public string Year { get; set; }
        public string TurnoverInLakh { get; set; }
        public string AuditReportBalanceSheet { get; set; }
    }
}
