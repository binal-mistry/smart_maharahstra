using KibanaLog;
using MasterMS.Areas.Master.Service;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using SmartMaharashtra.Business.Common;
using System;
using System.Collections.Generic;
using System.IO;

namespace MasterMS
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
            services.AddMemoryCache();
            services.AddHttpClient<GeminiService>();
            services.AddHttpClient<LlamaService>();
          
            //Swagger with KeyCloak IDAM Wrapper API
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc(name: "v1", new OpenApiInfo { Title = "Masters API", Version = "v1" });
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
            Constant.siteConfiguration.ConnectionMasterMs = Configuration["SiteConfiguration:ConnectionMasterMs"];
            Constant.siteConfiguration.UsermanagementAPIUrl = Configuration["SiteConfiguration:UsermanagementAPIUrl"];
            Constant.siteConfiguration.MasterAPIUrl = Configuration["SiteConfiguration:MasterAPIUrl"];
            Constant.siteConfiguration.GenerateTTSURL = Configuration["SiteConfiguration:GenerateTTSURL"];

            services.AddScoped<AIReportService>();
            services.AddScoped<AIDatabaseSchemaService>();
            services.AddScoped<AISqlValidationService>();
            services.AddScoped<AIReportQueryService>();
            //#region Set Logging Configurations
            //Constant.logConfiguration.module = Configuration["CustomLoggingConfig:module"];
            //Constant.logConfiguration.ErrorLoggingAPIUrl = Configuration["CustomLoggingConfig:BaseUrl"] + Configuration["CustomLoggingConfig:ErrorLoggingAPIUrl"];
            //Constant.logConfiguration.TransactionLoggingAPIUrl = Configuration["CustomLoggingConfig:BaseUrl"] + Configuration["CustomLoggingConfig:TransactionLoggingAPIUrl"];
            //Constant.logConfiguration.ActivityLoggingAPIUrl = Configuration["CustomLoggingConfig:BaseUrl"] + Configuration["CustomLoggingConfig:ActivityLoggingAPIUrl"];
            //#endregion

            #region Set KibanaLog project's constants
            Constants.KibanaApiURL = Configuration["ELKAPIConfiguration:ElasticConnectionString"];
            Constants.DatabaseConnectionString = Configuration["SiteConfiguration:ConnectionMaster"];
            Constants.ModuleName = Configuration["CustomLoggingConfig:module"];
            Constant.siteConfiguration.DomainName = Configuration["CustomLoggingConfig:DomainName"];
            #endregion


            services.AddIServiceCollection(Configuration);

            #region Set IDMConfiguration
            Constant.IDAMConfigurationConfig.IDAMWebAPIUrl = Configuration["IDAMConfiguration:IDAMWebAPIUrl"];
            Constant.IDAMConfigurationConfig.RelamName = Configuration["IDAMConfiguration:RealmName"];
            Constant.IDAMConfigurationConfig.MasterRealmName = Configuration["IDAMConfiguration:MasterRealmName"];
            Constant.IDAMConfigurationConfig.MasterUserName = Configuration["IDAMConfiguration:MasterUserName"];
            #endregion


            #region Set Transliterate Configuration
            Constant.transliterateConfiguration.SubscriptionKey = Configuration["TransliterateConfiguration:SubscriptionKey"];
            Constant.transliterateConfiguration.SubscriptionURL = Configuration["TransliterateConfiguration:SubscriptionURL"];
            Constant.transliterateConfiguration.Subscriptionlocation = Configuration["TransliterateConfiguration:Subscriptionlocation"];
            #endregion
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

            app.UseDirectoryBrowser();

            app.UseFileServer(true);

            app.UseRouting();

            app.UseAuthentication();

            app.UseCors("EnableCORS");

            // global error handler
            app.UseMiddleware<SmartMaharashtra.Business.Common.ErrorHandlerMiddleware>();
            //app.UseStaticFiles();


            var provider = new FileExtensionContentTypeProvider();
            provider.Mappings[".kml"] = "application/vnd.google-earth.kml+xml";
            provider.Mappings[".kmz"] = "application/vnd.google-earth.kmz";
            app.UseStaticFiles(new StaticFileOptions
            {
                ContentTypeProvider = provider
            });
            //app.UseStaticFiles(new StaticFileOptions()
            //{
            //    FileProvider = new PhysicalFileProvider(
            //      Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClientDocs\kml")),
            //    RequestPath = new PathString(@"\kmlfiles"),
            //    ContentTypeProvider = provider,

            //});

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

        }
    }
}
