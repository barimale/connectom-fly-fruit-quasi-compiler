using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using ConnectomQuasiCompiler.Model.InternalMessages;
using System.Collections.ObjectModel;
using System.Windows;

namespace ConnectomQuasiCompiler.ViewModels
{
    public partial class LogsViewModel : ObservableObject
    {
        [ObservableProperty]
        private string loadingStep;

        public LogsViewModel()
        {
            WeakReferenceMessenger.Default.Register<LogsMessage>(
                this,
                (recipient, message) => Receive(message)
            );
        }

        public ObservableCollection<string> Logs { get; } = new();


        public void Receive(LogsMessage message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                Logs.Add($"{DateTime.UtcNow} {message.LogLine}");
            });
        }
    }
}
