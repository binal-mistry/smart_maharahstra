using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class DetailsAgroProduceAggregatedSoldByCBOModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public string processor { get; set; }
        public string exporter { get; set; }
        public string organizedretailchain { get; set; }
        public string directmarketinglicensedmlholder { get; set; }
        public string otherspecify { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
    }
}
