using SmartMaharashtra.Business.Logger.ELK;
using Microsoft.Extensions.Configuration;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Business.Services.Repository;
using UserManagementMS.Areas.ClientConfiguration.Interface;
using UserManagementMS.Areas.ClientConfiguration.Services;
using UserManagementMS.Areas.Shared;
using UserManagementMS.Areas.Shared.Models;
using UserManagementMS.Areas.Login.Interface;
using UserManagementMS.Areas.Login.Service;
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
            services.AddScoped<ILoginUserService, LoginUserService>();
            services.AddScoped<IClientConfigurationService, ClientConfigurationService>();
            services.AddSingleton<INpgRepository, MasterNgpRepository>(); // 2 Element for Master DB

            services.AddSingleton<IResultListDI, ResultListDI>();
            //services.AddSingleton<IResultListDI, ResultListDI>();
            services.AddSingleton<INpgRepository, MasterNgpRepository>(); // 2 Element for Master DB
            services.AddTransient<IBaseRepository, BaseRepository>();
            services.AddTransient<INpgDBHelper, NpgDBHelper>();
            services.AddTransient<IUserEntityMaster, UserEntityMasterService>();
            services.AddTransient<ILoginUserService, LoginUserService>();
            return services;
        }
    }
}
