using Brain.Compilator.Model;
using MathNet.Numerics.LinearAlgebra.Double;
using QuikGraph;
using System.Collections.Concurrent;

namespace Brain.Compilator.Services.Abstraction
{
    public interface IDataConverterService
    {
        Task<ConcurrentDictionary<long, List<FlyWireConnection>>> GenerateList(List<FlyWireConnection> inputConnections);
        SparseMatrix GenerateMatrix(ConcurrentDictionary<long, List<FlyWireConnection>> graph);
        AdjacencyGraph<long, Edge<long>> GenerateGraph(ConcurrentDictionary<long, List<FlyWireConnection>> listaSasiedztwa);
    }
}