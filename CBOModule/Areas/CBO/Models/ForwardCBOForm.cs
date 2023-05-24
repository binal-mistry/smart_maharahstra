using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ForwardCBOForm
    {
        public int formId { get; set; }
        public long cboUserFormMasterId { get; set; }
        public string userId { get; set; }
        public string cboUserId { get; set; }
        public int districtId { get; set; }
    }
}
