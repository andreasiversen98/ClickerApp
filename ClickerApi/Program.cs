using ClickerApp;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<Clicker> clickers = new List<Clicker>
{
    new Clicker(ConsoleKey.T, 5),
    new Clicker(ConsoleKey.Y, 10),
};

app.MapGet("/", () => "");

app.Run();
