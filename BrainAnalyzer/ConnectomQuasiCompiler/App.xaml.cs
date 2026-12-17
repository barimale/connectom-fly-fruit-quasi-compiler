using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using Brain.Compilator;
using ConnectomQuasiCompiler.ViewModels;

namespace ConnectomQuasiCompiler
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost? _host;

        public App()
        {
            // intentionally left blank
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            SplashScreen splashScreen = new SplashScreen("Resources/splash-screen.png");
            splashScreen.Show(false);

            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Services and Viewmodels
                    services.LoadDependencies();
                    services.AddCompilatorServices();
                    // Windows
                    services.AddSingleton<MainWindow>();
                })
                .Build();

            await _host!.StartAsync();
            base.OnStartup(e);
            var mainWindowVM = _host.Services.GetRequiredService<CreateOrOpenWorkspaceViewModel>();
            mainWindowVM.Initialize(e.Args);
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();

            mainWindow.Show();
            splashScreen.Close(TimeSpan.FromMilliseconds(100));
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                await _host.StopAsync();
                _host.Dispose();
            }

            base.OnExit(e);
        }
    }
}
