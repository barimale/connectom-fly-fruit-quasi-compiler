using Brain.Compilator.Services;

namespace Brain.Compliator.UTs
{
    public class As_a_gremlin_user
    {
        [Fact]
        public async Task I_d_like_to_load_data_to_gremlin()
        {
            // Arrange
            var endpoint = "localhost";
            var portNUmber = 8182;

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

            // Act
            await new GremlinLoader(endpoint, portNUmber)
                .LoadAsync(RESERVOIR, Guid.NewGuid().ToString());

            //var results = await new GremlinLoader(endpoint, portNUmber)
            //    .GetSynapsesFor(inputNeuronIds);

            // Assert
        }

        [Fact]
        public async Task I_d_like_to_load_big_data_to_gremlin()
        {
            // Arrange
            var endpoint = "localhost";
            var portNUmber = 8182;

            var csvPath = "P:\\connections_princeton.csv";
            var input = FileLoader
                .Load(csvPath)
                .ToList();
            var inputNeuronIds = new[] { 720575940625363947L }.ToList();
            var outputNeuronIds = new[] { 720575940622757078L }.ToList();

            var INPUT = input
                .Where(x => inputNeuronIds.Contains(x.PreRootId))
                .Distinct()
                .ToList();
            var OUTPUT = input
                .Where(x => outputNeuronIds.Contains(x.PostRootId))
                .Distinct()
                .ToList();
            var RESERVOIR = input.ToList();

            // Act
            var service = new GremlinLoader(endpoint, portNUmber);

            service.ProgressChanged += (message) =>
            {
                Console.WriteLine(message);
            };

            await service.LoadAsync(RESERVOIR, Guid.NewGuid().ToString());

            //var results = await new GremlinLoader(endpoint, portNUmber)
            //    .GetSynapsesFor(inputNeuronIds);

            // Assert
        }
    }
}
