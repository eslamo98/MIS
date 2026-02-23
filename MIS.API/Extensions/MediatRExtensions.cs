using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MIS.API.Extensions
{
    /// <summary>
    /// Extension methods for MediatR configuration
    /// </summary>
    public static class MediatRExtensions
    {
        /// <summary>
        /// Add MediatR with all handlers from the application assembly
        /// </summary>
        public static IServiceCollection AddMediatRHandlers(
            this IServiceCollection services,
            Assembly assembly)
        {
            services.AddMediatR(cfg =>
            {
                // Register services from assembly containing handlers
                cfg.RegisterServicesFromAssembly(assembly);

                // Optional: Add pipeline behaviors
                // cfg.AddBehavior<IPipelineBehavior<TRequest, TResponse>, ValidationBehavior<TRequest, TResponse>>();
                // cfg.AddBehavior<IPipelineBehavior<TRequest, TResponse>, LoggingBehavior<TRequest, TResponse>>();
            });

            return services;
        }

        /// <summary>
        /// Add MediatR using a type from the application assembly
        /// </summary>
        public static IServiceCollection AddMediatRHandlers<THandler>(this IServiceCollection services)
        {
            return services.AddMediatRHandlers(typeof(THandler).Assembly);
        }

        /// <summary>
        /// Add MediatR with custom pipeline behaviors
        /// </summary>
        public static IServiceCollection AddMediatRWithBehaviors(
            this IServiceCollection services,
            Assembly assembly)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);

                // Add validation behavior (if you have one)
                // cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));

                // Add logging behavior (if you have one)
                // cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));

                // Add performance behavior (if you have one)
                // cfg.AddOpenBehavior(typeof(PerformanceBehavior<,>));

                // Add transaction behavior (if you have one)
                // cfg.AddOpenBehavior(typeof(TransactionBehavior<,>));
            });

            return services;
        }
    }
}