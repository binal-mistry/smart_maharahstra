using AgriCoopDashboard.Areas.Shared.Services;
using AgriCoopDashboard.Areas.Shared.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Business.Services.Repository.TPMS;
using SmartMaharashtra.Database.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Service;

namespace AgriCoopDashboard.Areas.Classes
{
    public static class AgriDashboardService
    {
        public static IServiceCollection AddAgriDashboardServiceCollection(this IServiceCollection services, IConfiguration config)
        {
            services.AddTransient<IAgriDashboardAPI, AgriDashboardAPIService>();
            services.AddTransient<IEParwanaDashboardAPI, EParwanaDashboardAPIService>();
            services.AddTransient<IMahaDBTDashboardAPI, MahaDBTDashboardAPIService>();
            services.AddTransient<ISoilHealthCardAPI, SoilHealthCardAPIService>();
            services.AddTransient<IPMFBYDashboardAPI, PMFBYDashboardAPIService>();
            services.AddTransient<IGrowerCertificateAPI, GrowerCertificateService>();
            services.AddTransient<ITallyDashboardAPI, TallyDashboardAPIService>();
            services.AddTransient<IERMSDashboardAPI, ERMSDashboardAPIService>();
            services.AddTransient<IMaharainAPI, MaharainAPIService>();
            services.AddTransient<INHMAPI, NHMAPIService>();
            //services.AddTransient<ICBOregistration, CBOregistrationService>();
            //services.AddTransient<ICBOFPPAPIList, CBOFPPAPIListService>();
            //services.AddTransient<IMnEForms, MnEFormsService>();
            //services.AddTransient<IMnEReports, MnEReportsService>();

            services.AddTransient<IBaseRepository, TPMSBaseRepository>();
            services.AddTransient<IBaseRepository, BaseRepository>();
            services.AddTransient<INpgDBHelper, NpgDBHelper>();

            services.AddSingleton<ICustomLogger, ELKLogger>();

            services.AddSingleton<IResultListDI, ResultListDI>();
            services.AddTransient<INpgRepository, MasterNgpRepository>(); // 2 Element for Master DB
            services.AddTransient<IBaseRepository, BaseRepository>();
            services.AddTransient<INpgDBHelper, NpgDBHelper>();
            services.AddTransient<INpgRepository, MasterNgpRepository>();
            services.AddTransient<INpgRepository, MasterNgpRepository>();
            services.AddTransient<IHapisDashboardAPI, HapisDashboardAPIService>();

            return services;
        }
    }
}
