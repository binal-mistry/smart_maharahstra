using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model
{
    public class DefaultConnection
    {
        private readonly IConfiguration configuration;
        public IConfiguration Configuration { get; }

        public static string connectionString = string.Empty;

        public DefaultConnection(IConfiguration configuration)
        {
            Configuration = configuration;
            connectionString = configuration.GetConnectionString("IS_Connection");
        }
    }
}
