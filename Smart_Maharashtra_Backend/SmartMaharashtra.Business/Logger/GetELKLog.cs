using System;
using System.Collections.Generic;
using System.Text;

namespace SmartMaharashtra.Business.Logger
{
    class GetELKLog
    {

    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class _DateTime
    {
        //public DateTime gte { get; set; }
        //public DateTime lte { get; set; }
        public string gte { get; set; }
        public string lte { get; set; }
    }

    public class _Range
    {
        //public DateTime DateTime { get; set; }
        public _DateTime DateTime { get; set; }
    }

    public class _Must
    {
        public _Range range { get; set; }
    }

    public class _Bool
    {
        public List<_Must> must { get; set; }
    }

    public class _Query
    {
        public _Bool _bool { get; set; }
    }

    public class Root
    {
        public _Query query { get; set; }
        public int size { get; set; }
        public int from { get; set; }
        public List<sort> sort { get; set; }
    }

    public class sort
    {
        public string DateTime { get; set; }
    }



    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class Shards
    {
        public int total { get; set; }
        public int successful { get; set; }
        public int skipped { get; set; }
        public int failed { get; set; }
    }

    public class Total
    {
        public int value { get; set; }
        public string relation { get; set; }
    }

    public class Source
    {
        public int UserId { get; set; }
        public string DomainName { get; set; }
        public string Module { get; set; }
        public string Page { get; set; }
        public string Operation { get; set; }
        public DateTime DateTime { get; set; }
        public string RecordChange { get; set; }
        public object ClientName { get; set; }
        public object Parameter1 { get; set; }
        public object ErrorStacktrace { get; set; }
        public DateTime AddedDatetime { get; set; }
        public string ErrorId { get; set; }
        public string ErrorMessage { get; set; }

        public string ClientId { get; set; }
        public string UserName { get; set; }

        public string RoleName { get; set; }

    }

    public class Hit
    {
        public string _index { get; set; }
        public string _type { get; set; }
        public string _id { get; set; }
        public double? _score { get; set; }
        public Source _source { get; set; }
        public Total total { get; set; }
        public double? max_score { get; set; }
        public List<Hit> hits { get; set; }
    }

    public class ResponseTransaction
    {
        public int took { get; set; }
        public bool timed_out { get; set; }
        public Shards _shards { get; set; }
        public Hit hits { get; set; }
    }


    public class MatchPhrase
    {
        public string Page { get; set; }
    }



    public class _MustLogs
    {
        public _Range range { get; set; }
        public MatchPhrase match_phrase { get; set; }
    }

    public class _BoolLog
    {
        public List<_MustLogs> must { get; set; }
    }


    public class _QueryLog
    {
        public _BoolLog _bool { get; set; }
    }

    public class RootLog
    {
        public _QueryLog query { get; set; }
        public int size { get; set; }
        public int from { get; set; }
        public List<sort> sort { get; set; }
    }

    public class UserMenuModelIDAM
    {
        public string roleID { get; set; }
        public string roleName { get; set; }
        public int? menuID { get; set; }
        public string menuName { get; set; }
        public string menuUrl { get; set; } = "Geofencetype";
        public bool isParentMenu { get; set; }
        public int? parentMenuID { get; set; }
        public int? permissions { get; set; }
        public int? displaySeqNo { get; set; }

        public IEnumerable<UserMenuModelIDAM> children { get; set; }

    }

    public class MultipleUsers
    { 
        public string[] UserId { get; set; }
    }

    public class MultiplePages
    { 
        public string[] Page { get; set; }
    }

    public class ELKLogRequest 
    {
        public string Starttime1 { get; set; }
        public string Starttime { get; set; }

        public string Endtime { get; set; }

        public int? from { get; set; }

        public string Parameter { get; set; }
        public Int64 userId { get; set; }
        public Int64 clientId { get; set; }
        public string Operation { get; set; }
      


    }

}

