using NUnit.Framework;

namespace MyProject.Tests;

public class UnitTest1
{
    [Test]
    public void GetGreeting_Morning_ReturnsGoodMorning()
    {
        var service = new GreetingService();
        Assert.That(service.GetGreeting(), Is.EqualTo("Good morning!"));
    }
}
