using System.Diagnostics;
using System.Net;
using System.Text.Json;
using BibliotecaGrpc;
using Google.Protobuf;
using Grpc.Core;
using Grpc.Net.Client;

public static class CatalogExperiment
{
    public static async Task Run(string address, GrpcChannel channel)
    {
        int[] volumes = [10, 100, 1000, 10000];
        Console.Write("Volum (10/100/1000/10000 sau 0 pentru toate): ");
        if (!int.TryParse(Console.ReadLine(), out int chosen) || (chosen != 0 && !volumes.Contains(chosen))) return;
        if (chosen != 0) volumes = [chosen];
        using var http = new HttpClient { BaseAddress = new Uri(address), DefaultRequestVersion = HttpVersion.Version20, DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact };
        var grpc = new CatalogBenchmark.CatalogBenchmarkClient(channel);
        Console.WriteLine("| Volum | Configuratie | Mediana ms | Octeti payload |");
        Console.WriteLine("|---:|---|---:|---:|");
        foreach (int n in volumes)
        {
            var request = new VolumeRequest { Volume = n };
            async Task<(double ms, long bytes, string[][] rows)> Measure(int mode)
            {
                var sw = Stopwatch.StartNew();
                long bytes;
                string[][] rows;
                if (mode == 0)
                {
                    var body = await http.GetByteArrayAsync($"/api/v2/benchmark/books?volume={n}");
                    using var json = JsonDocument.Parse(body);
                    rows = json.RootElement.GetProperty("books").EnumerateArray().Select(b => b.GetProperty("fields").EnumerateArray().Select(f => f.GetString() ?? "").ToArray()).ToArray();
                    bytes = body.Length;
                }
                else if (mode == 1)
                {
                    var reply = await grpc.GetBooksAsync(request);
                    rows = reply.Books.Select(b => b.Fields.ToArray()).ToArray();
                    bytes = reply.CalculateSize();
                }
                else
                {
                    using var call = grpc.StreamBooks(request);
                    var list = new List<string[]>();
                    bytes = 0;
                    await foreach (var row in call.ResponseStream.ReadAllAsync())
                    {
                        list.Add(row.Fields.ToArray());
                        bytes += row.CalculateSize();
                    }
                    rows = list.ToArray();
                }
                sw.Stop();
                if (rows.Length != n) throw new InvalidDataException("Numar incorect de carti");
                return (sw.Elapsed.TotalMilliseconds, bytes, rows);
            }
            var baseline = await Measure(0);
            for (int mode = 1; mode < 3; mode++)
            {
                var warm = await Measure(mode);
                if (!baseline.rows.Zip(warm.rows).All(p => p.First.SequenceEqual(p.Second)))
                    throw new InvalidDataException("Date diferite intre configuratii");
            }
            var times = new List<double>[] { new(), new(), new() };
            long[] sizes = new long[3];
            for (int repeat = 0; repeat < 5; repeat++)
                for (int offset = 0; offset < 3; offset++)
                {
                    int mode = (repeat + offset) % 3;
                    var r = await Measure(mode);
                    times[mode].Add(r.ms);
                    sizes[mode] = r.bytes;
                }
            string[] names = ["C1 REST JSON", "C2 gRPC Unary", "C3 gRPC Streaming"];
            for (int mode = 0; mode < 3; mode++)
                Console.WriteLine(FormattableString.Invariant($"| {n} | {names[mode]} | {times[mode].Order().ElementAt(2):F3} | {sizes[mode]} |"));
        }
    }
}
