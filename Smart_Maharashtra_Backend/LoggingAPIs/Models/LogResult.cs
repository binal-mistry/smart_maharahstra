using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace LoggingAPIs.Models
{
    public class LogResult
    {
        public string _index { get; set; }
        public string _type { get; set; }
        public string _id { get; set; }
        public int _version { get; set; }
        public string Page { get; set; }
        public string _seq_no { get; set; }
        public string _primary_term { get; set; }
        public object RecordChange { get; set; }
        public object Parameter1 { get; set; }
        public string Parameter2 { get; set; }
        public string Parameter3 { get; set; }
        public string Parameter4 { get; set; }
        public string LoginSessionBoolean { get; set; }
        public string ErrorStacktrace { get; set; }

        public _Shards _shards { get; set; }


        public class _Shards
        {
            public string total { get; set; }
            public string successful { get; set; }

            public string failed { get; set; }

        }

    }

   
}
