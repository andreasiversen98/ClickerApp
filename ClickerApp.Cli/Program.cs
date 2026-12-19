using System.Text.Json;
using ClickerApp.Domain;

namespace ClickerApp.Cli;

class Program
{
    const string FileName = "clickers.json";

    static void Main(string[] args)
    {
        ClickerRegistry registry = LoadClickers();

        while (true)
        {
            Console.Clear();
            foreach (Clicker clicker in registry.GetClickers())
            {
                Console.WriteLine(clicker.GetDisplayText());
            }

            ConsoleKey pressed = Console.ReadKey(true).Key;
            foreach (Clicker clicker in registry.GetClickers())
            {
                clicker.HandleKey(pressed);
            }

            if (pressed == ConsoleKey.Backspace)
            {
                foreach (Clicker clicker in registry.GetClickers())
                {
                    clicker.Reset();
                }
            }

            if (pressed == ConsoleKey.Escape)
            {
                break;
            }
        }

        SaveClickers(registry);
    }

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
        SavedClicker[] savedClickers = JsonSerializer.Deserialize<SavedClicker[]>(json)!;
        foreach (SavedClicker saved in savedClickers)
        {
            registry.Add(saved.Key.ToString(), saved.Max, saved.Number);
        }

        return registry;
    }

    static void SaveClickers(ClickerRegistry registry)
    {
        var savedClickers = new List<SavedClicker>();
        foreach (Clicker clicker in registry.GetClickers())
        {
            savedClickers.Add(new SavedClicker { Key = clicker.Key, Max = clicker.Max, Number = clicker.Number });
        }

        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(savedClickers, options);
        File.WriteAllText(FileName, json);
    }
}
