using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class DetailsBoardMemebersModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public List<DetailsBoardMemebersdatalist> detailsBoardMemebersdatalists { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
    }

    public class DetailsBoardMemebersdatalist
    {
        public int boardmemebersmasterid { get; set; }
        public string bodname { get; set; }
        public bool gender { get; set; }
        public int socialcategoryid { get; set; }
        public string landholding { get; set; }
        public string designation { get; set; }
        public string education { get; set; }
        public string pannumber { get; set; }
        public string aadharnumber { get; set; }
        public string contactnumber { get; set; }
        public bool isactive { get; set; }
        public string cbonumber { get; set; }
        public string socialcategory { get; set; }
    }
}
