using MathNet.Numerics.LinearAlgebra.Double;
using System.Text;

namespace Brain.Compilator.Extensions
{
    public static class ArrayExtensions
    {

        public async static Task SparseMatrixToFileAsArray(this SparseMatrix matrix, string path, CancellationToken ct) // WIP
        {
            using var writer = new StreamWriter(path);

            for (int row = 0; row < matrix.RowCount; row++)
            {
                var line = new StringBuilder();

                for (int col = 0; col < matrix.ColumnCount; col++)
                {
                    if (col > 0)
                        line.Append(',');

                    line.Append((long)matrix[row, col]);
                }

                await writer.WriteLineAsync(line, ct);
            }
        }

        public static async Task SparseMatrixToFileViaSubFilesAsArray( // WIP w catchu usuwac pliki tymczasowe 
    this SparseMatrix matrix,
    string path,
    CancellationToken ct,
    int chunkSize = 10_000) // WIP
        {
            int chunks = (matrix.RowCount + chunkSize - 1) / chunkSize;

            var tasks = Enumerable.Range(0, chunks)
                .Select(chunkId => Task.Run(async () =>
                {
                    ct.ThrowIfCancellationRequested();

                    int startRow = chunkId * chunkSize;
                    int endRow = Math.Min(startRow + chunkSize, matrix.RowCount);

                    string chunkFile =
                        $"{Path.GetFileNameWithoutExtension(path)}-{chunkId:D3}{Path.GetExtension(path)}";

                    try
                    {
                        using var writer = new StreamWriter(
                            chunkFile,
                            false,
                            Encoding.UTF8,
                            1024 * 1024);

                        var sb = new StringBuilder(1024 * 1024);

                        for (int row = startRow; row < endRow; row++)
                        {
                            sb.Clear();

                            for (int col = 0; col < matrix.ColumnCount; col++)
                            {
                                if (col > 0)
                                    sb.Append(',');

                                sb.Append((long)matrix[row, col]);
                            }

                            await writer.WriteLineAsync(sb.ToString());
                        }

                    }
                    catch (TaskCanceledException)
                    {
                        if(File.Exists(chunkFile))
                        {
                            File.Delete(chunkFile);
                        }

                        throw;
                    }

                    return chunkFile;

                }, ct));

            var chunkFiles = await Task.WhenAll(tasks);

            await using (var output = new FileStream(
                path,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                1024 * 1024,
                true))
            {
                foreach (var file in chunkFiles.OrderBy(x => x))
                {
                    await using var input = new FileStream(
                        file,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.Read,
                        1024 * 1024,
                        true);

                    await input.CopyToAsync(output, ct);
                }
            }

            Parallel.ForEach(chunkFiles, File.Delete);
        }
    }
}
