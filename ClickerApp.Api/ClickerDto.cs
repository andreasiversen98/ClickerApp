using ClickerApp.Domain;

public class ClickerDto
{
    public string Key { get; }
    public int Number { get; }
    public int Max { get; }

    public ClickerDto(Clicker clicker)
    {
        Key = clicker.Key.ToString();
        Number = clicker.Number;
        Max = clicker.Max;
    }
}
