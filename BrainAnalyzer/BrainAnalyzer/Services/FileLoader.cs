using BrainAnalyzer.Model;

namespace BrainAnalyzer.Services
{
    public static class FileLoader
    {
        public static IEnumerable<FlyWireConnection> Load(string csvFile)
        {
            var connections = File.ReadLines(csvFile)
                .Skip(1)
                .Select(line =>
                {
                    var parts = line.Split(',');

                    return new FlyWireConnection
                    {
                        PreRootId = long.Parse(parts[0]),
                        PostRootId = long.Parse(parts[1]),
                        Neuropil = parts[2],
                        SynCount = int.Parse(parts[3]),
                        NtType = parts[4]
                    };
                });

            return connections;
        }
    }
}
