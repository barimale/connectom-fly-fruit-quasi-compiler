using Brain.Compilator.Services;

namespace Brain.Compliator.UTs;

public class As_a_neo4j_user
{
    [Fact]
    public async Task I_d_like_to_load_data_to_neo4j()
    {
        // Arrange

        const string uri = "bolt://localhost:7687";
        const string username = "neo4j";
        const string password = "password123";

        var csvPath = "./Data/connections_dummy.csv";

        var input = FileLoader
            .Load(csvPath)
            .ToList();

        var inputNeuronIds = new[] { 1L }.ToList();
        var outputNeuronIds = new[] { 5L }.ToList();

        var INPUT = input
            .Where(x => inputNeuronIds.Contains(x.PreRootId))
            .Distinct()
            .ToList();

        var OUTPUT = input
            .Where(x => outputNeuronIds.Contains(x.PostRootId))
            .Distinct()
            .ToList();

        var RESERVOIR = input.ToList();

        var tenantId = Guid.NewGuid().ToString();

        // Act

        await using var loader =
            new Neo4jLoader(uri, username, password);

        await loader.LoadAsync(
            RESERVOIR,
            tenantId);

        // Assert

        Assert.True(true);
    }

    [Fact]
    public async Task I_d_like_to_load_big_data_to_neo4j()
    {
        // Arrange

        const string uri = "bolt://localhost:7687";
        const string username = "neo4j";
        const string password = "password123";

        var csvPath = @"P:\connections_princeton.csv";

        var input = FileLoader
            .Load(csvPath)
            .ToList();

        var inputNeuronIds =
            new[] { 720575940625363947L }.ToList();

        var outputNeuronIds =
            new[] { 720575940622757078L }.ToList();

        var INPUT = input
            .Where(x => inputNeuronIds.Contains(x.PreRootId))
            .Distinct()
            .ToList();

        var OUTPUT = input
            .Where(x => outputNeuronIds.Contains(x.PostRootId))
            .Distinct()
            .ToList();

        var RESERVOIR = input.ToList();

        var tenantId = Guid.NewGuid().ToString();

        // Act

        await using var loader =
            new Neo4jLoader(uri, username, password);

        loader.ProgressChanged += message =>
        {
            Console.WriteLine(
                $"{DateTime.Now:HH:mm:ss} {message}");
        };

        await loader.LoadAsync(
            RESERVOIR,
            tenantId,
            neuronBatchSize: 10000,
            connectionBatchSize: 10000);

        // Assert

        Assert.True(true);
    }

    [Fact]
    public async Task I_d_like_to_find_paths_between_neurons()
    {
        // Arrange

        const string uri = "bolt://localhost:7687";
        const string username = "neo4j";
        const string password = "password123";

        var csvPath = "./Data/connections_dummy.csv";

        var input = FileLoader
            .Load(csvPath)
            .ToList();

        var tenantId = Guid.NewGuid().ToString();

        await using var loader =
            new Neo4jLoader(uri, username, password);

        await loader.LoadAsync(
            input,
            tenantId);

        // Act

        var result = await loader.GetSynapsesFor(
            inputNeuronIds: new List<long> { 1 },
            outputNeuronIds: new List<long> { 5 },
            tenantGuid: tenantId,
            depth: 3);

        // Assert

        Assert.NotNull(result);
    }
}