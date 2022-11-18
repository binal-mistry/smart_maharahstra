using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.AuditTrail.Model
{

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class Client
    {
        public string clientID { get; set; }
        public int menuID { get; set; }
        public int parentMenuID { get; set; }
        public bool isParent { get; set; }
        public string menuName { get; set; }
        public bool isClientMenu { get; set; }
        public string url { get; set; }
        public string imgUrl { get; set; }
        public int displaySeqNo { get; set; }
    }

    public class ClientList
    {
        public List<Client> Client { get; set; }
    }



}
