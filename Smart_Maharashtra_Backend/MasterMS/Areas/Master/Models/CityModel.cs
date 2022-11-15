using MasterMS.Areas.Classes;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class CityModel : CommonModel
    {
        public long? CityId { get; set; }

        public long StateId { get; set; }

        public string StateName { get; set; }

        public string CityName { get; set; }

        [ScaffoldColumn(false)]
        public string Status { get; set; }
    }
}
