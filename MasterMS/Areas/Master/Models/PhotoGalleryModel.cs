using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class PhotoGalleryModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string title { get; set; }
        public string titlelocal { get; set; }
        public string photo { get; set; }
        public string photolocal { get; set; }
        public string datetime { get; set; }
        public bool? isenable { get; set; }
    }
}
