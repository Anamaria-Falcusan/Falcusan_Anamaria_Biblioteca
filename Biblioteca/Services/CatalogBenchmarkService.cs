using BibliotecaGrpc;
using Grpc.Core;
using Microsoft.VisualBasic.FileIO;

public sealed record CsvBook(string[] Fields);

public sealed class CatalogData
{
    private readonly Lazy<CsvBook[]> rows;
    public CatalogData(IWebHostEnvironment env)
    {
        rows = new(() => Load(Path.Combine(env.ContentRootPath, "carti_10000.csv")));
    }
    public static bool Valid(int n) => n is 10 or 100 or 1000 or 10000;
    public CsvBook[] Take(int n)
    {
        if (!Valid(n) || rows.Value.Length < n)
            throw new InvalidOperationException("Volum invalid sau CSV incomplet.");
        return rows.Value.Take(n).ToArray();
    }
    private static CsvBook[] Load(string path)
    {
        var first = File.ReadLines(path).First();
        var delimiter = first.Count(c => c == ';') > first.Count(c => c == ',') ? ";" : ",";
        using var parser = new TextFieldParser(path);
        parser.SetDelimiters(delimiter);
        parser.HasFieldsEnclosedInQuotes = true;
        parser.TrimWhiteSpace = false;
        var header = parser.ReadFields() ?? throw new InvalidDataException("CSV fara antet");
        var result = new List<CsvBook>();
        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields();
            if (fields is null) continue;
            if (fields.Length != header.Length) throw new InvalidDataException("CSV: numar incorect de coloane");
            result.Add(new CsvBook(fields));
        }
        if (result.Count < 10000) throw new InvalidDataException("CSV trebuie sa contina minimum 10000 de carti.");
        return result.ToArray();
    }
}

public sealed class CatalogBenchmarkService(CatalogData data) : CatalogBenchmark.CatalogBenchmarkBase
{
    private static CatalogRow ConvertRow(CsvBook book)
    {
        var row = new CatalogRow();
        row.Fields.AddRange(book.Fields);
        return row;
    }
    private CsvBook[] Get(int volume) => CatalogData.Valid(volume) ? data.Take(volume)
        : throw new RpcException(new Status(StatusCode.InvalidArgument, "Volum invalid"));
    public override Task<CatalogBatch> GetBooks(VolumeRequest request, ServerCallContext context)
    {
        var batch = new CatalogBatch();
        batch.Books.AddRange(Get(request.Volume).Select(ConvertRow));
        return Task.FromResult(batch);
    }
    public override async Task StreamBooks(VolumeRequest request, IServerStreamWriter<CatalogRow> stream, ServerCallContext context)
    {
        foreach (var book in Get(request.Volume))
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            await stream.WriteAsync(ConvertRow(book));
        }
    }
}
