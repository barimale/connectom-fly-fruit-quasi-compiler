using Brain.Compilator.Model.Abstraction;

namespace Brain.Compilator.Model.Collections
{
    public class InputCollection : BaseCollection
    {
        public const string PATH = "input_layer.csv";

        public InputCollection(List<FlyWireConnection> connections)
            : base(connections)
        {
            GenerateIndexes();
            GenerateMatrix();
        }

        public long DistinctOnlyCount()
        {
           return this.GroupBy(x => x.PreRootId)
                .Select(g => g.First().PreRootId)
                .Count();
        }
    }
}
