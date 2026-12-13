using ClickerApp;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<Clicker> clickers = new List<Clicker>
{
    new Clicker(ConsoleKey.T, 5),
    new Clicker(ConsoleKey.Y, 10),
};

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
    return clicker == null ? Results.NotFound() : Results.Ok(new ClickerDto(clicker));
});

app.MapPost("/clickers/{key}/klikk", (ConsoleKey key) =>
{
    Clicker? clicker = clickers.Find(c => c.Key == key);
    if (clicker == null) return Results.NotFound();

    if (!clicker.HandleKey(key)) return Results.Conflict($"{key} er full.");

    return Results.NoContent();
});

app.MapPost("/clickers/{key}/nullstill", (ConsoleKey key) =>
{
    Clicker? clicker = clickers.Find(c => c.Key == key);
    if (clicker == null) return Results.NotFound();

    clicker.Reset();
    return Results.NoContent();
});

app.MapPost("/clickers/{key}", (ConsoleKey key, CreateClickerRequest request) =>
{
    if (key < ConsoleKey.A || key > ConsoleKey.Z)
        return Results.BadRequest("Tasten må være en bokstav fra A til Z.");

    if (request.Max < 1 || request.Max > 1000)
        return Results.BadRequest("Maksimum må være fra 1 til 1000.");

    if (clickers.Exists(c => c.Key == key))
        return Results.Conflict($"Tasten {key} er allerede i bruk.");

    clickers.Add(new Clicker(key, request.Max));
    return Results.NoContent();
});

app.Run();
