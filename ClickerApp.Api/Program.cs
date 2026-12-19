using System.Text.Json;
using ClickerApp.Domain;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

const string FileName = "clickers.json";

ClickerRegistry registry = LoadClickers();

app.MapGet("/clickers", () =>
{
    var result = new List<ClickerDto>();
    foreach (Clicker clicker in registry.GetClickers())
        result.Add(new ClickerDto(clicker));
    return result;
});

app.MapGet("/clickers/{key}", (ConsoleKey key) =>
{
    Clicker? clicker = registry.Find(key);
    return clicker == null ? Results.NotFound($"Fant ingen Clicker med tasten {key}.") : Results.Ok(new ClickerDto(clicker));
});

app.MapPost("/clickers/{key}/klikk", (ConsoleKey key) =>
{
    Clicker? clicker = registry.Find(key);
    if (clicker == null) return Results.NotFound($"Fant ingen Clicker med tasten {key}.");

    if (!clicker.HandleKey(key)) return Results.Conflict($"{key} er full.");

    SaveClickers(registry);
    return Results.NoContent();
});

app.MapPost("/clickers/{key}/nullstill", (ConsoleKey key) =>
{
    Clicker? clicker = registry.Find(key);
    if (clicker == null) return Results.NotFound($"Fant ingen Clicker med tasten {key}.");

    clicker.Reset();
    SaveClickers(registry);
    return Results.NoContent();
});

app.MapDelete("/clickers/{key}", (ConsoleKey key) =>
{
    if (!registry.Remove(key)) return Results.NotFound($"Fant ingen Clicker med tasten {key}.");

    SaveClickers(registry);
    return Results.NoContent();
});

app.MapPost("/clickers/{keyText}", (string keyText, CreateClickerRequest request) =>
{
    Result<Clicker> result = registry.Add(keyText, request.Max);
    if (!result.IsSuccess)
        return result.ErrorCode == "conflict" ? Results.Conflict(result.ErrorMessage) : Results.BadRequest(result.ErrorMessage);

    SaveClickers(registry);
    return Results.NoContent();
});

app.Run();

static ClickerRegistry LoadClickers()
{
    var registry = new ClickerRegistry();

    if (!File.Exists(FileName))
    {
        registry.Add("T", 5);
        registry.Add("Y", 10);
        return registry;
    }

    string json = File.ReadAllText(FileName);
    List<SavedClicker> savedClickers = JsonSerializer.Deserialize<List<SavedClicker>>(json)!;
    foreach (SavedClicker saved in savedClickers)
        registry.Add(saved.Key.ToString(), saved.Max, saved.Number);

    return registry;
}

static void SaveClickers(ClickerRegistry registry)
{
    var savedClickers = new List<SavedClicker>();
    foreach (Clicker clicker in registry.GetClickers())
        savedClickers.Add(new SavedClicker { Key = clicker.Key, Max = clicker.Max, Number = clicker.Number });

    var options = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(savedClickers, options);
    File.WriteAllText(FileName, json);
}
