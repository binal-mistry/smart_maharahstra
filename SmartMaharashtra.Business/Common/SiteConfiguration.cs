namespace SmartMaharashtra.Business.Common
{
    public class SiteConfiguration
    {
        public string ITMSWebAPIUrl { get; set; }
        public string ITMSMobileAPIUrl { get; set; }
        public string ConnectionMaster { get; set; }

        public string ConnectionMasterMs { get; set; }
        public string ConnectionTPMS { get; set; }
        public string ConnectionCU { get; set; }


        public string ConnectionFTMS { get; set; }
        public string ConnectionFLMS { get; set; }
        public string SiteURLLive { get; set; }
        public string SiteURLLocal { get; set; }

        public string ConnectionProduct { get; set; }
        public string ConnectionReport { get; set; }
        public string ConnectionFMS { get; set; }
        public string ConnectionPCMS { get; set; }

        public string MasterAPIUrl { get; set; }
        public string staginglink { get; set; }
        public string liveLink { get; set; }
        public string TPMSAPIUrl { get; set; }

        public string UsermanagementAPIUrl { get; set; }
        public string KeycloakConnectionString { get; set; }

        public string FMSAPIUrl { get; set; }
        public string CUAPIUrl { get; set; }
        public string ProxyAPIUrl { get; set; }
        public string FatigueAPIUrl { get; set; }
        public string FuelAPIUrl { get; set; }

        public string AVLSServiceUrl { get; set; }
        public string ReportsiteURL { get; set; }
        public string PISAPIauthToken { get; set; }
        public string AumInfoAPIURL { get; set; }
        public string ClientId { get; set; }
        public string FCMServerKey { get; set; }

        public string KafkaUrl { get; set; }
        public string DomainName { get; set; }
        public string CORSSite { get; set; }
        public string IS_Connection { get; set; }
        public string SoilTestLabAPIUrl { get; set; }
        public string PMFBYAPIUrl { get; set; }
        public string GenerateTTSURL { get; set; }
    }
}
