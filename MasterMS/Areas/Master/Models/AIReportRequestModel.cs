using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class AIReportRequestModel
    {
        [Required]
        [StringLength(1000, MinimumLength = 3)]
        public string Question { get; set; }

        // Optional district filter.
        // Use the same value format as the database district column.
        public string District { get; set; }
    }
}
