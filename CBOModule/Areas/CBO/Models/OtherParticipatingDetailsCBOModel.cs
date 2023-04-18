using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class OtherParticipatingDetailsCBOModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public string agencyname { get; set; }
        public string address { get; set; }
        public string contactperson { get; set; }
        public string contactno { get; set; }
        public string totalnumbermembersshareholders { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
    }
}
