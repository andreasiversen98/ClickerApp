namespace ClickerApp;

public class Clicker
{
    public int Number { get; private set; }
    public ConsoleKey Key { get; }
    public int Max { get; }     

    public Clicker(ConsoleKey key, int max)
    {
        Key = key;
        Max = max;
    }

    public bool HandleKey(ConsoleKey pressed)
    {
        if (pressed != Key) return false;
        if (Number >= Max) return false;
        
        Number++;
        return true;
    } 
    
    public void Reset()
    {
        Number = 0;
    }
}

