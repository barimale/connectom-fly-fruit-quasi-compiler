namespace BrainAnalyzer.Model
{
    public class NeuronGraph
    {
        public Dictionary<long, List<NeuronEdge>> Edges { get; }
            = new();

        public void AddConnection(FlyWireConnection connection)
        {
            if (!Edges.ContainsKey(connection.PreRootId))
            {
                Edges[connection.PreRootId] = new List<NeuronEdge>();
            }

            Edges[connection.PreRootId].Add(
                new NeuronEdge
                {
                    TargetNeuronId = connection.PostRootId,
                    Weight = connection.SynCount
                });
        }

        public void AddConnections(IEnumerable<FlyWireConnection> connections)
        {
            foreach (var connection in connections)
            {
                AddConnection(connection);
            }
        }

        public IReadOnlyList<NeuronEdge> GetOutgoingConnections(long neuronId)
        {
            if (Edges.TryGetValue(neuronId, out var connections))
            {
                return connections;
            }

            return Array.Empty<NeuronEdge>();
        }

        public IEnumerable<IReadOnlyList<NeuronPathStep>> GetAllPaths(long inputNeuronId, long outputNeuronId, int maxDepth = 1000)
        {
            if (maxDepth < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxDepth), "Maximum path depth cannot be negative.");
            }

            if (inputNeuronId == outputNeuronId)
            {
                yield break;
            }

            if (maxDepth == 0)
            {
                yield break;
            }

            var path = new List<NeuronPathStep> { new(inputNeuronId) };
            var visitedNeuronIds = new HashSet<long> { inputNeuronId };
            var stack = new Stack<PathFrame>();
            stack.Push(new PathFrame(inputNeuronId, 0));

            while (stack.Count > 0)
            {
                var frame = stack.Peek();
                var currentNeuronId = frame.NeuronId;

                if (currentNeuronId == outputNeuronId)
                {
                    yield return path.ToArray();
                    stack.Pop();
                    Backtrack(frame);
                    continue;
                }

                if (path.Count - 1 >= maxDepth)
                {
                    stack.Pop();
                    Backtrack(frame);
                    continue;
                }

                var outgoingConnections = GetOutgoingConnections(currentNeuronId);
                if (frame.NextEdgeIndex >= outgoingConnections.Count)
                {
                    stack.Pop();
                    Backtrack(frame);
                    continue;
                }

                var edge = outgoingConnections[frame.NextEdgeIndex++];
                if (!frame.SeenTargetNeuronIds.Add(edge.TargetNeuronId)
                    || !visitedNeuronIds.Add(edge.TargetNeuronId))
                {
                    continue;
                }

                path.Add(new NeuronPathStep(edge.TargetNeuronId, edge.Weight));
                stack.Push(new PathFrame(edge.TargetNeuronId, 0, edge));
            }

            void Backtrack(PathFrame frame)
            {
                if (frame.ParentEdge is null)
                {
                    return;
                }

                path.RemoveAt(path.Count - 1);
                visitedNeuronIds.Remove(frame.ParentEdge.TargetNeuronId);
            }
        }

        private sealed class PathFrame
        {
            public PathFrame(long neuronId, int nextEdgeIndex, NeuronEdge? parentEdge = null)
            {
                NeuronId = neuronId;
                NextEdgeIndex = nextEdgeIndex;
                ParentEdge = parentEdge;
            }

            public long NeuronId { get; }

            public int NextEdgeIndex { get; set; }

            public NeuronEdge? ParentEdge { get; }

            public HashSet<long> SeenTargetNeuronIds { get; } = new();
        }

    }
}
