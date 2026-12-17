using Brain.Compilator.Factories;
using System.Diagnostics;
using System.Text;

namespace Brain.Compilator.Model
{
    public class Brain2FileGenerator
    {
        private readonly MatrixRepresentative _template;

        public Brain2FileGenerator(MatrixRepresentative template)
        {
            _template = template;
        }

        public bool ToPng(string pathName)
        {
            try
            {
                GenerateInputDOTFile(pathName + "_input.dot", _template.InputConnections, _template.MiddleConnections);
                GenerateDOTFile(pathName + "_middle.dot", _template.MiddleConnections);
                GenerateOutputDOTFile(pathName + "_output.dot", _template.OutputConnections, _template.MiddleConnections); 
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                GeneratePNG(pathName + "_input.dot", pathName + "_input.png");
                GeneratePNG(pathName + "_middle.dot", pathName + "_middle.png");
                GeneratePNG(pathName + "_output.dot", pathName + "_output.png");
            }

            return true;
        }

        private static void GeneratePNG(string fromPath, string toPath)
        {
            var p = new Process();
            p.StartInfo.FileName = "C:\\Program Files\\Graphviz\\bin\\dot.exe";
            p.StartInfo.Arguments = $"-Tpng \"{fromPath}\" -o \"{toPath}\"";
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.RedirectStandardError = true;

            p.Start();
            p.WaitForExit();

            if (p.ExitCode != 0)
                throw new Exception(p.StandardError.ReadToEnd());
        }

        private void GenerateOutputDOTFile(string pathName, List<FlyWireConnection> connections, List<FlyWireConnection> reservuarCollection)
        {
            var sb = new StringBuilder();

            sb.AppendLine("digraph Connectome {");

            var uniqeOnly = connections
                .GroupBy(x => x.PostRootId)
                .Select(g => g.First())
                .ToList();

            foreach (var c in uniqeOnly)
            {
                var found = reservuarCollection.FirstOrDefault(x => x.PostRootId == c.PostRootId);

                sb.AppendLine(
                    $"{found.PostRootId} -> {c.PostRootId} [label=\"{1024}\"];");
            }

            sb.AppendLine("}");

            File.WriteAllText(pathName, sb.ToString());
        }

        private void GenerateInputDOTFile(string pathName, List<FlyWireConnection> connections, List<FlyWireConnection> reservuarCollection)
        {
            var sb = new StringBuilder();

            sb.AppendLine("digraph Connectome {");

            var uniqeOnly =connections
                .GroupBy(x => x.PreRootId)
                .Select(g => g.First())
                .ToList();  

            foreach (var c in uniqeOnly)
            {
                var found = reservuarCollection.FirstOrDefault(x => x.PreRootId == c.PreRootId);

                sb.AppendLine(
                    $"{c.PreRootId} -> {found.PreRootId} [label=\"{1024}\"];");
            }

            sb.AppendLine("}");

            File.WriteAllText(pathName, sb.ToString());
        }

        private void GenerateDOTFile(string pathName, List<FlyWireConnection> connections)
        {
            var sb = new StringBuilder();

            sb.AppendLine("digraph Connectome {");

            foreach (var c in connections)
            {
                sb.AppendLine(
                    $"{c.PreRootId} -> {c.PostRootId} [label=\"{c.SynCount}\"];");
            }

            sb.AppendLine("}");

            File.WriteAllText(pathName, sb.ToString());
        }

        public override string ToString() // WIP
        {
            var builder = new StringBuilder();
            builder.Append($@"
from brian2 import *
%matplotlib inline

start_scope()

# potem dodaj integer neuron_ID
tau = 10*ms
eqs = '''
dv/dt = (1-v)/tau : 1
'''

ING=NeuronGroup({_template.InputLayerLength}, eqs, method='euler', threshold='v > 1', reset='v = 0');
RNG=NeuronGroup({_template.MiddleLayerLength}, eqs, method='euler', threshold='v > 1', reset='v = 0');
ONG=NeuronGroup({_template.OutputLayerLength}, eqs, method='euler', threshold='v > 1', reset='v = 0');

#Ming = StateMonitor(ING, 'v', record=0) potem to 
#Mong = SpikeMonitor(ONG) potem to

ing_rng =Synapses(ING,RNG,'''
    W : 1
    ''',
    on_pre='v_post += W');
rng_rng =Synapses(RNG,RNG,'''
    W : 1
    ''',
    on_pre='v_post += W');
rng_ong = Synapses(RNG,ONG,'''
    W : 1
    ''',
    on_pre='v_post += W');

#tutaj connecty
ing_rng.connect(i=[{string.Join(",", _template.GetInputConnectionsFrom())}], j=[{string.Join(",", _template.GetInputConnectionsTo())}]);
ing_rng.W = 1024;
rng_rng.connect(i=[{string.Join(",",_template.GetReservouarConnectionsFrom())}], j=[{string.Join(",", _template.GetReservouarConnectionsTo())}]);
rng_rng.W = [{string.Join(", ", _template.GetReservouarWeights())}];
rng_ong.connect(i=[{string.Join(",", _template.GetOuputConnectionsFrom())}], j=[{string.Join(",", _template.GetOuputConnectionsTo())}]);
rng_ong.W = 1024;

");

            builder.AppendLine(Brian2MethodFactory.GenerateVisualizerMethod());
            builder.AppendLine(@"
visualise_connectivity(ing_rng);
visualise_connectivity(rng_rng);
visualise_connectivity(rng_ong);
");

            return builder.ToString();
        }
    }
}
