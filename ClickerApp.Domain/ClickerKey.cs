namespace ClickerApp.Domain;

public class ClickerKey
{
    public ConsoleKey Value { get; }

    private ClickerKey(ConsoleKey value)
    {
        Value = value;
    }

    public static Result<ClickerKey> Create(string text)
    {
        if (!Enum.TryParse(text, out ConsoleKey key) || key < ConsoleKey.A || key > ConsoleKey.Z)
            return Result<ClickerKey>.Fail("Tasten må være en bokstav fra A til Z.");

        return Result<ClickerKey>.Success(new ClickerKey(key));
    }
}
