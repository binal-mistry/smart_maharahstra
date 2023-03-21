using GrievanceMS.Areas.AdminGrievance.Interface;
using GrievanceMS.Areas.AdminGrievance.Service;
using GrievanceMS.Areas.GrievanceDetailMaster.Interface;
using GrievanceMS.Areas.GrievanceDetailMaster.Service;
using GrievanceMS.Areas.GrievanceEscalation;
using GrievanceMS.Areas.GrievanceLodge.Interface;
using GrievanceMS.Areas.GrievanceLodge.Service;
using GrievanceMS.Areas.GrievanceLodgeAppeal.Interface;
using GrievanceMS.Areas.GrievanceLodgeAppeal.Service;
using GrievanceMS.Areas.GrievanceLodgeStatus.Interface;
using GrievanceMS.Areas.GrievanceLodgeStatus.Service;
using GrievanceMS.Areas.GrievanceReport.Interface;
using GrievanceMS.Areas.GrievanceReport.Service;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.Extensions.Configuration;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Business.Services.Repository.TPMS;
using SmartMaharashtra.Database.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class GrievanceServiceCollectionExtension
    {
        public static IServiceCollection AddGrievanceIServiceCollection(this IServiceCollection services, IConfiguration config)
        {
            services.AddTransient<IGrievanceLodge, GrievanceServices>();
            services.AddTransient<IGrievanceAdminPanel, GrievanceAdminPanelService>();
            services.AddTransient<ILodgeGrievanceStatus, GrievanceStatusService>();
            services.AddTransient<IGrievanceAppeal, GrievanceAppealService>();
            services.AddTransient<IGrievanceReport, GrievanceReportService>();
            services.AddTransient<IGrievanceDetailMaster, GrievanceDetailMasterService>();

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

            //services.AddHostedService<GrievanceEscalationService>();

            return services;
        }
    }
}
