using Brain.Compilator.Model;
using Brain.Compilator.Services.Abstraction;
using GraphX.Common;
using MathNet.Numerics.LinearAlgebra.Double;
using QuikGraph;
using System.Collections.Concurrent;

namespace Brain.Compilator.Services
{
    public class DataConverterService : IDataConverterService
    {
        public async Task<ConcurrentDictionary<long, List<FlyWireConnection>>> GenerateList(List<FlyWireConnection> inputConnections)
        {
            var listaSasiedztwa = new ConcurrentDictionary<long, List<FlyWireConnection>>();
            inputConnections
                .GroupBy(x => x.PreRootId)
                .AsParallel()
                .ForAll(g =>
                {
                    listaSasiedztwa.TryAdd(g.Key, g.ToList());
                });

            return listaSasiedztwa;
        }

        public SparseMatrix GenerateMatrix(
    ConcurrentDictionary<long, List<FlyWireConnection>> listaSasiedztwa)
        {
            // Zbierz wszystkie unikalne neurony
            var nodeIds = new HashSet<long>();

            foreach (var nodeId in listaSasiedztwa.Keys)
                nodeIds.Add(nodeId);

            foreach (var connections in listaSasiedztwa.Values)
            {
                foreach (var connection in connections)
                    nodeIds.Add(connection.PostRootId);
            }

            // Mapowanie: RootId -> indeks w macierzy
            var index = new Dictionary<long, int>(nodeIds.Count);

            int idx = 0;
            foreach (var nodeId in nodeIds)
            {
                index[nodeId] = idx++;
            }

            // Równoległe przygotowanie wpisów do macierzy
            var entries = listaSasiedztwa
                .AsParallel()
                .SelectMany(kvp =>
                {
                    int row = index[kvp.Key];

                    return kvp.Value.Select(connection =>
                        Tuple.Create(
                            row,
                            index[connection.PostRootId],
                            (double)connection.SynCount));
                })
                .ToArray();

            // Utworzenie SparseMatrix w jednym kroku
            return SparseMatrix.OfIndexed(
                nodeIds.Count,
                nodeIds.Count,
                entries);
        }

        public AdjacencyGraph<long, Edge<long>> GenerateGraph(
            ConcurrentDictionary<long, List<FlyWireConnection>> listaSasiedztwa)
        {
            var graph = new AdjacencyGraph<long, Edge<long>>(true);

            // Zbierz wszystkie neurony
            var nodeIds = new HashSet<long>();

            foreach (var preRootId in listaSasiedztwa.Keys)
            {
                nodeIds.Add(preRootId);
            }

            foreach (var connections in listaSasiedztwa.Values)
            {
                foreach (var connection in connections)
                {
                    nodeIds.Add(connection.PostRootId);
                }
            }

            // Dodanie wszystkich wierzchołków
            graph.AddVertexRange(nodeIds);

            // Dodanie wszystkich krawędzi
            foreach (var (preRootId, connections) in listaSasiedztwa)
            {
                foreach (var connection in connections)
                {
                    graph.AddEdge(
                        new Edge<long>(
                            preRootId,
                            connection.PostRootId));
                }
            }

            return graph;
        }
    }
}
