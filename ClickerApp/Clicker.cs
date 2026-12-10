namespace ClickerApp;

public class Clicker
{
    public int Number { get; private set; }
    public ConsoleKey Key { get; }
    public int Max { get; }     
    public bool IsFull => Number >= Max; 

    public Clicker(ConsoleKey key, int max, int number = 0)
    {
        Key = key;
        Max = max;
        Number = Math.Clamp(number, 0, max);   // regel 2: aldri under 0 eller over Max
    }

    public bool HandleKey(ConsoleKey pressed)
    {
        if (pressed != Key || IsFull) return false;
        
        Number++;
        return true;
    } 
    
    public void Reset()
    {
        Number = 0;
    }
    
    public string GetDisplayText()
    {
        return IsFull
            ? $"{Key}: {Number} av {Max} (full)"
            : $"{Key}: {Number} av {Max}";
    }
}

    

