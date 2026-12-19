using ClickerApp.Domain;

namespace ClickerApp.Tests;

public class ClickerRegistryTests
{
    [Test]
    public void Add_WithNewKey_AddsClicker()
    {
        var registry = new ClickerRegistry();

        Result<Clicker> result = registry.Add("T", 5);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(registry.Find(ConsoleKey.T), Is.Not.Null);
    }

    [Test]
    public void Add_WithKeyInUse_FailsWithConflict()
    {
        var registry = new ClickerRegistry();
        registry.Add("T", 5);

        Result<Clicker> result = registry.Add("T", 10);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorCode, Is.EqualTo("conflict"));
    }

    [Test]
    public void Add_WithKeyInUse_DoesNotChangeRegistry()
    {
        var registry = new ClickerRegistry();
        registry.Add("T", 5);

        registry.Add("T", 10);

        Assert.That(registry.GetClickers().Length, Is.EqualTo(1));
        Assert.That(registry.Find(ConsoleKey.T)!.Max, Is.EqualTo(5));
    }
}
