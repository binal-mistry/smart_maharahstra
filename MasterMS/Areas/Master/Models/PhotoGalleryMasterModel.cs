using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class PhotoGalleryMasterModel
    {
        public Int64 id { get; set; }
        public string galleryImage { get; set; }
        public string galleryImagelocal { get; set; }
        public string sectionTitle { get; set; }
        public string sectionTitleLocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public int? sequence { get; set; }
        public bool? isenable { get; set; }
    }
}
