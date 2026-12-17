using Brain.Compilator.Comparators;
using Brain.Compilator.Model;
using Brain.Compilator.Services;

namespace Brain.Compliator.UTs
{
    public class As_a_developer
    {
        [Fact]
        public void I_d_like_to_generate_templated_data_based_on_csv_file()
        {
            // Arrange
            var outputPath = "P:\\output.txt";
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
            var template = new OutputTemplate(INPUT, RESERVOIR, OUTPUT);
            var content = template.ToString();
            
            File.WriteAllText(outputPath, content);
            // Assert
            // intentionally left blank
        }

        [Fact]
        public async Task I_d_like_to_generate_dummy_matrix()
        {
            // Arrange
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
            var template = new MatrixRepresentative(INPUT, RESERVOIR, OUTPUT);
            var maximalWeight = template.GetMaxWeight();
            //template.PruneConnections(60);
            await template.SaveToFiles("P:\\");

            var similarity1 = EigenValuesSimilarity.Calculate(template.InputLayerMatrix, template.InputLayerMatrix);
            var similarity2 = FrobeniusSimilarity.Calculate(template.InputLayerMatrix, template.InputLayerMatrix);
            var similarity3 = PearsonSimilarity.Calculate(template.OutputLayerMatrix, template.OutputLayerMatrix);

            // Assert
            Assert.Equal(67, maximalWeight);
        }

        [Fact]
        public async Task I_d_like_to_generate_dummy_brian_and_pngs()
        {
            // Arrange
            var csvPath = "./Data/connections_dummy.csv";
            var brianPath = "p:\\brian2dummy.py";
            var input = FileLoader
                .Load(csvPath)
                .ToList();
            var inputNeuronIds = new[] { 1L, 6L }.ToList();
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
            var template = new MatrixRepresentative(INPUT, RESERVOIR, OUTPUT);
            var maximalWeight = template.GetMaxWeight();
            //template.PruneConnections(60);
            await template.SaveToFiles("P:\\");

            var similarity1 = EigenValuesSimilarity.Calculate(template.InputLayerMatrix, template.InputLayerMatrix);
            var similarity2 = FrobeniusSimilarity.Calculate(template.InputLayerMatrix, template.InputLayerMatrix);
            var similarity3 = PearsonSimilarity.Calculate(template.OutputLayerMatrix, template.OutputLayerMatrix);
            var generator = new Brain2FileGenerator(template);
            var content = generator.ToString();
            File.WriteAllText(brianPath, content);
            generator.ToPng("P:\\images");
            // Assert
            Assert.Equal(67, maximalWeight);
        }

        [Fact]
        public async Task I_d_like_to_generate_big_matrix_with_brian2_and_png() // WIP zrobic zapis do pliku i wtedy brian2
        {
            // Arrange
            var csvPath = "P:\\connections_princeton.csv";
            var brianPath = "p:\\big\\brian2big.py";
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
            var template = new MatrixRepresentative(INPUT, RESERVOIR, OUTPUT);
            var maximalWeight = template.GetMaxWeight();
            //template.PruneConnections(60);
            await template.SaveToFiles("P:\\");

            var similarity1 = EigenValuesSimilarity.Calculate(template.InputLayerMatrix, template.InputLayerMatrix);
            var similarity2 = FrobeniusSimilarity.Calculate(template.InputLayerMatrix, template.InputLayerMatrix);
            var similarity3 = PearsonSimilarity.Calculate(template.OutputLayerMatrix, template.OutputLayerMatrix);
            var generator = new Brain2FileGenerator(template);
            var content = generator.ToString();
            File.WriteAllText(brianPath, content);
            //generator.ToPng("P:\\big\\big_images");
            // Assert
            //Assert.Equal(67, maximalWeight);
        }

        [Fact]
        public void I_d_like_to_generate_big_matrix_with_pruning()
        {
            // Arrange
            var csvPath = "P:\\connections_princeton.csv";
            var input = FileLoader
                .Load(csvPath)
                .ToList();
            var inputNeuronIds = new[] { 720575940625363947L }.ToList();
            var outputNeuronIds = new[] { 720575940628801256L }.ToList();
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
            var template = new MatrixRepresentative(INPUT, RESERVOIR, OUTPUT);
            template.PruneConnections(60);
            template.SaveToFiles("P:\\big_pruned\\");
            // Assert
            // intentionally left blank
        }
    }
}
