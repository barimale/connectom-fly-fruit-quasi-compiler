using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using ConnectomQuasiCompiler.Model.InternalMessages;
using ConnectomQuasiCompiler.Services.Abstraction;
using ConnectomQuasiCompiler.Services.StateMachines.MainWindow.Model;
using System.Configuration;
using System.Windows.Input;

namespace ConnectomQuasiCompiler.ViewModels
{
    public partial class WorkspaceIsLoadingViewModel : ObservableObject
    {
        private readonly IWorkspaceHandlerService _workspaceHandlerService;
        private CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromMinutes(
            int.Parse(ConfigurationManager.AppSettings["cancelTimeout"])));

        [ObservableProperty]
        private string loadingStep;

        public WorkspaceIsLoadingViewModel(
            IWorkspaceHandlerService workspaceHandlerService)
        {
            _workspaceHandlerService = workspaceHandlerService;

            CancellCommand = new RelayCommand(() =>
            {
                cts.Cancel();
            });

            LoadCommand = new RelayCommand(async () =>
            {
                 cts = new CancellationTokenSource(TimeSpan.FromMinutes(
            int.Parse(ConfigurationManager.AppSettings["cancelTimeout"])));

                await StartLoadingAsync(cts.Token);
            });

        }

        public async Task StartLoadingAsync(CancellationToken ct)
        {
            var isOk = false;
            try
            {
                LoadingStep = $"Wczytywanie neuronów wejściowych...";
                await _workspaceHandlerService.LoadInputNeuronsAsArray(ct);
                LoadingStep = $"Wczytywanie neuronów wyjściowych...";
                await _workspaceHandlerService.LoadOutputNeuronsAsArray(ct);
                LoadingStep = $"Wczytywanie połączeń...";
                await _workspaceHandlerService.LoadToConnectionsList(ct);
                LoadingStep = $"Przygotowanie list INPUT, RESERVUAR i OUTPUT...";
                await _workspaceHandlerService.PrepareIRO(ct);
                LoadingStep = $"Konwertowanie do listy sąsiedztwa...";
                await _workspaceHandlerService.GenerateList(ct);
                LoadingStep = $"Konwertowanie do reprezentacji macierzowej...";
                await _workspaceHandlerService.GenerateMatrix(ct);
                LoadingStep = $"Importowanie danych do reprezentacji grafowej...";
                await _workspaceHandlerService.GenerateGraph(ct);
                //LoadingStep = $"Importowanie danych do Neo4j...";
                //_workspaceHandlerService.ProgressChanged += (message) =>
                //{
                //    var d = (int)Convert.ToDecimal(message);
                //    LoadingStep = $"Importowanie danych do Gremlina... {d}%";
                //};
                //await _workspaceHandlerService.LoadToGremlin(
                //    ConfigurationManager.AppSettings["gremlin_endpoint"],
                //    int.Parse(ConfigurationManager.AppSettings["gremlin_port"]));
                //LoadingStep = $"Zapis workspace do plików...";
                //await _workspaceHandlerService.WriteWorkspace(ct); 
                //_workspaceHandlerService.ProgressChanged += (message) =>
                //{
                //    LoadingStep = $"Importowanie danych do Neo4j... {message}%";
                //};
                //await _workspaceHandlerService.LoadToNeo4j(
                //    ConfigurationManager.AppSettings["neo_endpoint"],
                //    ConfigurationManager.AppSettings["neo_username"],
                //    ConfigurationManager.AppSettings["neo_password"]);
                LoadingStep = $"Zapis workspace do plików...";
                await _workspaceHandlerService.WriteWorkspace(ct);
                //LoadingStep = $"Analiza wektorów własnych macierzy...";
                //await _workspaceHandlerService.AnalyzeMatrix(ct);
                isOk = true;
            }
            catch (TaskCanceledException tce)
            {
                isOk = false;
            }
            catch (Exception ex)
            {
                isOk = false;
            }
            finally
            {
                if (isOk)
                {
                    WeakReferenceMessenger.Default.Send(
                   new StateMachineTriggerMessage(MainWindowTriggers.WorkspaceDefined));
                }
                else
                {
                    WeakReferenceMessenger.Default.Send(
                   new StateMachineTriggerMessage(MainWindowTriggers.WorkspaceCancelled));
                }
            }
        }

        public ICommand CancellCommand { get; }
        public ICommand LoadCommand { get; }

    }
}
