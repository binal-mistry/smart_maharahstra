using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class FPPSectionFive
    {
    }
    public class CommonBudgetModel
    {
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public List<SubProjectBudgetModel> SubProjectBudgetModel { get; set; }
    }
    public class CommonFinanceModel
    {
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public List<SubProjectFinanceModel> SubProjectFinanceModel { get; set; }
    }
    public class SubProjectBudgetModel
    {
        public int? Id { get; set; }
        public int? Proposedcomponentid { get; set; }
        public string Proposedcomponent { get; set; }
        public string Unit { get; set; }
        public Double? Unitrate { get; set; }
        public int? Totalunit { get; set; }
        public Double? Totalamount { get; set; }
        public bool? isactive { get; set; }
        public string CBONumber { get; set; }
    }
    public class SubProjectFinanceModel
    {
        public int? Id { get; set; }
        public int? Componentid { get; set; }
        public string Component { get; set; }
        public Double? Amount { get; set; }
        public Double? Contribution { get; set; }
    }
    public class SubProjectFinanceIndocatorModel
    {
        public int? Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public Double? Returnoncapital { get; set; }
        public Double? Netpresentvalue { get; set; }
        public Double? Internalrateofreturn { get; set; }
        public string Paybackperiod { get; set; }
        public string Breakevenpoint { get; set; }
        public string Debtservice { get; set; }
        public string Sensitivityanalysis { get; set; }
    }
}
