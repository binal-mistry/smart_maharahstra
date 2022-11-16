namespace SmartMaharashtra.Business.Common
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public string SmtpPort { get; set; }
        public string EmailId { get; set; }
        public string Password { get; set; }
        public string EnableSsl { get; set; }
        public string SmtpUseDefaultCredentials { get; set; }
    }
}
