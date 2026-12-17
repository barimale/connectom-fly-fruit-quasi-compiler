using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using ConnectomQuasiCompiler.Helpers;
using ConnectomQuasiCompiler.Model.InternalMessages;
using ConnectomQuasiCompiler.Services.Abstraction;
using ConnectomQuasiCompiler.Services.StateMachines.MainWindow.Model;
using Stateless;
using System.Windows;
using System.Windows.Input;

namespace ConnectomQuasiCompiler.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IWorkspaceHandlerService _workspaceHandlerService;
        private readonly Lazy<WorkspaceIsLoadingViewModel> _workspaceIsLoadingViewModel;
        private readonly Lazy<CreateOrOpenWorkspaceViewModel> _createOrOpenWorkspaceViewModel;
        private readonly Lazy<WorkspaceViewModel> _workspaceViewModel;
        private readonly StateMachine<MainWindowStates, MainWindowTriggers> _stateMachine = new StateMachine<MainWindowStates, MainWindowTriggers>(MainWindowStates.CreateOrLoad);
        private object _currentView;

        public MainViewModel(
            Lazy<WorkspaceIsLoadingViewModel> workspaceIsLoadingViewModel,
            Lazy<CreateOrOpenWorkspaceViewModel> createOrOpenWorkspaceViewModel, 
            Lazy<WorkspaceViewModel> workspaceViewModel,
            IWorkspaceHandlerService workspaceHandlerService)
        {
            _createOrOpenWorkspaceViewModel = createOrOpenWorkspaceViewModel;
            _workspaceViewModel = workspaceViewModel;
            _workspaceIsLoadingViewModel = workspaceIsLoadingViewModel;
            _workspaceHandlerService = workspaceHandlerService;

            _stateMachine.Configure(MainWindowStates.CreateOrLoad)
                .OnActivate(() =>
                {
                    CurrentView = _createOrOpenWorkspaceViewModel.Value;
                    MaximizeEnabled = false;
                    _workspaceHandlerService.Reset();
                })
               .OnEntry(() =>
               {
                   CurrentView = _createOrOpenWorkspaceViewModel.Value;
                   MaximizeEnabled = false;
                   _workspaceHandlerService.Reset();
                   Application.Current.MainWindow.WindowState = WindowState.Normal;
               })
               .OnEntryFrom(MainWindowTriggers.WorkspaceCancelled, () => _workspaceHandlerService.Reset())
               .Permit(MainWindowTriggers.WorkspaceDefined, MainWindowStates.WorkspaceIsLoading);

            _stateMachine.Configure(MainWindowStates.WorkspaceIsLoading)
                .OnEntry(() =>
                {
                    //var result = _workspaceHandlerService.ValidateWorkspace();
                    //if (result)
                    CurrentView = _workspaceIsLoadingViewModel.Value;
                    MaximizeEnabled = false;
                })
                .Permit(MainWindowTriggers.WorkspaceCancelled, MainWindowStates.CreateOrLoad)
                .Permit(MainWindowTriggers.WorkspaceDefined, MainWindowStates.WorkspaceLoaded);

            _stateMachine.Configure(MainWindowStates.WorkspaceLoaded)
                .OnEntry(() =>
                {
                    CurrentView = _workspaceViewModel.Value;
                    MaximizeEnabled = true;
                })
                .Permit(MainWindowTriggers.WorkspaceClosed, MainWindowStates.CreateOrLoad);

            _stateMachine.OnTransitioned((t) =>
            {
                OnPropertyChanged(nameof(CurrentState));
            });

            // Komendy prze³¹czaj¹ce widoki
            ShowHomeCommand = new RelayCommand(async () => await _stateMachine.FireAsync(MainWindowTriggers.WorkspaceClosed));
            ShowSettingsCommand = new RelayCommand(async () => await _stateMachine.FireAsync(MainWindowTriggers.WorkspaceDefined));

            WeakReferenceMessenger.Default.Register<StateMachineTriggerMessage>(
                this,
                (recipient, message) => Receive(message)
            );
            
            _stateMachine.Activate();
        }

        public void Receive(StateMachineTriggerMessage message)
        {
            _stateMachine.Fire(message.Trigger);

            OnPropertyChanged(nameof(CurrentState));
        }

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public string CurrentState => AppTitleHelper.GenerateTitle(_stateMachine.State);

        [ObservableProperty]
        public bool maximizeEnabled = false;

        public ICommand ShowHomeCommand { get; }
        public ICommand ShowSettingsCommand { get; }

        public void ExitWorkspace()
        {
            _stateMachine.Fire(MainWindowTriggers.WorkspaceClosed);
        }

        public void OpenWorkspace()
        {
            _stateMachine.Fire(MainWindowTriggers.WorkspaceDefined);
        }
    }
}
