using System.Diagnostics;
using System.Diagnostics.Metrics;
using OpenTelemetry;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("servicio2"))
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation(options =>
        {
            options.RecordException = true;
            options.EnrichWithHttpResponse = (activity, response) =>
            {
                activity.SetTag("http.response.status_code", response.StatusCode);
            };
        })
        .AddHttpClientInstrumentation()
        .AddSource("MiAppWeb")
        .AddOtlpExporter(otlp =>
        {
            otlp.Endpoint = new Uri("http://localhost:4317");
        })
        .AddConsoleExporter()
    )
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter("MiAppWeb")
        .AddPrometheusExporter()
    );

var app = builder.Build();

app.UseOpenTelemetryPrometheusScrapingEndpoint();

app.MapGet("/", () => "Hola desde la API");

app.MapGet("/error", () =>
{
    MiMetricas.ErrorCounter.Add(1, new KeyValuePair<string, object?>("endpoint", "/error"));
    throw new Exception("Error simulado para probar Jaeger");
});

app.MapGet("/delay", async () =>
{
    var sw = Stopwatch.StartNew();
    await Task.Delay(1500);
    sw.Stop();
    
    MiMetricas.RequestDuration.Record(sw.ElapsedMilliseconds, 
        new KeyValuePair<string, object?>("endpoint", "/delay"));
    
    return "Listo después del delay!";
});

var items = new List<Item>();
var nextId = 1;

MiMetricas.SetItemsReference(items);

app.MapPost("/itemscreate", (ItemCreateDto dto) =>
{
    using var span = MiTracing.ActivitySource.StartActivity("CrearItem");

    var item = new Item(nextId++, dto.name, dto.description, dto.price);
    items.Add(item);

    span?.SetTag("item.nombre", dto.name);
    span?.SetTag("item.valor", dto.price);
    MiMetricas.ItemsCreatedCounter.Add(1);
    MiMetricas.ItemPriceHistogram.Record(dto.price, 
        new KeyValuePair<string, object?>("item.nombre", dto.name));

    return Results.Created($"/items/{item.Id}", item);
});

app.MapGet("/items", () =>
{
    return Results.Ok(items);
});

app.MapGet("/items/{id}", (int id) =>
{
    var item = items.FirstOrDefault(x => x.Id == id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapPatch("/itemspatch/{id}", (int id, ItemUpdateDto dto) =>
{
    var item = items.FirstOrDefault(x => x.Id == id);
    if (item is null)
        return Results.NotFound();

    var actualizado = item with
    {
        price = dto.price ?? item.price
    };

    items[items.FindIndex(x => x.Id == id)] = actualizado;

    MiMetricas.ItemsUpdatedCounter.Add(1);

    return Results.Ok(actualizado);
});

app.MapDelete("/itemsdelete/{id}", (int id) =>
{
    var item = items.FirstOrDefault(x => x.Id == id);
    if (item is null)
        return Results.NotFound();

    items.Remove(item);
    MiMetricas.ItemsDeletedCounter.Add(1);
    
    return Results.NoContent();
});

app.Run();


public record Item(int Id, string name, string description, int price);
public record ItemCreateDto(string name, string description, int price);
public record ItemUpdateDto(int? price);

public static class MiTracing
{
    public static readonly ActivitySource ActivitySource = new("MiAppWeb");
}

public static class MiMetricas
{
    private static readonly Meter Meter = new("MiAppWeb");
    private static List<Item> _itemsRef = new();

    public static void SetItemsReference(List<Item> items)
    {
        _itemsRef = items;
    }

    // Contadores
    public static readonly Counter<long> ItemsCreatedCounter = 
        Meter.CreateCounter<long>("items_created_total", description: "Total de items creados");
    
    public static readonly Counter<long> ItemsUpdatedCounter = 
        Meter.CreateCounter<long>("items_updated_total", description: "Total de items actualizados");
    
    public static readonly Counter<long> ItemsDeletedCounter = 
        Meter.CreateCounter<long>("items_deleted_total", description: "Total de items eliminados");
    
    public static readonly Counter<long> ErrorCounter = 
        Meter.CreateCounter<long>("errors_total", description: "Total de errores");

    // Histograma para precios
    public static readonly Histogram<int> ItemPriceHistogram = 
        Meter.CreateHistogram<int>("item_price", description: "Distribución de precios de items");

    // Histograma para duración de requests
    public static readonly Histogram<long> RequestDuration = 
        Meter.CreateHistogram<long>("request_duration_ms", description: "Duración de requests en ms");

    // Gauge para items actuales (se actualiza automáticamente)
    public static readonly ObservableGauge<int> ItemsGauge = 
        Meter.CreateObservableGauge<int>("items_current", () => _itemsRef.Count, description: "Número actual de items");
}