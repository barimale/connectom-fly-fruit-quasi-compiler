using MathNet.Numerics.LinearAlgebra.Double;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Brain.Compilator.Model.Abstraction
{
    public class BaseCollection: List<FlyWireConnection>
    {
        public BaseCollection(List<FlyWireConnection> connections)
                    : base(connections)
        {
            // intentionally left blank
        }

        public List<FlyWireConnection> Connections => this;

        public SparseMatrix Matrix { get; protected set; }

        public double GetMaxWeight()
        {
            return Matrix.Enumerate().Max();
        }

        public void PruneConnections(double minimalWeight)
        {
           foreach(var row in Matrix.EnumerateRowsIndexed())
            {
                for (int col = 0; col < Matrix.ColumnCount; col++)
                {
                    if (row.Item2[col] < minimalWeight)
                    {
                        Matrix[row.Item1, col] = 0;
                    }
                }
            }
        }

        protected void GenerateIndexes()
        {
            var index = 0;
            this.ForEach(x =>
            {
                var found = this.FirstOrDefault(xx => xx.PreRootId == x.PreRootId && xx.Id > 0);

                if (found != null)
                {
                   x.Id = found.Id;
                }
                else
                {
                    x.Id = index;
                    index++;
                }
            });
        }

        public async Task SaveToFile(string filePath)
        {
            using var writer = new StreamWriter(filePath);

            for (int row = 0; row < Matrix.RowCount; row++)
            {
                var line = new StringBuilder();

                for (int col = 0; col < Matrix.ColumnCount; col++)
                {
                    if (col > 0)
                        line.Append(',');

                    line.Append((long)Matrix[row, col]);
                }

                await writer.WriteLineAsync(line.ToString());
            }
        }

        protected void GenerateMatrix()
        {
            var graph = this
                .GroupBy(x => x.PreRootId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.PostRootId).ToList());

            var nodes = graph.Keys
                .Union(graph.Values.SelectMany(x => x))
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            var index = nodes
                .Select((id, i) => new { id, i })
                .ToDictionary(x => x.id, x => x.i);

            var weights = this
                 .GroupBy(c => (c.PreRootId, c.PostRootId))
                 .ToDictionary(
                     g => g.Key,
                     g => g.Sum(x => x.SynCount));

            var matrix = SparseMatrix.Create(
                nodes.Count,
                nodes.Count,
                0);

            foreach (var (source, targets) in graph)
            {
                int row = index[source];
                foreach (var target in targets)
                {
                    int col = index[target];
                    var weight = weights.TryGetValue((source, target), out var w) ? w : 1;
                    matrix[row, col] = weight;
                }
            }

            Matrix = matrix;
        }
    }
}
