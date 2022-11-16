using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace LoggingAPIs.Models
{
    public class Log
    {
        public int UserId { get; set; }

        ///public string UserName { get; set; }
        public string DomainName { get; set; }
        public string ClientName { get; set; }

        public string Module { get; set; }
        public string Page { get; set; }
        public string Operation { get; set; }
        public DateTime DateTime { get; set; }
        public string DateTime1 { get; set; }

        public object RecordChange { get; set; }
        public object Parameter1 { get; set; }
        public string Parameter2 { get; set; }
        public string Parameter3 { get; set; }
        public string Parameter4 { get; set; }
        public string LoginSessionBoolean { get; set; }
        public string ErrorStacktrace { get; set; }
        public string ErrorMessage { get; set; }

        public DateTime DateTimetest { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime AddedDatetime { get; set; }

    }

   
}
