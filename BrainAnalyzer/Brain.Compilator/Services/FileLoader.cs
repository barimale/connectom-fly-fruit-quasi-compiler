using Brain.Compilator.Model;

namespace Brain.Compilator.Services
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

        public static async IAsyncEnumerable<FlyWireConnection> LoadAsync(string csvFile, CancellationToken ct)
        {
            var isHeader = true;
            await foreach (var line in File.ReadLinesAsync(csvFile, ct).ConfigureAwait(false))
            {
                if (isHeader)
                {
                    isHeader = false;
                    continue;
                }

                if (line == null)
                    continue;

                var parts = line.Split(',');

                yield return new FlyWireConnection
                {
                    PreRootId = long.Parse(parts[0]),
                    PostRootId = long.Parse(parts[1]),
                    Neuropil = parts[2],
                    SynCount = int.Parse(parts[3]),
                    NtType = parts[4]
                };
            }
        }

        public static async IAsyncEnumerable<long> LoadToLongArrayAsync(string csvFile, CancellationToken ct)
        {
            var isHeader = false;
            await foreach (var line in File.ReadLinesAsync(csvFile, ct).ConfigureAwait(false))
            {
                if (isHeader)
                {
                    isHeader = false;
                    continue;
                }

                if (line == null)
                    continue;

                yield return long.Parse(line);
            }
        }
    }
}
