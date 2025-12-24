using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Service;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Business.Services.Repository.TPMS;
using SmartMaharashtra.Database.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class CBOServiceCollectionExtension
    {
        public static IServiceCollection AddCBOIServiceCollection(this IServiceCollection services, IConfiguration config, IWebHostEnvironment env)
        {
            services.AddTransient<ICBOAPIList, ICBOAPIListServices>();
            services.AddTransient<ICBOregistration, CBOregistrationService>();
            services.AddTransient<ICBOFPPAPIList, CBOFPPAPIListService>();
            services.AddTransient<IMnEForms, MnEFormsService>();
            services.AddTransient<IMnEReports, MnEReportsService>();
            services.AddTransient<IProductGalleryInfo, ProductGalleryInfoService>();
            services.AddTransient<IReportWizard, ReportWizardService>();
            services.AddTransient<ICommonDashboardAPI, CommonDashboardService>();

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
            services.AddTransient<ICBOAudit, CBOAuditService>();
            services.AddTransient<ICBODetails, CBODetailsService>();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            services.AddSingleton<IEmailService, EmailService>();
            if (env.IsProduction())
            {
                services.AddHostedService<GrievanceSchedulerService>();
                services.AddHostedService<EmailSchedulerService>();
                services.AddHostedService<EslipEmailSchedulerService>();
            }

            return services;
        }
    }
}
