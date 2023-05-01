using FinanceModule.Interface;
using FinanceModule.Service;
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
    public static class FinanceModuleServiceCollectionExtension
    {
        public static IServiceCollection AddFinanceModuleServiceCollection(this IServiceCollection services, IConfiguration config)
        {
            services.AddTransient<IFinanceModule, FinanceModuleService>();
            services.AddTransient<IMasterTable, MasterTableService>();
            services.AddTransient<IFinanceDashboard, FinanceDashboardService>();
            services.AddTransient<IAuditModule, AuditModuleService>();
            services.AddTransient<IAuditRegistration, AuditRegistrationService>();
            services.AddTransient<IBudgetModule, BudgetModuleService>();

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

            return services;
        }
    }
}
