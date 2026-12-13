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
    if (clicker == null) return Results.NotFound();

    return Results.Ok(new ClickerDto(clicker));
});

app.Run();
