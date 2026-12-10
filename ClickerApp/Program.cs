namespace ClickerApp;

class Program
{
    static void Main(string[] args)
    {
        var clicker = new Clicker(ConsoleKey.T, 2);
        Console.WriteLine(clicker.HandleKey(ConsoleKey.T)); // True
        Console.WriteLine(clicker.HandleKey(ConsoleKey.Y)); // False – feil tast
        Console.WriteLine(clicker.HandleKey(ConsoleKey.T)); // True
        Console.WriteLine(clicker.HandleKey(ConsoleKey.T)); // False – maksimum er nådd
        Console.WriteLine(clicker.Number);                  // 2
        clicker.Reset();
        Console.WriteLine(clicker.Number);                  // 0
        Console.WriteLine(clicker.Max);                     // 2
        Console.WriteLine(clicker.HandleKey(ConsoleKey.T)); // True – kan telle igjen
    }
}