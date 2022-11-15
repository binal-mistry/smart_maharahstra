using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using MasterMS.Areas.Classes;

namespace MasterMS.Areas.Master.Models
{
    public class DepartmentMasterModel : CommonModel
    {
        public long? orgid { get; set; }
        public long? departmentid { get; set; }
        public string departmentname { get; set; }
        public string departmentremarks { get; set; }
        public string costcentercode { get; set; }
    }
}
