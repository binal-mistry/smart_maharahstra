using SmartMaharashtra.Business.Logger.ELK;
using Microsoft.Extensions.Configuration;
using MasterMS.Areas.Master.Services;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Business.Services.Repository;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using MasterMS.Areas.Master.Interfaces;
using UserManagementMS.Areas.ClientConfiguration.Interface;
using UserManagementMS.Areas.ClientConfiguration.Services;
//using NMDC.Business.Services.Repository.TPMS;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddUserIServiceCollection(this IServiceCollection services, IConfiguration config)
        {
            services.AddTransient<IBaseRepository, BaseRepository>();
            services.AddTransient<INpgDBHelper, NpgDBHelper>();

            services.AddSingleton<ICustomLogger, ELKLogger>();

            //For accessing Keycloak IDM APIs
            services.AddScoped<IClientConfigurationService, ClientConfigurationService>();

            services.AddTransient<INpgRepository, MasterNgpRepository>(); // 2 Element for Master DB

            services.AddSingleton<IResultListDI, ResultListDI>();
            services.AddTransient<IDepartmentMaster, DepartmentMasterService>();
            services.AddTransient<INpgRepository, MasterNgpRepository>(); // 2 Element for Master DB
            services.AddTransient<IBaseRepository, BaseRepository>();
            services.AddTransient<INpgDBHelper, NpgDBHelper>();
            return services;
        }
    }
}
