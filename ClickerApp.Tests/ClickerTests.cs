using ClickerApp.Domain;

namespace ClickerApp.Tests;

public class ClickerTests
{
    [Test]
    public void HandleKey_WithCorrectKey_IncreasesNumber()
    {
        Clicker clicker = Clicker.Create("T", 5).Value!;

        bool counted = clicker.HandleKey(ConsoleKey.T);

        Assert.That(counted, Is.True);
        Assert.That(clicker.Number, Is.EqualTo(1));
    }

    [Test]
    public void HandleKey_WithWrongKey_DoesNotChangeNumber()
    {
        Clicker clicker = Clicker.Create("T", 5).Value!;

        bool counted = clicker.HandleKey(ConsoleKey.Y);

        Assert.That(counted, Is.False);
        Assert.That(clicker.Number, Is.EqualTo(0));
    }

    [Test]
    public void HandleKey_WhenFull_DoesNotChangeNumber()
    {
        Clicker clicker = Clicker.Create("T", 2).Value!;
        clicker.HandleKey(ConsoleKey.T);
        clicker.HandleKey(ConsoleKey.T);

        bool counted = clicker.HandleKey(ConsoleKey.T);

        Assert.That(counted, Is.False);
        Assert.That(clicker.Number, Is.EqualTo(2));
    }

    [Test]
    public void Reset_SetsNumberToZero()
    {
        Clicker clicker = Clicker.Create("T", 5).Value!;
        clicker.HandleKey(ConsoleKey.T);
        clicker.HandleKey(ConsoleKey.T);

        clicker.Reset();

        Assert.That(clicker.Number, Is.EqualTo(0));
        Assert.That(clicker.Key, Is.EqualTo(ConsoleKey.T));
        Assert.That(clicker.Max, Is.EqualTo(5));
    }

    [TestCase(1)]
    [TestCase(1000)]
    public void Create_WithValidMax_Succeeds(int max)
    {
        Result<Clicker> result = Clicker.Create("T", max);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value!.Max, Is.EqualTo(max));
    }

    [TestCase(0)]
    [TestCase(1001)]
    public void Create_WithInvalidMax_Fails(int max)
    {
        Result<Clicker> result = Clicker.Create("T", max);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorCode, Is.EqualTo("invalid"));
    }
}
