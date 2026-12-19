namespace ClickerApp.Domain;

public class ClickerRegistry
{
    private readonly List<Clicker> _clickers = new List<Clicker>();

    public Clicker[] GetClickers() => _clickers.ToArray();

    public Clicker? Find(ConsoleKey key)
    {
        return _clickers.Find(c => c.Key == key);
    }

    public Result<Clicker> Add(string key, int max, int number = 0)
    {
        Result<Clicker> result = Clicker.Create(key, max, number);
        if (!result.IsSuccess) return result;

        Clicker clicker = result.Value!;
        if (Find(clicker.Key) != null)
            return Result<Clicker>.Fail($"Tasten {clicker.Key} er allerede i bruk.", "conflict");

        _clickers.Add(clicker);
        return result;
    }

    public bool Remove(ConsoleKey key)
    {
        Clicker? clicker = Find(key);
        if (clicker == null) return false;

        _clickers.Remove(clicker);
        return true;
    }
}
