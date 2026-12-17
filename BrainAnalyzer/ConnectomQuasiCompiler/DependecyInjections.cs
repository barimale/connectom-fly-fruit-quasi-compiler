using ConnectomQuasiCompiler.Model;
using ConnectomQuasiCompiler.Services;
using ConnectomQuasiCompiler.Services.Abstraction;
using ConnectomQuasiCompiler.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ConnectomQuasiCompiler
{
    public static class DependecyInjections
    {
        public static IServiceCollection LoadDependencies(this IServiceCollection services)
        {
            // services
            services.AddScoped<IWorkspaceHandlerService, WorkspaceHandlerService>();

            // viewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<CreateOrOpenWorkspaceViewModel>();
            services.AddSingleton<WorkspaceViewModel>();
            services.AddSingleton<InputReservuarOutputTreeViewModel>();
            services.AddSingleton<WorkspaceIsLoadingViewModel>();
            services.AddSingleton<LogsViewModel>();

            // main business object
            services.AddSingleton<IWorkspaceHandlerService, WorkspaceHandlerService>();

            // Register lazy-loaded
            services.AddSingleton(sp => new Lazy<CreateOrOpenWorkspaceViewModel>(() => sp.GetRequiredService<CreateOrOpenWorkspaceViewModel>()));
            services.AddSingleton(sp => new Lazy<WorkspaceViewModel>(() => sp.GetRequiredService<WorkspaceViewModel>()));
            services.AddSingleton(sp => new Lazy<WorkspaceIsLoadingViewModel>(() => sp.GetRequiredService<WorkspaceIsLoadingViewModel>()));

            return services;
        }
    }
}
