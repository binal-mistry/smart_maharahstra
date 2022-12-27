using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace LoggingAPIs
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }
        // adding for connection string 
        public static string ElasticConnectionString { get; private set; }
        // This method gets called by the runtime. Use this method to add services to the container.
        public static string DatabaseConnectionString { get; private set; }
        public static string ELKTransactionAPI { get; private set; }
        public static string ELKActivityAPI { get; private set; }
        public static string ELKSessionAPI { get; private set; }
        public static string ELKErrorAPI { get; private set; }


        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddMvc().AddNewtonsoftJson();


            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Logging API",
                    Description = "Logging ASP.NET Core Web API",
                    //Contact = new OpenApiContact
                    //{
                    //    Name = "Amnex Team",
                    //    Email = "reshma@amnex.com",
                    //},
                    License = new OpenApiLicense
                    {
                        Name = "Use under LICX",
                        Url = new Uri("https://example.com/license"),
                    }
                });
                // Set the comments path for the Swagger JSON and UI.
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles();


            // For using OpenAPI version 3.0
            //app.UseSwagger();

            // For using swagger version 2.0
            app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;
            });

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });
            app.UseRouting();
            app.UseCors();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            ElasticConnectionString = Configuration["ConnectionStrings:ElasticConnectionString"];
            DatabaseConnectionString = Configuration["ConnectionStrings:DatabaseConnectionString"];

            ELKTransactionAPI = Configuration["ELKAPIs:ELKTransactionAPI"];
            ELKActivityAPI = Configuration["ELKAPIs:ELKActivityAPI"];
            ELKSessionAPI = Configuration["ELKAPIs:ELKSessionAPI"];
            ELKErrorAPI = Configuration["ELKAPIs:ELKErrorAPI"];



        }

    }
}
