using ConnectomQuasiCompiler.Services.StateMachines.MainWindow.Model;

namespace ConnectomQuasiCompiler.Model.InternalMessages
{
    public class StateMachineTriggerMessage
    {
        public MainWindowTriggers Trigger { get; }

        public StateMachineTriggerMessage(MainWindowTriggers trigger)
        {
            Trigger = trigger;
        }
    }
}