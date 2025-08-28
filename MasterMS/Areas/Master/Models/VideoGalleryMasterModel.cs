using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class VideoGalleryMasterModel
    {
        public Int64 id { get; set; }
        public string galleryVideo { get; set; }
        public string galleryVideolocal { get; set; }
        public string sectionTitle { get; set; }
        public string sectionTitleLocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public int? sequence { get; set; }
        public bool? isenable { get; set; }
    }
}
