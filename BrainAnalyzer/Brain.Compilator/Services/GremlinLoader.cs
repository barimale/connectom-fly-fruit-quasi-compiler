using Brain.Compilator.Model;
using Gremlin.Net.Driver;
using Gremlin.Net.Structure.IO.GraphSON;

namespace Brain.Compilator.Services
{
    public class GremlinLoader
    {
        private readonly string _gremlinEndpoint;
        private readonly int _portNumber;
        private readonly GremlinServer _gremlinServer;
        public event Action<string>? ProgressChanged;

        public GremlinLoader(string gremlinEndpoint, int portNumber)
        {
            _gremlinEndpoint = gremlinEndpoint;
            _portNumber = portNumber;

            _gremlinServer = new GremlinServer(
                hostname: _gremlinEndpoint,
                port: _portNumber,
                enableSsl: false);
        }


        public async Task LoadAsync(
            List<FlyWireConnection> reservoir,
            string tenantGuid,
            int neuronBatchSize = 1000,
            int connectionBatchSize = 5000)
        {
            // Utworzenie neuronów
            var neuronIds = reservoir
                .SelectMany(x => new[] { x.PreRootId, x.PostRootId })
                .Distinct()
                .ToList();

            foreach (var batch in neuronIds.Chunk(neuronBatchSize))
            {
                var vertices = batch
                    .Select(id => new Dictionary<string, object>
                    {
                        ["neuronId"] = id
                    })
                    .ToList();

                using var client = new GremlinClient(
                _gremlinServer,
                new GraphSON3Reader(),
                new GraphSON3Writer(),
                webSocketConfiguration: options =>
                {
                    options.KeepAliveInterval = TimeSpan.FromSeconds(60000);
                });

                await client.SubmitAsync<dynamic>(
                    @"
                    vertices.each { v ->

                        g.addV('neuron')
                         .property('neuronId', v.neuronId)
                         .property('tenantId', tenantId)
                         .iterate()
                    }
                    ",
                    new Dictionary<string, object>
                    {
                        ["vertices"] = vertices,
                        ["tenantId"] = tenantGuid
                    });
            }

            // Dodawanie krawędzi
            int count = 1;
            var semaphore = new SemaphoreSlim(8);

            var tasks = reservoir
                .Chunk(connectionBatchSize)
                .Select(async batch =>
                {
                    try
                    {
                        using var client = new GremlinClient(
                            _gremlinServer,
                            new GraphSON3Reader(),
                            new GraphSON3Writer(),
                            webSocketConfiguration: options =>
                            {
                                options.KeepAliveInterval = TimeSpan.FromSeconds(0);
                            });

                        var current = Interlocked.Increment(ref count);
                        await semaphore.WaitAsync();
                        ProgressChanged?.Invoke((current * connectionBatchSize * 100m / reservoir.Count).ToString("F2"));

                        var edges = batch
                            .Select(x => new Dictionary<string, object>
                            {
                                ["preId"] = x.PreRootId,
                                ["postId"] = x.PostRootId,
                                ["weight"] = x.SynCount // opcjonalnie
                            })
                            .ToList();

                        await client.SubmitAsync<dynamic>(
                            @"
                            def neuronIds = []

                            edges.each { e ->
                                neuronIds << e.preId
                                neuronIds << e.postId
                            }

                            def neurons = g.V()
                                .hasLabel('neuron')
                                .has('tenantId', tenantId)
                                .has('neuronId', within(neuronIds))
                                .group()
                                    .by('neuronId')
                                .next()

                            edges.each { e ->

                                def fromV = neurons[e.preId]?.getAt(0)
                                def toV = neurons[e.postId]?.getAt(0)

                                if(fromV == null || toV == null)
                                    return

                                g.V(fromV)
                                    .addE('connects')
                                    .to(__.V(toV))
                                    .property('tenantId', tenantId)
                                    .property('weight', e.weight)
                                    .iterate()
                            }
                            ",
                            new Dictionary<string, object>
                            {
                                ["edges"] = edges,
                                ["tenantId"] = tenantGuid
                            });
                    }
                    finally
                    {
                            semaphore.Release();
                        }
                    });

            await Task.WhenAll(tasks);
        }

        public async Task<ResultSet<dynamic>[]> GetSynapsesFor(
            List<long> inputIds,
            List<long> outputIds, 
            string tenantGuid, 
            int depth = 3)
        {
            using var client = new GremlinClient(
                _gremlinServer,
                new GraphSON3Reader(),
                new GraphSON3Writer());

            var output = new List<ResultSet<dynamic>>();

            foreach (var inputNeuronId in inputIds)
            {
                var result = await client.SubmitAsync<dynamic>(
                    @"
                    g.V()
                      .has('neuron','neuronId', inputNeuronId)
                      .has('tenantId', tenantId)
                      .repeat(
                          out('connects').simplePath()
                      )
                      .emit()
                      .times(depth)
                      .has('neuronId', within(outputIds))
                      .elementMap()
                    ",
                    new Dictionary<string, object>
                    {
                        ["inputNeuronId"] = inputNeuronId,
                        ["outputIds"] = outputIds,
                        ["tenantId"] = tenantGuid,
                        ["depth"] = depth
                    });

                output.Add(result); 
            }

            return output.ToArray();
        }
    }
}
