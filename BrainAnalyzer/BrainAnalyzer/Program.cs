using BrainAnalyzer.Model;
using BrainAnalyzer.Services;

namespace BrainAnalyzer
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var connections = FileLoader
                 .Load("P:\\connections_princeton.csv")
                 .Where(x => x.SynCount > 20)
                 .ToList();

            var graph = new NeuronGraph();
            graph.AddConnections(connections);

            // TUTAJ WSTAW neuron DLA SENSORA
            var neuronId = 720575940638974848;
            // TUTAJ WSTAW neuron DLA DN
            var destinationNeuronId = 720575940619337536; // 720575940623000858; // 720575940640978048; // 720575940626247823  720575940640978048
            foreach (var edge in graph.GetOutgoingConnections(neuronId))
            {
                Console.WriteLine(
                    $"{neuronId} -> {edge.TargetNeuronId} (weight={edge.Weight})");
            }

            var results = new List<IReadOnlyList<NeuronPathStep>>();
            var maxDepth = 6;
            Enumerable(maxDepth).AsParallel().ForAll(d =>
            {
                foreach (var path in graph.GetAllPaths(neuronId, destinationNeuronId, maxDepth: d))
                {
                    if(!results.Contains(path, new NeuronPathComparer()))
                        results.Add(path);
                }
            });

            foreach(var r in results)
            {
                var formattedPath = r.Select(step => step.Weight.HasValue
                    ? $"{step.NeuronId}({step.Weight.Value})"
                    : step.NeuronId.ToString());
                Console.WriteLine(string.Join(" -> ", formattedPath));
                Console.WriteLine($"Path length: {r.Count}");
                Console.WriteLine();
            }

            // zapisz ten graph do pliku 
            Console.WriteLine("DONE");
            Console.ReadKey();
        }

        private static IEnumerable<int> Enumerable(int maxDepth)
        {
            for (int i = 0; i < maxDepth; i++)
                yield return i;
        }
    }
}
