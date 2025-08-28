using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class EventDetailModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string title { get; set; }
        public string titlelocal { get; set; }
        public string description { get; set; }
        public string descriptionlocal { get; set; }
        public string location { get; set; }
        public string locationlocal { get; set; }
        public string datetime { get; set; }
        public string url { get; set; }
        public bool? isenable { get; set; }
    }

    public class EventDetailsMobileModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string location { get; set; }
        public string datetime { get; set; }
    }

    public class WorkshopTrainingDetailsMobileModel
    {
        public int id { get; set; }
        public string subject { get; set; }
        public string datetime { get; set; }
    }

    public class EventTraningDetails
    {
        public int eventid { get; set; }
        public int trainingid { get; set; }
        public string title { get; set; }
        public string location { get; set; }
        public string datetime { get; set; }
    }

    public class versionDetails
    {
        public int id { get; set; }
        public string androidversion { get; set; }
        public bool isandroidforceupdate { get; set; }
        public string iosversion { get; set; }
        public bool isiosforceupdate { get; set; }
    }
}
