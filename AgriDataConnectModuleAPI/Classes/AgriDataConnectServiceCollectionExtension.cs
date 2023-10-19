using AgriDataConnectModuleAPI.Interface;
using AgriDataConnectModuleAPI.Service;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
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

namespace AgriDataConnectModuleAPI.Classes
{
    public static class AgriDataConnectServiceCollectionExtension
    {
        public static IServiceCollection AddAgriDataConnectServiceCollection(this IServiceCollection services, IConfiguration config)
        {
            services.AddTransient<IAgriDataConnectModule, AgriDataConnectModuleService>();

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
