namespace ClickerApp.Domain;

public class Clicker
{
    public int Number { get; private set; }
    public ConsoleKey Key { get; }
    public int Max { get; }
    public bool IsFull => Number >= Max;

    private Clicker(ClickerKey key, int max, int number)
    {
        Key = key.Value;
        Max = max;
        Number = Math.Clamp(number, 0, max);
    }

    public static Result<Clicker> Create(string key, int max, int number = 0)
    {
        Result<ClickerKey> keyResult = ClickerKey.Create(key);
        if (!keyResult.IsSuccess)
            return Result<Clicker>.Fail(keyResult.ErrorMessage!);

        if (max < 1 || max > 1000)
            return Result<Clicker>.Fail("Maksimum må være fra 1 til 1000.");

        return Result<Clicker>.Success(new Clicker(keyResult.Value!, max, number));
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
