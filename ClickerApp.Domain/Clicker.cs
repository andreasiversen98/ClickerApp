namespace ClickerApp.Domain;

public class Clicker
{
    public int Number { get; private set; }
    public ConsoleKey Key { get; }
    public int Max { get; }     
    public bool IsFull => Number >= Max; 

    public Clicker(ConsoleKey key, int max, int number = 0)
    {
        if (max < 1 || max > 1000)
            throw new ArgumentException("Maksimum må være fra 1 til 1000.");

        Key = key;
        Max = max;
        Number = Math.Clamp(number, 0, max);   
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

    

