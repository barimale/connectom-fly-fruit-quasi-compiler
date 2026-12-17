using ConnectomQuasiCompiler.Model;

namespace ConnectomQuasiCompiler.Services.Abstraction
{
    public interface IWorkspaceHandlerService
    {
        event Action<string>? ProgressChanged;
        Workspace Workspace { get; }
        Task<bool> LoadToConnectionsList(CancellationToken ct);
        Task<bool> LoadInputNeuronsAsArray(CancellationToken ct);
        Task<bool> LoadOutputNeuronsAsArray(CancellationToken ct);
        void Reset();
        void SetMainPath(string mainPath);
        void SetName(string name);
        void SetInputNeuronsPath(string input);
        void SetOutputNeuronsPath(string output);
        Task PrepareIRO(CancellationToken ct);
        Task LoadToMatrix(CancellationToken ct);
        Task<bool> GenerateList(CancellationToken ct);
        Task<bool> GenerateMatrix(CancellationToken ct);
        Task<bool> GenerateGraph(CancellationToken ct);
        Task LoadToGremlin(string endpoint, int port);
        Task WriteWorkspace(CancellationToken ct);
        Task Compile(CancellationToken ct);
        void Initialize();
        Task AnalyzeMatrix(CancellationToken ct, int maximalSize = 10000);
        Task LoadToNeo4j(string endpoint, string username, string password);
        Task<bool> ValidateWorkspace();
    }
}
