using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MIS.Application.Interfaces.Services;
using MIS.Common.Interfaces;
using MIS.Common.Services;
using MIS.Common.Settings;
using MIS.Infrastructure.Services;

namespace MIS.API.Extensions
{
    /// <summary>
    /// Extension methods for registering application services
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Register all authentication services
        /// </summary>
        public static IServiceCollection AddAuthenticationServices(this IServiceCollection services)
        {
            // JWT Service
            services.AddScoped<IJwtService, JwtService>();

            // Current User Service
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            // Password Hasher Service
            services.AddScoped<IPasswordHasherService, PasswordHasherService>();

            // HttpContextAccessor (required for CurrentUserService)
            services.AddHttpContextAccessor();

            return services;
        }

        /// <summary>
        /// Register all common services
        /// </summary>
        public static IServiceCollection AddCommonServices(this IServiceCollection services)
        {
            // Data Reader Mapper Service
            services.AddScoped<IDataReaderMapperService, DataReaderMapperService>();

            // SQL Service with configuration
            services.AddScoped<ISqlService>(sp =>
            {
                var configuration = sp.GetRequiredService<IConfiguration>();
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<SqlService>>();
                var mapperService = sp.GetRequiredService<IDataReaderMapperService>();
                return new SqlService(connectionString, 30, logger, mapperService);
            });

            // File Upload Service
            services.AddScoped<IFileUploadService>(sp => 
                new FileUploadService(sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<FileUploadService>>(), "wwwroot/uploads"));

            // Other common services
            services.AddScoped<IFlattenService, FlattenService>();
            services.AddScoped<ILogService, LogService>();
            services.AddScoped<ISanitizerService, SanitizerService>();

            return services;
        }

        /// <summary>
        /// Register all appsettings.json configurations
        /// </summary>
        public static IServiceCollection AddAppSettingsConfigurations(this WebApplicationBuilder builder)
        {
            // Add your ISqlService implementation if you have one
           builder.Services.Configure<JwtSettings>(
            builder.Configuration.GetSection("JwtSettings"));


            // Add other common services here

            return builder.Services;
        }

        /// <summary>
        /// Register all application services (one call to register everything)
        /// </summary>
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Authentication services
            services.AddAuthenticationServices();

            // Common services
            services.AddCommonServices();

            // JWT Settings
            services.AddJwtSettings(configuration);

            return services;
        }
    }
}