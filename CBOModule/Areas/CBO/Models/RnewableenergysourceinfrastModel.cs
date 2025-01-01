using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class RnewableenergysourceinfrastModel
    {
        public int id { get; set; }
        public string cbouserid { get; set; }
        public int yearid { get; set; }
        public int monthid { get; set; }
        public int nameofpiu { get; set; }
        public int approvedsubjectid { get; set; }
        public string nameofcbo { get; set; }
        public int typeofcbo { get; set; }
        public int categoryinfrastructureid { get; set; }
        public int typeofconstructionid { get; set; }
        public decimal electricityconsumerbillnocbo { get; set; }
        public decimal monthlyelectricityconsumption { get; set; }
        public decimal capacityofsolarpanel { get; set; }
        public decimal monthlysolarenergyconsumption { get; set; }
        public decimal surpluselectricitygeneratedthroughsolarpanels { get; set; }
        public decimal approxcostsavedthroughsolargeneration { get; set; }      
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
        public string modifiedon { get; set; }
    }

    public class RnewableenergysourceinfrastModelNew
    {
        public int? id { get; set; }
        public string cbouserid { get; set; }
        public int? yearid { get; set; }
        public int? monthid { get; set; }
        public int? nameofpiu { get; set; }
        public int? approvedsubjectid { get; set; }
        public string nameofcbo { get; set; }
        public int? typeofcbo { get; set; }
        public string membersorshareholders { get; set; }
        public string subprojectapprovedundertheproject { get; set; }
        public int? typeofconstructionid { get; set; }
        public decimal? electricityconsumerbillnocbo { get; set; }
        public decimal? monthlyelectricityconsumption { get; set; }
        public decimal? capacityofsolarpanel { get; set; }
        public decimal? monthlysolarenergyconsumption { get; set; }
        public bool? isactive { get; set; }
        public bool? iseditable { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
        public string modifiedon { get; set; }
    }
}
