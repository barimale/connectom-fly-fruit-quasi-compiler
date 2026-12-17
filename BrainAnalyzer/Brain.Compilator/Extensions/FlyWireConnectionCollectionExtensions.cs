namespace Brain.Compilator.Extensions
{
    public static class FlyWireConnectionCollectionExtensions
    {
        public static string ExtractInputs(
            this List<Model.FlyWireConnection> connections,
            ConnectionType type,
            IReadOnlyDictionary<long, int> inputIndices,
            IReadOnlyDictionary<long, int> reservoirIndices)
        {
            var indices = type switch
            {
                ConnectionType.Input => connections.Select(x => inputIndices[x.PreRootId]),
                ConnectionType.Reservoir or ConnectionType.Output => connections.Select(x => reservoirIndices[x.PreRootId]),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };

            return string.Join(",", indices);
        }

        public static string ExtractOutputs(
            this List<Model.FlyWireConnection> connections,
            ConnectionType type,
            IReadOnlyDictionary<long, int> reservoirIndices,
            IReadOnlyDictionary<long, int> outputIndices)
        {
            var indices = type switch
            {
                ConnectionType.Input or ConnectionType.Reservoir => connections.Select(x => reservoirIndices[x.PostRootId]),
                ConnectionType.Output => connections.Select(x => outputIndices[x.PostRootId]),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };

            return string.Join(",", indices);
        }
    }

    public enum ConnectionType
    {
        Input,
        Reservoir,
        Output
    }
}
