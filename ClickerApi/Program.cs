using ClickerApp;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<Clicker> clickers = new List<Clicker>
{
    new Clicker(ConsoleKey.T, 5),
    new Clicker(ConsoleKey.Y, 10),
};

app.MapGet("/clickers", () => clickers);

app.MapGet("/clickers/{key}", (ConsoleKey key) =>
{
    Clicker? clicker = clickers.Find(c => c.Key == key);
    if (clicker == null) return Results.NotFound();

    return Results.Ok(clicker);
});

app.Run();
