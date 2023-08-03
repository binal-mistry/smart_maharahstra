using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class GHGEmissionsAgriValueChainModel
    {
        public int id { get; set; }
        public string cbouserid { get; set; }
        public int yearid { get; set; }
        public int monthid { get; set; }
        public int nameofpiu { get; set; }
        public int approvedsubjectid { get; set; }
        public string nameofcbo { get; set; }
        public int typeofcbo { get; set; }
        public int targetcrop { get; set; }
        public int methodadopted { get; set; }
        public decimal areaunderproduction { get; set; }
        public int tillagepracticesadopted { get; set; }
        public decimal averagequantityproduced { get; set; }
        public int irrigationtype { get; set; }
        public int sourceirrrigation { get; set; }
        public decimal averagewaterrequirement { get; set; }
        public int methodplantprotection { get; set; }
        public int typeofmeasureadopted { get; set; }
        public string nameoftheinputmethod { get; set; }
        public string nameofthetargetpest { get; set; }
        public decimal frequencyofattack { get; set; }
        public int chemicalmethod { get; set; }
        public decimal quantityapplied { get; set; }
        public decimal price { get; set; }
        public decimal mrl { get; set; }
        public int fertilizerType { get; set; }
        public string nameofthefertilizer { get; set; }
        public decimal quantityapplied1 { get; set; }
        public decimal price1 { get; set; }
        public int soilhealthcard { get; set; }

        public int fertigationdoneasperSoilHealthCard { get; set; }
        public int agricultureEquipment { get; set; }
        public int energyequipment { get; set; }
        public decimal quantityofenergy { get; set; }
        public int typeofWasteGenerated { get; set; }
        public decimal quantityproduced { get; set; }
        public int reusedonfield { get; set; }
        public int purposereuse { get; set; }
        public string disposalmethod { get; set; }
        public int postHarvestActivity { get; set; }
        public decimal dieselpetrolconsumed { get; set; }
        public decimal electricityconsumed { get; set; }
        public int sourceofElectricity { get; set; }
        public int purposetransportation { get; set; }
        public int modeofTransportation { get; set; }
        public decimal averagedistancetravelled { get; set; }
        public int typeofFuel { get; set; }
        public decimal quantityoffuelused { get; set; }
        public decimal averagepriceofthefuel { get; set; }
        public int processingActivity { get; set; }
        public string storageinformation { get; set; }

        public decimal dayinstorage { get; set; }
        public decimal totalvolume { get; set; }
        public decimal oilconsumed { get; set; }
        public decimal electricityconsumedin { get; set; }

        public string nameofthemachinery { get; set; }
        public decimal electricityconsumed1 { get; set; }
        public int waterUsedforProcessing { get; set; }
        public int sourceofElectricityprocessactivity { get; set; }
        public decimal quantityofwasteproduced { get; set; }
        public decimal quantityofwastewaterproducedinprocessingactivities { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
        public string modifiedon { get; set; }
    }
}
