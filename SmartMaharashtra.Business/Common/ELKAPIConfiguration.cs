namespace SmartMaharashtra.Business.Common
{
    public class ELKAPIConfiguration
    {
        public string ElasticConnectionString { get; set; }
        public string ELKTransactionIndex { get; set; }
        public string ELKActivityIndex { get; set; }
        public string ELKSessionIndex { get; set; }
        public string ELKErrorIndex { get; set; }
      
    }
}
