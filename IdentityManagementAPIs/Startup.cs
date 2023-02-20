using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using SmartMaharashtra.Business.Common;

namespace IdentityManagementAPIs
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
            //services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddMvc();

            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Identity Server API",
                    Description = "Identity Server API",
                    Contact = new OpenApiContact
                    {
                        Email = "ojas@amnex.com",
                    }
                });

                c.AddSecurityDefinition("Bearer",
                        new OpenApiSecurityScheme
                        {
                            In = ParameterLocation.Header,
                            Description = "Please enter into field the JWT token",
                            Name = "Authorization",
                            Type = SecuritySchemeType.ApiKey
                        });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement() {
                {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                            },
                            new List<string>()
                        }
                });

                // Set the comments path for the Swagger JSON and UI.
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });

            //services.AddCors(options =>
            //{
            //    options.AddPolicy("EnableCORS", builder =>
            //    {
            //        builder.AllowAnyOrigin()
            //           .AllowAnyHeader()
            //           //.WithExposedHeaders("authToken", "refreshToken")
            //           .AllowAnyMethod();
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
                        .AllowAnyHeader();
                });
            });
            //For VAPT Change on --- 20-02-2023
        }

        //// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseCors("EnableCORS");
            //app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            // For using OpenAPI version 3.0
            //app.UseSwagger();

            // For using swagger version 2.0
            app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;
            });

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Identity Server API V1");
            });

            //app.UseHttpsRedirection();
            //app.UseMvc();
        }


    }
}
