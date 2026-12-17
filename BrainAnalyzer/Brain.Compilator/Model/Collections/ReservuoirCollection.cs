using Brain.Compilator.Model.Abstraction;

namespace Brain.Compilator.Model.Collections
{
    public class ReservuoirCollection : BaseCollection
    {
        public const string PATH = "middle_layer.csv";

        public ReservuoirCollection(List<FlyWireConnection> connections)
            : base(connections)
        {
            GenerateIndexes();
            GenerateMatrix();
        }
    }
}
