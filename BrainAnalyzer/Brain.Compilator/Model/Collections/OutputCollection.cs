using Brain.Compilator.Model.Abstraction;

namespace Brain.Compilator.Model.Collections
{
    public class OutputCollection : BaseCollection
    {
        public const string PATH = "output_layer.csv";

        public OutputCollection(List<FlyWireConnection> connections)
            : base(connections)
        {
            GenerateIndexes();
            GenerateMatrix();
        }

        public long DistinctOnlyCount()
        {
            return this.GroupBy(x => x.PostRootId)
                 .Select(g => g.First().PostRootId)
                 .Count();
        }
    }
}
