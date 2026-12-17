using Brain.Compilator.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using ConnectomQuasiCompiler.Helpers;
using ConnectomQuasiCompiler.Model.InternalMessages;
using ConnectomQuasiCompiler.Services.Abstraction;
using ConnectomQuasiCompiler.Services.ApplicationLoader;
using ConnectomQuasiCompiler.Services.StateMachines.MainWindow.Model;
using System.Configuration;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace ConnectomQuasiCompiler.ViewModels
{
    public partial class WorkspaceViewModel : ObservableObject
    {
        private readonly IWorkspaceHandlerService _workspaceHandlerService;
        private CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromMinutes(
            int.Parse(ConfigurationManager.AppSettings["cancelTimeout"])));

        public WorkspaceViewModel(
            IWorkspaceHandlerService workspaceHandlerService,
            InputReservuarOutputTreeViewModel inputReservuarOutputTreeViewModel)
        {
            _workspaceHandlerService = workspaceHandlerService;
            InputReservuarOutputTreeViewModel = inputReservuarOutputTreeViewModel;

            CloseCommand = new RelayCommand(() =>
            {
                WeakReferenceMessenger.Default.Send(
                 new StateMachineTriggerMessage(MainWindowTriggers.WorkspaceClosed));
            });

            CompileCommand = new RelayCommand(async() =>
            {
                WeakReferenceMessenger.Default.Send(
                    new LogsMessage("Rozpoczęcie procesu kompilacji..."));

                CompilationInProgress = true;
                cts = new CancellationTokenSource(TimeSpan.FromMinutes(
                    int.Parse(ConfigurationManager.AppSettings["cancelTimeout"])));

                await _workspaceHandlerService.Compile(cts.Token);
                CompilationInProgress = false;
                WeakReferenceMessenger.Default.Send(
                    new LogsMessage("Zakończenie procesu kompilacji z sukcesem..."));
                var msgBox = MsgBoxHelper
                  .Show("Kompilacja zakończona sukcesem.",
                  buttons: MessageBoxButton.OK,
                  caption: "Koniec kompilacji",
                  icon: MessageBoxImage.Information);
                InitializeSubComponents();
            });

            CompileCancellCommand = new RelayCommand(async () =>
            {
                await cts.CancelAsync();
                CompilationInProgress = false;
                WeakReferenceMessenger.Default.Send(
                    new LogsMessage("Anulowanie procesu kompilacji..."));
                InitializeSubComponents();
            });

            ExitCommand = new RelayCommand(() =>
            {
                var msgBox = MsgBoxHelper
                   .Show("Czy jesteś pewny?",
                   caption: "Zamykanie aplikacji",
                   icon: MessageBoxImage.Question)
                   .OnSuccess(() =>
                   {
                       Application.Current.Shutdown();
                   });
            });

            MaximizeCommand = new RelayCommand(() =>
            {
                Application.Current.MainWindow.WindowState = WindowState.Maximized;
            });

            SelectSubGraphCommand = new RelayCommand(async() =>
            {
                var subgraph = await new Neo4jLoader(
                    ConfigurationManager.AppSettings["neo_endpoint"],
                    ConfigurationManager.AppSettings["neo_username"],
                    ConfigurationManager.AppSettings["neo_password"])
                .GetSynapsesFor(
                    _workspaceHandlerService.Workspace.InputNeurons.ToList(),
                    _workspaceHandlerService.Workspace.OutputNeurons.ToList(),
                    _workspaceHandlerService.Workspace.Id,
                    1);

                _workspaceHandlerService.Workspace.Subgraph = subgraph; // WIP do metody na dysk i do executeMainApp
                ApplicationLoader.ExecuteMainApp(_workspaceHandlerService.Workspace);
            });

            OpenInFileExplorerCommand = new RelayCommand(() =>
            {
                ApplicationLoader.OpenFileExplorer(_workspaceHandlerService.Workspace.Name);
            });

            OnLoadedCommand = new RelayCommand(() =>
            {
                InitializeSubComponents();
            });

            CleanObjsCommand = new RelayCommand(() =>
            {
                var objPath = Path.Combine(_workspaceHandlerService.Workspace.Name, "obj");
                if (Directory.Exists(objPath))
                    Directory.Delete(objPath, true);

                InitializeSubComponents();
            });
        }

        public ICommand CloseCommand { get; }
        public ICommand CompileCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand MaximizeCommand { get; }
        public ICommand CompileCancellCommand { get; }
        public ICommand SelectSubGraphCommand { get; }
        public ICommand OpenInFileExplorerCommand { get; }
        public ICommand OnLoadedCommand { get; }
        public ICommand CleanObjsCommand { get; }

        public InputReservuarOutputTreeViewModel InputReservuarOutputTreeViewModel { get; }

        [ObservableProperty]
        private bool compilationInProgress = false;
        [ObservableProperty]
        private bool cancellCompilationInProgress = false;

        [ObservableProperty]
        private string workspaceRootPath;

        public void InitializeSubComponents()
        {
            WorkspaceRootPath = string.Empty;
            WorkspaceRootPath = _workspaceHandlerService.Workspace.Name;
        }
    }
}
