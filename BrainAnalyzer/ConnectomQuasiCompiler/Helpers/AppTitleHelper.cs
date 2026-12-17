using ConnectomQuasiCompiler.Services.StateMachines.MainWindow.Model;

namespace ConnectomQuasiCompiler.Helpers
{
    public static class AppTitleHelper
    {
        private const string TITLE = "Connectom Quasi Compiler";
        public static string GenerateTitle(MainWindowStates state)
        {
            return $"{TITLE} - {state.ToString()}";
        }
    }
}
