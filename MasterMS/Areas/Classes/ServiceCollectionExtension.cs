using SmartMaharashtra.Business.Logger.ELK;
using Microsoft.Extensions.Configuration;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Business.Services.Repository.TPMS;
using MasterMS.Areas.Master.Interfaces;
using MasterMS.Areas.Master.Services;
using MasterMS.Areas.Shared.Services;
using MasterMS.Areas.Shared.Models;
//using NMDC.Business.Services.Repository.TPMS;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddIServiceCollection(this IServiceCollection services, IConfiguration config)
        {
            services.AddTransient<IBaseRepository, TPMSBaseRepository>();
            services.AddTransient<IBaseRepository, BaseRepository>();
            services.AddTransient<INpgDBHelper, NpgDBHelper>();

            services.AddSingleton<ICustomLogger, ELKLogger>();

            services.AddSingleton<IResultListDI, ResultListDI>();
            services.AddTransient<INpgRepository, MasterNgpRepository>(); // 2 Element for Master DB
            services.AddTransient<IBaseRepository, BaseRepository>();
            services.AddTransient<INpgDBHelper, NpgDBHelper>();
            services.AddTransient<IDepartmentMaster, DepartmentMasterService>();
            services.AddTransient<INpgRepository, MasterNgpRepository>();
            services.AddTransient<INpgRepository, MasterNgpRepository>();

            return services;
        }
    }
}
