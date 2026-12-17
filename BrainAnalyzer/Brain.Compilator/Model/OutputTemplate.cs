using Brain.Compilator.Extensions;
using System.Text;

namespace Brain.Compilator.Model
{
    public class OutputTemplate
    {
        private List<FlyWireConnection> _inputConnections = new List<FlyWireConnection>();
        private List<FlyWireConnection> _reservouarConnections = new List<FlyWireConnection>();
        private List<FlyWireConnection> _outputConnections = new List<FlyWireConnection>();

        public OutputTemplate(List<FlyWireConnection> inputLayer, List<FlyWireConnection> middleLayer, List<FlyWireConnection> outputLayer)
        {
            _inputConnections = inputLayer;
            _reservouarConnections = middleLayer;
            _outputConnections = outputLayer;
        }

        public override string ToString()
        {
            var inputNeuronIds = _inputConnections.Select(x => x.PreRootId).Distinct().OrderBy(x => x).ToList();
            var reservoirNeuronIds = _reservouarConnections
                .SelectMany(x => new[] { x.PreRootId, x.PostRootId })
                .Distinct()
                .OrderBy(x => x)
                .ToList();
            var outputNeuronIds = _outputConnections.Select(x => x.PostRootId).Distinct().OrderBy(x => x).ToList();

            var inputIndices = inputNeuronIds
                .Select((id, index) => (Id: id, Index: index))
                .ToDictionary(x => x.Id, x => x.Index);
            var reservoirIndices = reservoirNeuronIds
                .Select((id, index) => (Id: id, Index: index))
                .ToDictionary(x => x.Id, x => x.Index);
            var outputIndices = outputNeuronIds
                .Select((id, index) => (Id: id, Index: index))
                .ToDictionary(x => x.Id, x => x.Index);

            var reservoirToOutputConnections = _reservouarConnections
                .Where(x => outputIndices.ContainsKey(x.PostRootId))
                .ToList();

            var sb = new StringBuilder();
            sb.Append($@"
from brian2 import *
%matplotlib inline

start_scope()

INPUT = [{string.Join(", ", inputNeuronIds)}]
RESERVOIR = [{string.Join(", ", reservoirNeuronIds)}]
OUTPUT = [{string.Join(", ", outputNeuronIds)}]

tau = 10*ms
eqs = '''
dv/dt = (1-v)/tau : 1
'''

ING=NeuronGroup(len(INPUT), eqs, method='euler');
RNG=NeuronGroup(len(RESERVOIR), eqs, method='euler');
ONG=NeuronGroup(len(OUTPUT), eqs, method='euler');

#Ming = StateMonitor(ING, 'v', record=0)
#Mong = SpikeMonitor(ONG)

ing_rng =Synapses(ING,RNG);
rng_rng =Synapses(RNG,RNG);
rng_ong = Synapses(RNG,ONG);

ing_rng.connect(i=[{_inputConnections.ExtractInputs(ConnectionType.Input, inputIndices, reservoirIndices)}], j=[{_inputConnections.ExtractOutputs(ConnectionType.Input, reservoirIndices, outputIndices)}]);
rng_rng.connect(i=[{_reservouarConnections.ExtractInputs(ConnectionType.Reservoir, inputIndices, reservoirIndices)}], j=[{_reservouarConnections.ExtractOutputs(ConnectionType.Reservoir, reservoirIndices, outputIndices)}]);
rng_ong.connect(i=[{reservoirToOutputConnections.ExtractInputs(ConnectionType.Output, inputIndices, reservoirIndices)}], j=[{reservoirToOutputConnections.ExtractOutputs(ConnectionType.Output, reservoirIndices, outputIndices)}]);

#run(100*ms)

figure(figsize=(12,4))
#subplot(121)
#plot(Ming.t/ms, Ming.v[0], label='INPUT')
#plot(Mong.t/ms, Mong.v[0], label='OUTPUT')
#xlabel('Time (ms)')
#ylabel('v');
#legend();
#subplot(122)
#plot(Mong.v0[:100], Mong.count/duration)
#xlabel('v0')
#ylabel('Firing rate (sp/s)');

def visualise_connectivity(S):
    Ns = len(S.source)
    Nt = len(S.target)
    figure(figsize=(10, 4))
    subplot(121)
    plot(zeros(Ns), arange(Ns), 'ok', ms=10)
    plot(ones(Nt), arange(Nt), 'ok', ms=10)
    for i, j in zip(S.i, S.j):
        plot([0, 1], [i, j], '-k')
    xticks([0, 1], ['Source', 'Target'])
    ylabel('Neuron index')
    xlim(-0.1, 1.1)
    ylim(-1, max(Ns, Nt))
    subplot(122)
    plot(S.i, S.j, 'ok')
    xlim(-1, Ns)
    ylim(-1, Nt)
    xlabel('Source neuron index')
    ylabel('Target neuron index')

visualise_connectivity(ing_rng)
visualise_connectivity(rng_rng)
visualise_connectivity(rng_ong)
            ");


            return sb.ToString();
        }

    }
}
