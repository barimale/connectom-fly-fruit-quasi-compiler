using Brain.Compilator.Model;
using MathNet.Numerics.LinearAlgebra.Double;
using QuikGraph;
using System.Collections.Concurrent;
using System.IO;
using System.Text.Json;
using Brain.Compilator.Extensions;

namespace ConnectomQuasiCompiler.Model
{
    public class Workspace
    {
        // Paths (metadata)
        public string Id { get; set; }
        public string MainPath { get; set; }
        public string InputNeuronsPath { get; set; }
        public string OutputNeuronsPath { get; set; }
        public string Name { get; set; }

        // Poboczne dane
        public string InputsWorkspacePath => Path.Combine(this.Name, "inputs");
        public string InputsFileName { get; set; }
        public string OutputsFileName { get; set; }
        public string MainFileName { get; set; }
        public List<FlyWireConnection> Subgraph { get; set; } = new List<FlyWireConnection>();

        // Data
        public List<FlyWireConnection> OriginalConnections { get; set; }
        public long[] InputNeurons { get; set; }
        public long[] OutputNeurons { get; set; }

        // INPUT, RESEVUAR, OUTPUT
        public List<FlyWireConnection> INPUT { get; set; }
        public List<FlyWireConnection> RESERVUAR { get; set; }
        public List<FlyWireConnection> OUTPUT { get; set; }

        // template
        public MatrixRepresentative MatrixRepresentative { get; set; }

        // lista sasiedztwa
        public ConcurrentDictionary<long, List<FlyWireConnection>> ListNeighberhood { get; set; } = new ConcurrentDictionary<long, List<FlyWireConnection>>();
        public ConcurrentDictionary<long, List<FlyWireConnection>> ListNeighberhoodReservuar => ListNeighberhood;
        public ConcurrentDictionary<long, List<FlyWireConnection>> ListNeighberhoodInput
        {
            get
            {
                var inputIds = INPUT
                    .Select(x => x.PreRootId)
                    .ToHashSet();

                return new ConcurrentDictionary<long, List<FlyWireConnection>>(
                    ListNeighberhood
                        .Where(x => inputIds.Contains(x.Key))
                );
            }
        }

        public ConcurrentDictionary<long, List<FlyWireConnection>> ListNeighberhoodOutput
        {
            get
            {
                var inputIds = OUTPUT
                    .Select(x => x.PreRootId)
                    .ToHashSet();

                var result = new ConcurrentDictionary<long, List<FlyWireConnection>>(
                    ListNeighberhood
                        .Where(x => inputIds.Contains(x.Key))
                );

                return result;
            }
        }

        // macierz sasiedztwa
        public SparseMatrix NeigberhoodMatrix { get; set; }
        // graf
        public AdjacencyGraph<long, Edge<long>> Graph { get; set; }

        public async Task WriteMetadata(string path)
        {
            var content = JsonSerializer.Serialize(new WorkspaceMetaData()
            {
                MainPath = this.MainPath,
                InputNeuronsPath = this.InputNeuronsPath,
                OutputNeuronsPath = this.OutputNeuronsPath,
                Name = this.Name,
                Id = this.Id
            });

            await File.WriteAllTextAsync(path, content);
        }

        public async Task CopyInputs(string inputsPath)
        {
            await Task.Run(() =>
            {
                InputsFileName = Path.GetFileName(InputNeuronsPath);
                File.Copy(InputNeuronsPath, Path.Combine(inputsPath, InputsFileName));
                OutputsFileName = Path.GetFileName(OutputNeuronsPath);
                File.Copy(OutputNeuronsPath, Path.Combine(inputsPath, OutputsFileName));
                MainFileName = Path.GetFileName(MainPath);
                File.Copy(MainPath, Path.Combine(inputsPath, MainFileName));
            });
        }

        internal async Task WriteObjs(string path, CancellationToken ct)
        {
            if(NeigberhoodMatrix.RowCount < 10_000)
            {
                await NeigberhoodMatrix.SparseMatrixToFileAsArray(Path.Combine(path, "macierz-sasiedztwa.csv"), ct);
            }
            else
            {
                await NeigberhoodMatrix.SparseMatrixToFileViaSubFilesAsArray(Path.Combine(path, "macierz-sasiedztwa.csv"), ct);
            }

        }
    }
}
