using ClickerApp.Domain;

namespace ClickerApp.Tests;

public class ClickerKeyTests
{
    [TestCase("A")]
    [TestCase("T")]
    [TestCase("Z")]
    public void Create_WithLetter_Succeeds(string text)
    {
        Result<ClickerKey> result = ClickerKey.Create(text);

        Assert.That(result.IsSuccess, Is.True);
    }

    [TestCase("Escape")]
    [TestCase("D5")]
    [TestCase("<")]
    [TestCase("")]
    public void Create_WithNonLetter_Fails(string text)
    {
        Result<ClickerKey> result = ClickerKey.Create(text);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorCode, Is.EqualTo("invalid"));
    }
}
