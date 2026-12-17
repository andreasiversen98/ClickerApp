using System.Text.Json;
using ClickerApp.Domain;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

const string FileName = "clickers.json";

List<Clicker> clickers = LoadClickers();

app.MapGet("/clickers", () =>
{
    var result = new List<ClickerDto>();
    foreach (Clicker clicker in clickers)
        result.Add(new ClickerDto(clicker));
    return result;
});

app.MapGet("/clickers/{key}", (ConsoleKey key) =>
{
    Clicker? clicker = clickers.Find(c => c.Key == key);
    return clicker == null ? Results.NotFound($"Fant ingen Clicker med tasten {key}.") : Results.Ok(new ClickerDto(clicker));
});

app.MapPost("/clickers/{key}/klikk", (ConsoleKey key) =>
{
    Clicker? clicker = clickers.Find(c => c.Key == key);
    if (clicker == null) return Results.NotFound($"Fant ingen Clicker med tasten {key}.");

    if (!clicker.HandleKey(key)) return Results.Conflict($"{key} er full.");

    SaveClickers(clickers);
    return Results.NoContent();
});

app.MapPost("/clickers/{key}/nullstill", (ConsoleKey key) =>
{
    Clicker? clicker = clickers.Find(c => c.Key == key);
    if (clicker == null) return Results.NotFound($"Fant ingen Clicker med tasten {key}.");

    clicker.Reset();
    SaveClickers(clickers);
    return Results.NoContent();
});

app.MapDelete("/clickers/{key}", (ConsoleKey key) =>
{
    Clicker? clicker = clickers.Find(c => c.Key == key);
    if (clicker == null) return Results.NotFound($"Fant ingen Clicker med tasten {key}.");

    clickers.Remove(clicker);
    SaveClickers(clickers);
    return Results.NoContent();
});

app.MapPost("/clickers/{keyText}", (string keyText, CreateClickerRequest request) =>
{
    if (!Enum.TryParse(keyText, out ConsoleKey key) || key < ConsoleKey.A || key > ConsoleKey.Z)
        return Results.BadRequest("Tasten må være en bokstav fra A til Z.");

    if (clickers.Exists(c => c.Key == key))
        return Results.Conflict($"Tasten {key} er allerede i bruk.");

    try
    {
        clickers.Add(new Clicker(key, request.Max));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(exception.Message);
    }

    SaveClickers(clickers);
    return Results.NoContent();
});

app.Run();

static List<Clicker> LoadClickers()
{
    if (!File.Exists(FileName))
    {
        return new List<Clicker>
        {
            new Clicker(ConsoleKey.T, 5),
            new Clicker(ConsoleKey.Y, 10),
        };
    }

    string json = File.ReadAllText(FileName);
    return JsonSerializer.Deserialize<List<Clicker>>(json)!;
}

static void SaveClickers(List<Clicker> clickers)
{
    var options = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(clickers, options);
    File.WriteAllText(FileName, json);
}
