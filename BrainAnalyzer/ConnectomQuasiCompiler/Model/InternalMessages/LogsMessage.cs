namespace ConnectomQuasiCompiler.Model.InternalMessages
{
    public class LogsMessage
    {
        public LogsMessage(string logLine)
        {
            LogLine = logLine;
        }

        public string LogLine { get; }
    }
}