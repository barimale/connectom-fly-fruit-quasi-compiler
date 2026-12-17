using Brain.Compilator.Model.Collections;
using MathNet.Numerics.LinearAlgebra.Double;

namespace Brain.Compilator.Model
{
    public class MatrixRepresentative
    {
        private readonly InputCollection _inputConnections;
        private readonly ReservuoirCollection _reservouarConnections;
        private readonly OutputCollection _outputConnections;

        public MatrixRepresentative(
            List<FlyWireConnection> inputLayer,
            List<FlyWireConnection> middleLayer, 
            List<FlyWireConnection> outputLayer)
        {
            _inputConnections = new InputCollection(inputLayer);
            _reservouarConnections = new ReservuoirCollection(middleLayer);
            _outputConnections = new OutputCollection(outputLayer);
        }

        public long InputLayerLength => _inputConnections.DistinctOnlyCount();
        public long MiddleLayerLength => _reservouarConnections.Matrix.RowCount;
        public long OutputLayerLength => _outputConnections.DistinctOnlyCount();

        public Matrix InputLayerMatrix => _inputConnections.Matrix;
        public Matrix MiddleLayerMatrix => _reservouarConnections.Matrix;
        public Matrix OutputLayerMatrix => _outputConnections.Matrix;

        public List<FlyWireConnection> InputConnections => _inputConnections.Connections;
        public List<FlyWireConnection> MiddleConnections => _reservouarConnections.Connections;
        public List<FlyWireConnection> OutputConnections => _outputConnections.Connections;

        public void PruneConnections(double minimalWeight)
        {
            _inputConnections.PruneConnections(minimalWeight);
            _reservouarConnections.PruneConnections(minimalWeight);
            _outputConnections.PruneConnections(minimalWeight);
        }

        public double GetMaxWeight()
        {
            var maxInput = _inputConnections.GetMaxWeight();
            var maxReservoir = _reservouarConnections.GetMaxWeight();
            var maxOutput = _outputConnections.GetMaxWeight();

            return new[] { maxInput, maxReservoir, maxOutput }.Max();
        }

        public async Task SaveToFiles(string outputPath)
        {
            var inputPath = Path.Combine(outputPath, InputCollection.PATH);
            var reservoirPath = Path.Combine(outputPath, ReservuoirCollection.PATH);
            var outputLayerPath = Path.Combine(outputPath, OutputCollection.PATH);

            await Task.WhenAll(
                _inputConnections.SaveToFile(inputPath),
                _reservouarConnections.SaveToFile(reservoirPath),
                _outputConnections.SaveToFile(outputLayerPath));
        }

        public long[] GetInputConnectionsFrom()
        {
            var inputs = _inputConnections.
                Connections
                .GroupBy(x => x.PreRootId)
                .ToList();

            var idcounter = 0;
            inputs.ForEach(x =>
            {
                x.First().Id = idcounter;
                idcounter = idcounter + 1;
            });

            var results = inputs
                .Select(x => x.First().Id)
                .ToArray();

            return results;
        }

        public long[] GetInputConnectionsTo()
        {
            var inputs = _inputConnections.Connections.Select(x => x.PreRootId).Distinct().ToList();

            var result = _reservouarConnections
                .Where(p=> inputs.Contains(p.PreRootId))
                .Select(p => p.Id)
                .Distinct()
                .ToArray();

            return result;
        }

        public long[] GetReservouarConnectionsFrom() // WIP
        {
            var outputs = _reservouarConnections.Select(x => new { x.PostRootId, x.Id } ).ToList();

            var result = new List<long>();
            foreach (var o in outputs)
            {
                var found = _reservouarConnections.FirstOrDefault(x => x.PreRootId == o.PostRootId); // WIP
                if (found != null)
                {
                    result.Add(o.Id);
                }
            }

            return result.ToArray();
        }

        public long[] GetReservouarConnectionsTo()// WIP albo skorzystac z macierzy 
        {
            var outputs = _reservouarConnections.Select(x => x.PostRootId).ToList();

            var result = new List<long>();
            foreach(var o in outputs)
            {
                var found = _reservouarConnections.FirstOrDefault(x => x.PreRootId == o);
                if(found != null)
                {
                    result.Add(found.Id);
                }
            }

            return result.ToArray();
        }

        public long[] GetReservouarWeights() // WIP moze tak samo z foreach jak u gory
        {
            var outputs = _reservouarConnections.Select(x => new { x.PostRootId, x.SynCount }).ToList();

            var result = new List<long>();
            foreach (var o in outputs)
            {
                var found = _reservouarConnections.FirstOrDefault(x => x.PreRootId == o.PostRootId);
                if (found != null)
                {
                    result.Add(o.SynCount);
                }
            }

            return result.ToArray();
        }

        public long[] GetOuputConnectionsFrom()
        {
            var outputs = _outputConnections
                            .Connections
                            .Select(x => x.PostRootId)
                            .Distinct()
                            .ToList();

            return _reservouarConnections
                .Where(p => outputs.Contains(p.PostRootId))
                .Distinct()
                .Select(p => p.Id)
                .ToArray();
        }

        public long[] GetOuputConnectionsTo()
        {
            var outputs = _outputConnections
                .Connections
                .GroupBy(x => x.PostRootId)
                .ToList();

            var idcounter = 0;
            outputs.ForEach(x =>
            {
                x.First().Id = idcounter;
                idcounter = idcounter + 1;
            });

            var result = outputs
                .Select(x => x.First().Id)
                .ToArray();

            return result;
        }
    }
}
