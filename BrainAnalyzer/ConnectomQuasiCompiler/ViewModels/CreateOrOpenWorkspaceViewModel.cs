using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using ConnectomQuasiCompiler.Helpers;
using ConnectomQuasiCompiler.Model.InternalMessages;
using ConnectomQuasiCompiler.Services;
using ConnectomQuasiCompiler.Services.Abstraction;
using ConnectomQuasiCompiler.Services.StateMachines.MainWindow.Model;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Input;

namespace ConnectomQuasiCompiler.ViewModels
{
    public partial class CreateOrOpenWorkspaceViewModel : ObservableValidator
    {
        private readonly IWorkspaceHandlerService _workspaceHandlerService;

        [MinLength(8)]
        [MaxLength(100)]
        [Required(ErrorMessage = "Sciezka jest wymagana.")]
        [NotifyDataErrorInfo]
        [ObservableProperty]
        private string mainPath = string.Empty; //"P:\\c.csv"; // mini.csv
        public string MainPathError => GetErrors(nameof(MainPath)).Any() ? GetErrors(nameof(MainPath)).First().ErrorMessage : string.Empty;
        public bool MainPathWithNoErrors => MainPathError == string.Empty;

        [MinLength(8)]
        [MaxLength(100)]
        [Required(ErrorMessage = "Sciezka jest wymagana.")]
        [NotifyDataErrorInfo]
        [ObservableProperty]
        private string inputNeuronsPath = string.Empty; // "P:\\i.csv";
        public string InputNeuronsPathError => GetErrors(nameof(InputNeuronsPath)).Any() ? GetErrors(nameof(InputNeuronsPath)).First().ErrorMessage : string.Empty;
        public bool InputNeuronsPathWithNoErrors => InputNeuronsPathError == string.Empty;


        [MinLength(8)]
        [MaxLength(100)]
        [Required(ErrorMessage = "Sciezka jest wymagana.")]
        [NotifyDataErrorInfo]
        [ObservableProperty]
        private string outputNeuronsPath = string.Empty; // "P:\\o.csv";
        public string OutputNeuronsPathError => GetErrors(nameof(OutputNeuronsPath)).Any() ? GetErrors(nameof(OutputNeuronsPath)).First().ErrorMessage : string.Empty;
        public bool OutputNeuronsPathWithNoErrors => OutputNeuronsPathError == string.Empty;

        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        [NotifyDataErrorInfo]
        [ObservableProperty]
        private string workspaceName = string.Empty; //"P:\\Connectom Muszki Owocówki";
        public string WorkspaceNameError => GetErrors(nameof(WorkspaceName)).Any() ? GetErrors(nameof(WorkspaceName)).First().ErrorMessage : string.Empty;
        public bool WorkspaceNameWithNoErrors => WorkspaceNameError == string.Empty;

        public CreateOrOpenWorkspaceViewModel(IWorkspaceHandlerService workspaceHandlerService)
        {
            _workspaceHandlerService = workspaceHandlerService;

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

            OpenCommand = new RelayCommand(async () =>
            {
                ValidateAllProperties();
                if (HasErrors)
                {
                    return;
                }

                _workspaceHandlerService.SetInputNeuronsPath(InputNeuronsPath);
                _workspaceHandlerService.SetOutputNeuronsPath(OutputNeuronsPath);
                _workspaceHandlerService.SetMainPath(MainPath);
                _workspaceHandlerService.SetName(WorkspaceName);
                _workspaceHandlerService.Initialize();

                //var result = await _workspaceHandlerService.ValidateWorkspace();
                //if (!result)
                //{
                //    var msgBox = MsgBoxHelper
                //      .Show("Błąd walidacji głębokiej",
                //      caption: "Walidacja",
                //      icon: MessageBoxImage.Error,
                //      buttons: MessageBoxButton.OK);

                //    return;
                //}

                WeakReferenceMessenger.Default.Send(
                    new StateMachineTriggerMessage(MainWindowTriggers.WorkspaceDefined));
            });
        }

        public ICommand OpenCommand { get; }
        public ICommand ExitCommand { get; }

        partial void OnMainPathChanged(string value)
        {
            ValidateProperty(value, nameof(MainPath));

            OnPropertyChanged(nameof(MainPathError));
            OnPropertyChanged(nameof(MainPathWithNoErrors));
        }

        partial void OnWorkspaceNameChanged(string value)
        {
            ValidateProperty(value, nameof(WorkspaceName));

            OnPropertyChanged(nameof(WorkspaceNameError));
            OnPropertyChanged(nameof(WorkspaceNameWithNoErrors));
        }

        partial void OnInputNeuronsPathChanged(string value)
        {
            ValidateProperty(value, nameof(InputNeuronsPath));

            OnPropertyChanged(nameof(InputNeuronsPathError));
            OnPropertyChanged(nameof(InputNeuronsPathWithNoErrors));
        }

        partial void OnOutputNeuronsPathChanged(string value)
        {
            ValidateProperty(value, nameof(OutputNeuronsPath));

            OnPropertyChanged(nameof(OutputNeuronsPathError));
            OnPropertyChanged(nameof(OutputNeuronsPathWithNoErrors));
        }

        public void Initialize(string[] args)
        {
            for (int i = 0; i < args.Length - 1; i++)
            {
                switch (args[i])
                {
                    case "--i":
                        InputNeuronsPath = args[++i];
                        break;

                    case "--o":
                        OutputNeuronsPath = args[++i];
                        break;

                    case "--c":
                        MainPath = args[++i];
                        break;
                }
            }

            WorkspaceName = string.Empty;
        }
    }
}
