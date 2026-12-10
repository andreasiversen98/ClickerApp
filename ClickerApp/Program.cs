namespace ClickerApp;

class Program
{
    static void Main(string[] args)
    {
        Clicker[] clickers =
        {
            new Clicker(ConsoleKey.T, 5),
            new Clicker(ConsoleKey.Y, 10)
        };
        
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
        
    }
}