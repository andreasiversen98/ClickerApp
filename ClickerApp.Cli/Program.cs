using System.Text.Json;
using ClickerApp.Domain;

namespace ClickerApp.Cli;

class Program
{
    const string FileName = "clickers.json";

    static void Main(string[] args)
    {
        Clicker[] clickers = LoadClickers();

        while (true)
        {
            Console.Clear();
            foreach (Clicker clicker in clickers)
            {
                Console.WriteLine(clicker.GetDisplayText());
            }

            ConsoleKey pressed = Console.ReadKey(true).Key;
            foreach (Clicker clicker in clickers)
            {
                clicker.HandleKey(pressed);
            }

            if (pressed == ConsoleKey.Backspace)
            {
                foreach (Clicker clicker in clickers)
                {
                    clicker.Reset();
                }
            }

            if (pressed == ConsoleKey.Escape)
            {
                break;
            }
        }

        SaveClickers(clickers);
    }

    static Clicker[] LoadClickers()
    {
        if (!File.Exists(FileName))
        {
            return new Clicker[]
            {
                new Clicker(ConsoleKey.T, 5),
                new Clicker(ConsoleKey.Y, 10)
            };
        }

        string json = File.ReadAllText(FileName);
        return JsonSerializer.Deserialize<Clicker[]>(json)!;
    }

    static void SaveClickers(Clicker[] clickers)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(clickers, options);
        File.WriteAllText(FileName, json);
    }
}