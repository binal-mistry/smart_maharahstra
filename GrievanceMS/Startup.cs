using GrievanceMS.Areas.GrievanceEscalation;
using KibanaLog;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using SmartMaharashtra.Business.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            //Swagger with KeyCloak IDAM Wrapper API
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc(name: "v1", new OpenApiInfo { Title = "Grievance API", Version = "v1" });
                c.AddSecurityDefinition("KeyCloakAccess",
                        new OpenApiSecurityScheme
                        {
                            In = ParameterLocation.Header,
                            Description = @"KeyCloak IDAM Wrapper Token scheme",
                            Name = "authToken",
                            Type = SecuritySchemeType.ApiKey
                        });
                c.AddSecurityDefinition("KeyCloakRefresh",
                        new OpenApiSecurityScheme
                        {
                            In = ParameterLocation.Header,
                            Description = @"KeyCloak IDAM Wrapper Token scheme",
                            Name = "refreshToken",
                            Type = SecuritySchemeType.ApiKey
                        });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "KeyCloakAccess"
                                },
                                Scheme = "oauth2",
                                Name = "authToken",
                                In = ParameterLocation.Header,

                            },
                            new List<string>()
                        },
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "KeyCloakRefresh"
                                },
                                Scheme = "oauth2",
                                Name = "refreshToken",
                                In = ParameterLocation.Header,

                            },
                            new List<string>()
                        }
                    });
            });

            //services.AddCors(options =>
            //{
            //    options.AddPolicy("EnableCORS", builder =>
            //    {
            //        builder.SetIsOriginAllowed(origin => true)
            //           .AllowAnyHeader()
            //           .WithExposedHeaders("authToken", "refreshToken")
            //           .AllowAnyMethod()
            //           .AllowCredentials();
            //    });
            //});

            //For VAPT Change on --- 20-02-2023
            Constant.siteConfiguration.CORSSite = Configuration["SiteConfiguration:CORSSite"];

            string accessURLS = Convert.ToString(Constant.siteConfiguration.CORSSite);
            var array = accessURLS.Split(',');

            services.AddCors(options =>
            {
                options.AddPolicy("EnableCORS", builder =>
                {
                    //Change Simple String to StringArray 
                    //Because of Multiple URLs
                    builder.WithOrigins(array)
                        //.WithMethods("GET", "POST")
                        .WithExposedHeaders("authToken", "refreshToken")
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });
            //For VAPT Change on --- 20-02-2023

            services.AddMvc();

            services.AddOptions();
            services.Configure<JWTSetting>(Configuration.GetSection("JWT"));
            services.Configure<EmailSettings>(Configuration.GetSection("Email"));
            services.Configure<SMSSettings>(Configuration.GetSection("SMS"));
            services.AddSingleton<IConfiguration>(Configuration);
            services.Configure<Folders>(Configuration.GetSection("Folders"));
            services.AddHostedService<GrievanceEscalationService>();

            //services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/VehicleDocs")));
            Constant.siteConfiguration.ConnectionMaster = Configuration["SiteConfiguration:ConnectionMaster"];
            Constant.siteConfiguration.ITMSWebAPIUrl = Configuration["SiteConfiguration:ITMSWebAPIUrl"];
            Constant.siteConfiguration.SiteURLLocal = Configuration["SiteConfiguration:SiteURLLocal"];
            Constant.siteConfiguration.SiteURLLive = Configuration["SiteConfiguration:SiteURLLive"];
            Constant.siteConfiguration.ReportsiteURL = Configuration["SiteConfiguration:ReportsiteURL"];
            Constant.siteConfiguration.AVLSServiceUrl = Configuration["SiteConfiguration:AVLSServiceUrl"];
            Constant.siteConfiguration.PISAPIauthToken = Configuration["SiteConfiguration:PISAPIauthToken"];
            Constant.siteConfiguration.AumInfoAPIURL = Configuration["SiteConfiguration:AumInfoAPIURL"];
            Constant.siteConfiguration.TPMSAPIUrl = Configuration["SiteConfiguration:TPMSAPIServiceUrl"];
            ///IDAMConfiguration

            Constant.IDAMConfigurationConfig.IDAMWebAPIUrl = Configuration["IDAMConfiguration:IDAMWebAPIUrl"];
            Constant.IDAMConfigurationConfig.MasterRealmId = Configuration["IDAMConfiguration:MasterRealmId"];
            Constant.IDAMConfigurationConfig.MasterUserName = Configuration["IDAMConfiguration:MasterUserName"];
            Constant.IDAMConfigurationConfig.idmproductclientid = Configuration["IDAMConfiguration:idmproductclientid"];
            Constant.IDAMConfigurationConfig.idmproductclientsecret = Configuration["IDAMConfiguration:idmproductclientsecret"];
            Constant.IDAMConfigurationConfig.idmusername = Configuration["IDAMConfiguration:idmusername"];
            Constant.IDAMConfigurationConfig.password = Configuration["IDAMConfiguration:password"];

            #region Set KibanaLog project's constants
            Constants.KibanaApiURL = Configuration["ELKAPIConfiguration:ElasticConnectionString"];
            Constants.DatabaseConnectionString = Configuration["SiteConfiguration:ConnectionMaster"];
            Constants.ModuleName = Configuration["CustomLoggingConfig:module"];
            Constant.siteConfiguration.DomainName = Configuration["CustomLoggingConfig:DomainName"];
            #endregion

            #region Set IDMConfiguration
            Constant.IDAMConfigurationConfig.IDAMWebAPIUrl = Configuration["IDAMConfiguration:IDAMWebAPIUrl"];
            Constant.IDAMConfigurationConfig.RelamName = Configuration["IDAMConfiguration:RealmName"];
            Constant.IDAMConfigurationConfig.MasterRealmName = Configuration["IDAMConfiguration:MasterRealmName"];
            Constant.IDAMConfigurationConfig.MasterUserName = Configuration["IDAMConfiguration:MasterUserName"];
            #endregion

            #region Set RoleNames
            Constant.RoleNames.DIURedressal = Configuration["GrievanceRoleNames:DIURedressal"];
            Constant.RoleNames.DIUAppellate = Configuration["GrievanceRoleNames:DIUAppellate"];

            Constant.RoleNames.RIURedressal = Configuration["GrievanceRoleNames:RIURedressal"];
            Constant.RoleNames.RIUAppellate = Configuration["GrievanceRoleNames:RIUAppellate"];

            Constant.RoleNames.PIURedressal = Configuration["GrievanceRoleNames:PIURedressal"];
            Constant.RoleNames.PIUAppellate = Configuration["GrievanceRoleNames:PIUAppellate"];

            Constant.RoleNames.PCMURedressal = Configuration["GrievanceRoleNames:PCMURedressal"];
            Constant.RoleNames.PCMUAppellate = Configuration["GrievanceRoleNames:PCMUAppellate"];
            #endregion

            services.AddGrievanceIServiceCollection(Configuration);

            services.AddControllersWithViews();
            services.AddHttpClient();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint(url: "/swagger/v1/swagger.json", name: "My API V1");
            });

            //app.UseHttpsRedirection();

            //app.UseDirectoryBrowser();

            //app.UseFileServer(true);

            app.UseRouting();

            app.UseAuthentication();

            app.UseCors("EnableCORS");

            // global error handler
            //app.UseMiddleware<SmartMaharashtra.Business.Common.ErrorHandlerMiddleware>();
            //app.UseStaticFiles();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
