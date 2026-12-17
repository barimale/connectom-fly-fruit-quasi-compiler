using Brain.Compilator.Model;
using Neo4j.Driver;

namespace Brain.Compilator.Services
{
    public sealed class Neo4jLoader : IAsyncDisposable
    {
        private readonly IDriver _driver;

        public event Action<string>? ProgressChanged;

        public Neo4jLoader(
            string uri,
            string username,
            string password)
        {
            _driver = GraphDatabase.Driver(
                uri,
                AuthTokens.Basic(username, password));
        }

        public async Task LoadAsync(
            List<FlyWireConnection> reservoir,
            string tenantGuid,
            int neuronBatchSize = 10000,
            int connectionBatchSize = 10000)
        {
            await using var session = _driver.AsyncSession();

            // ---------------------------------------------------------------------
            // CONSTRAINT
            // ---------------------------------------------------------------------

            await session.RunAsync(
                """
            CREATE CONSTRAINT neuron_unique IF NOT EXISTS
            FOR (n:Neuron)
            REQUIRE (n.neuronId, n.tenantId) IS UNIQUE
            """);

            // ---------------------------------------------------------------------
            // NEURONS
            // ---------------------------------------------------------------------

            var neuronIds = reservoir
                .SelectMany(x => new[]
                {
                x.PreRootId,
                x.PostRootId
                })
                .Distinct()
                .ToList();

            int neuronBatchCounter = 0;

            foreach (var batch in neuronIds.Chunk(neuronBatchSize))
            {
                neuronBatchCounter++;

                var neurons = batch.Select(id => new
                {
                    neuronId = id
                });

                await session.RunAsync(
                    """
                UNWIND $neurons AS neuron

                MERGE (n:Neuron
                {
                    neuronId: neuron.neuronId,
                    tenantId: $tenantId
                })
                """,
                    new
                    {
                        neurons,
                        tenantId = tenantGuid
                    });

                var firstprogress = neuronBatchCounter * (double)100 / Math.Ceiling((double)neuronIds.Count / neuronBatchSize);

                ProgressChanged?.Invoke(
                    firstprogress.ToString("F2"));
            }

            // ---------------------------------------------------------------------
            // EDGES
            // ---------------------------------------------------------------------

            int totalBatches =
                (int)Math.Ceiling((double)reservoir.Count / connectionBatchSize);

            var semaphore = new SemaphoreSlim(12);

            int currentBatch = 0;

            var tasks = reservoir
                .Chunk(connectionBatchSize)
                .Select(async batch =>
                {
                    await semaphore.WaitAsync();

                    try
                    {
                        var batchNumber = Interlocked.Increment(ref currentBatch);

                        var edges = batch.Select(x => new
                        {
                            preId = x.PreRootId,
                            postId = x.PostRootId,
                            weight = x.SynCount
                        });

                        await session.RunAsync(
                            """
                UNWIND $edges AS edge

                MATCH (source:Neuron
                {
                    neuronId: edge.preId,
                    tenantId: $tenantId
                })

                MATCH (target:Neuron
                {
                    neuronId: edge.postId,
                    tenantId: $tenantId
                })

                CREATE (source)-[:CONNECTS
                {
                    weight: edge.weight,
                    tenantId: $tenantId
                }]->(target)
                """,
                            new
                            {
                                edges,
                                tenantId = tenantGuid
                            });

                        var progress =
                            batchNumber * 100m / totalBatches;

                        ProgressChanged?.Invoke(
                            progress.ToString("F2"));
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });

            await Task.WhenAll(tasks);
        }

        public async Task<List<FlyWireConnection>> GetSynapsesFor(
    List<long> inputNeuronIds,
    List<long> outputNeuronIds,
    string tenantGuid,
    int depth = 3)
        {
            await using var session = _driver.AsyncSession();

            var cursor = await session.RunAsync(
                $"""
        MATCH p =
            (start:Neuron)-[:CONNECTS*1..{depth}]->(end:Neuron)

        WHERE start.tenantId = $tenantId
          AND end.tenantId = $tenantId
          AND start.neuronId IN $inputNeuronIds
          AND end.neuronId IN $outputNeuronIds

        UNWIND relationships(p) AS r

        RETURN DISTINCT
            startNode(r).neuronId AS preId,
            endNode(r).neuronId AS postId,
            r.weight AS weight
        """,
                new
                {
                    inputNeuronIds,
                    outputNeuronIds,
                    tenantId = tenantGuid
                });

            var result = await cursor.ToListAsync();

            return result.Select(x => new FlyWireConnection
            {
                PreRootId = x["preId"].As<long>(),
                PostRootId = x["postId"].As<long>(),
                SynCount = x["weight"].As<int>()
            }).ToList();
        }

        public async ValueTask DisposeAsync()
        {
            await _driver.DisposeAsync();
        }
    }
}
