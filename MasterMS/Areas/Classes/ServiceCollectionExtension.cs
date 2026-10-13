using SmartMaharashtra.Business.Logger.ELK;
using Microsoft.Extensions.Configuration;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Business.Services.Repository.TPMS;
using MasterMS.Areas.Shared.Services;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Service;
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

            services.AddTransient<IKeycloakRoleMaster, KeycloakRoleMasterService>();
            services.AddTransient<IOrgStructureMaster, OrgStructureMasterService>();
            services.AddTransient<IMonthlyReport, MonthlyReportService>();
            services.AddTransient<IUserEntityMaster, UserEntityMasterService>();
            services.AddTransient<IDesignationMaster, DesignationMasterService>();
            services.AddTransient<IBuyerSellerEvent, BuyerSellerEventService>();
            services.AddTransient<IPilotLandEntitleWomen, PilotLandEntitleWomenService>();
            services.AddTransient<ITallyDashboardAPI, TallyDashboardAPIService>();
            services.AddTransient<ISmartCRMaster, SmartCRMasterService>();
            services.AddTransient<IPMCProgressReport, PMCProgressReportService>();

            services.AddTransient<INpgRepository, MasterNgpRepository>();
            services.AddTransient<INpgRepository, MasterNgpRepository>();

            services.AddTransient<ICMSDashboard, CMSDashboardService>();
            services.AddTransient<ICMSMenuContent, CMSMenuContentService>();

            services.AddTransient<IUserManualMaster, UserManualMasterService>();
            services.AddTransient<IUserManualMaster, UserManualMasterService>();

            services.AddScoped<AIReportService>();
            services.AddScoped<AIDatabaseSchemaService>();
            services.AddScoped<AISqlValidationService>();
            services.AddScoped<AIReportQueryService>();


            return services;
        }
    }
}
