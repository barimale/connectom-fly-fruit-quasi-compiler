using Brain.Compilator.Model;
using Brain.Compilator.Services;
using Brain.Compilator.Services.Abstraction;
using CommunityToolkit.Mvvm.Messaging;
using ConnectomQuasiCompiler.Model;
using ConnectomQuasiCompiler.Model.InternalMessages;
using ConnectomQuasiCompiler.Services.Abstraction;
using QuikGraph;
using QuikGraph.Algorithms;
using System.IO;

namespace ConnectomQuasiCompiler.Services
{
    public class WorkspaceHandlerService : IWorkspaceHandlerService
    {
        private readonly IDataConverterService _listConverterService;

        private Workspace _workspace;

        public event Action<string>? ProgressChanged;


        private WorkspaceHandlerService()
        {
            _workspace = new Workspace();
        }

        public WorkspaceHandlerService(IDataConverterService listConverterService)
            : this()
        {
            _listConverterService = listConverterService;
        }

        public Workspace Workspace => _workspace;

        public async Task<bool> GenerateList(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            _workspace.ListNeighberhood = await Task.Run(async() => await _listConverterService.GenerateList(_workspace.OriginalConnections), ct);
            return true;
        }

        public async Task<bool> GenerateGraph(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            _workspace.Graph = await Task.Run(() => _listConverterService.GenerateGraph(_workspace.ListNeighberhood), ct);
            return true;
        }

        public async Task<bool> GenerateMatrix(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            _workspace.NeigberhoodMatrix = await Task.Run(()=>
            {
                return _listConverterService.GenerateMatrix(_workspace.ListNeighberhood);
            }, ct);

            return true;
        }

        public async Task<bool> LoadInputNeuronsAsArray(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            _workspace.InputNeurons = await FileLoader
                .LoadToLongArrayAsync(_workspace.InputNeuronsPath, ct)
                .ToArrayAsync(ct);

            return true;
        }

        public async Task<bool> LoadOutputNeuronsAsArray(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            _workspace.OutputNeurons = await FileLoader
                .LoadToLongArrayAsync(_workspace.OutputNeuronsPath, ct)
                .ToArrayAsync(ct);

            return true;
        }

        public async Task<bool> LoadToConnectionsList(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            _workspace.OriginalConnections = await FileLoader
                .LoadAsync(this._workspace.MainPath, ct)
                .ToListAsync(ct);

            return true;
        }

        public async Task LoadToMatrix(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            _workspace.MatrixRepresentative = await Task.Run(() =>
                    new MatrixRepresentative(
                        _workspace.INPUT,
                        _workspace.RESERVUAR,
                        _workspace.OUTPUT), ct);
        }

        public async Task PrepareIRO(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            var taskA = Task.Run(() =>
            {
                var inputs = _workspace.InputNeurons.ToHashSet();

                _workspace.INPUT = _workspace.OriginalConnections
                    .AsParallel()
                    .Where(x => inputs.Contains(x.PostRootId))
                    .ToList();
            }, ct);

            var taskB = Task.Run(() =>
            {
                var outputs = _workspace.OutputNeurons.ToHashSet();

                _workspace.OUTPUT = _workspace.OriginalConnections
                    .AsParallel()
                    .Where(x => outputs.Contains(x.PostRootId))
                    .ToList();
            }, ct);

            var taskC = Task.Run(() =>
            {
                _workspace.RESERVUAR = _workspace.OriginalConnections
                .ToList();
            }, ct);

            await Task.WhenAll(taskA, taskB, taskC);
        }

        public void Reset()
        {
            _workspace = new Workspace();
            GC.Collect();
        }

        public void SetInputNeuronsPath(string path)
        {
            _workspace.InputNeuronsPath = path;   
        }

        public void SetMainPath(string mainPath)
        {
            _workspace.MainPath = mainPath;
        }

        public void SetName(string name)
        {
            _workspace.Name = name;
        }

        public void SetOutputNeuronsPath(string path)
        {
            _workspace.OutputNeuronsPath = path;
        }

        public async Task LoadToGremlin(string endpoint, int port)
        {
            var service = new GremlinLoader(endpoint, port);
            service.ProgressChanged += (message) =>
            {
                ProgressChanged?.Invoke(message);
            };

            await service.LoadAsync(_workspace.RESERVUAR, _workspace.Id);
        }

        public async Task LoadToNeo4j(string endpoint, string username, string password)
        {
            var service = new Neo4jLoader(endpoint, username, password);
            service.ProgressChanged += (message) =>
            {
                ProgressChanged?.Invoke(message);
            };

            await service.LoadAsync(_workspace.RESERVUAR, _workspace.Id);
        }

        public async Task WriteWorkspace(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            await Task.Run(async() =>
            {
                if(Directory.Exists(_workspace.Name))
                    Directory.Delete(_workspace.Name, true);

                Directory.CreateDirectory(_workspace.Name);
                await _workspace.WriteMetadata(Path.Combine(_workspace.Name, "workspace.json"));
                
                if(Directory.Exists(_workspace.InputsWorkspacePath))
                    Directory.Delete(_workspace.InputsWorkspacePath, true);

                Directory.CreateDirectory(_workspace.InputsWorkspacePath);
                await _workspace.CopyInputs(_workspace.InputsWorkspacePath);
            }, ct);
        }

        public async Task Compile(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            await Task.Run(async () =>
            {
                WeakReferenceMessenger.Default.Send(
                    new LogsMessage("Kompilacja: utworzenie struktury katalogów..."));
                if (Directory.Exists(Path.Combine(_workspace.Name, "obj")))
                    Directory.Delete(Path.Combine(_workspace.Name, "obj"), true);

                WeakReferenceMessenger.Default.Send(
                    new LogsMessage("Kompilacja: rozpoczęcie generowania obj..."));
                Directory.CreateDirectory(Path.Combine(_workspace.Name, "obj"));
                await _workspace.WriteObjs(Path.Combine(_workspace.Name, "obj"), ct);

                // WIP
            }, ct);
        }

        public void Initialize()
        {
            _workspace.Id = Guid.NewGuid().ToString();
        }

        public async Task AnalyzeMatrix(CancellationToken ct, int maximalSize = 10000)
        {
            ct.ThrowIfCancellationRequested();

            await Task.Run(() =>
            {
                if(_workspace.NeigberhoodMatrix.RowCount < maximalSize)
                {
                    var result = _workspace.NeigberhoodMatrix.Evd();
                }
            });
        }

        public async Task<bool> ValidateWorkspace()
        {
            await LoadInputNeuronsAsArray(default);
            await LoadOutputNeuronsAsArray(default);
            await LoadToConnectionsList(default);
            await GenerateList(default);
            await GenerateGraph(default);
            var result = FindPath(
                _workspace.Graph, 
                _workspace.InputNeurons,
                _workspace.OutputNeurons.ToHashSet());

            return result != null && result.Count > 0;
        }

        private List<long>? FindPath(
            AdjacencyGraph<long, Edge<long>> graph,
            IEnumerable<long> inputNeurons,
            HashSet<long> outputNeuronIds)
            {
                foreach (var input in inputNeurons)
                {
                    var bfs = graph.ShortestPathsDijkstra(
                        e => 1,
                        input);

                    foreach (var outputId in outputNeuronIds)
                    {
                        var output = graph.Vertices.FirstOrDefault(x => x == outputId);

                        if (output == null)
                            continue;

                        if (bfs(output, out IEnumerable<Edge<long>> pathEdges))
                        {
                            var path = new List<long> { input };

                            foreach (var edge in pathEdges)
                            {
                                path.Add(edge.Target);
                            }

                            return path;
                        }
                    }
                }

                return null;
            }
        }
}
