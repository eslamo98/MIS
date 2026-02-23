using Microsoft.OpenApi;
using System.Reflection;

namespace MIS.API.Extensions
{
    /// <summary>
    /// Extension methods for Swagger/OpenAPI configuration
    /// </summary>
    public static class SwaggerExtensions
    {
        /// <summary>
        /// Add Swagger with JWT authentication support
        /// </summary>
        public static IServiceCollection AddSwaggerWithJwt(
            this IServiceCollection services,
            string title = "MIS API",
            string version = "v1",
            string description = "MIS API Documentation")
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                // API Info
                options.SwaggerDoc(version, new OpenApiInfo
                {
                    Title = title,
                    Version = version,
                    Description = description,
                    Contact = new OpenApiContact
                    {
                        Name = "API Support",
                        Email = "support@example.com"
                    }
                });

                // JWT Authentication
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n" +
                                  "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\n" +
                                  "Example: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\""
                });

                //options.AddSecurityRequirement(new OpenApiSecurityRequirement
                //{
                //    {
                //        new OpenApiSecurityScheme
                //        {
                //            Reference = new OpenApiReference
                //            {
                //                Type = ReferenceType.SecurityScheme,
                //                Id = "Bearer"
                //            }
                //        },
                //        Array.Empty<string>()
                //    }
                //});

                // Include XML comments (optional)
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }

                // Optional: Custom operation filters
                // options.OperationFilter<AddResponseHeadersFilter>();
            });

            return services;
        }

        /// <summary>
        /// Use Swagger UI with custom configuration
        /// </summary>
        public static IApplicationBuilder UseSwaggerWithUI(
            this IApplicationBuilder app,
            string title = "MIS API",
            string version = "v1")
        {
            app.UseSwagger();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint($"/swagger/{version}/swagger.json", $"{title} {version}");
                options.RoutePrefix = "swagger"; // Access at: /swagger

                // Optional: Customize UI
                options.DocumentTitle = $"{title} Documentation";
                options.DefaultModelsExpandDepth(-1); // Hide schemas section by default
                options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None); // Collapse all by default
                options.DisplayRequestDuration(); // Show request duration

                // Enable "Try it out" by default
                // options.EnableTryItOutByDefault();

                // Add custom CSS (optional)
                // options.InjectStylesheet("/swagger-ui/custom.css");
            });

            return app;
        }
    }
}