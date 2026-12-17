namespace BrainAnalyzer.Model
{
    public class NeuronPathStep
    {
        public NeuronPathStep(long neuronId, int? weight = null)
        {
            NeuronId = neuronId;
            Weight = weight;
        }

        public long NeuronId { get; }

        public int? Weight { get; }
    }
}
