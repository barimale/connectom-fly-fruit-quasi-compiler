namespace BrainAnalyzer.Model
{
    public sealed class NeuronPathComparer : IEqualityComparer<IReadOnlyList<NeuronPathStep>>
    {
        public bool Equals(IReadOnlyList<NeuronPathStep>? first, IReadOnlyList<NeuronPathStep>? second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (first is null || second is null || first.Count != second.Count)
            {
                return false;
            }

            for (var index = 0; index < first.Count; index++)
            {
                if (first[index].NeuronId != second[index].NeuronId
                    || first[index].Weight != second[index].Weight)
                {
                    return false;
                }
            }

            return true;
        }

        public int GetHashCode(IReadOnlyList<NeuronPathStep> path)
        {
            var hash = new HashCode();
            foreach (var step in path)
            {
                hash.Add(step.NeuronId);
                hash.Add(step.Weight);
            }

            return hash.ToHashCode();
        }
    }
}
