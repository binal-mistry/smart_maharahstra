using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class GenderListModel
    {
        public int id { get; set; }
        public string gendertype { get; set; }
    }

    public enum Gender
    {
        Male = 1,
        Female = 2
    }
}
