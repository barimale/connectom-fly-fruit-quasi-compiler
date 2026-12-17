using Brain.Compilator.Services;
using Brain.Compilator.Services.Abstraction;
using Microsoft.Extensions.DependencyInjection;

namespace Brain.Compilator
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddCompilatorServices(this IServiceCollection services)
        {
            // services
            services.AddSingleton<IDataConverterService, DataConverterService>();

            return services;
        }
    }
}
