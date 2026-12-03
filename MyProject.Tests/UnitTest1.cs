using Moq;
using NUnit.Framework;

namespace MyProject.Tests;

public class UnitTest1
{
    [Test]
    public void GetGreeting_Morning_ReturnsGoodMorning()
    {
        var clock = new Mock<IClock>();
        clock.SetupGet(c => c.Now).Returns(new DateTime(2026, 1, 1, 9, 0, 0));

        var service = new GreetingService(clock.Object);

        Assert.That(service.GetGreeting(), Is.EqualTo("Good morning!"));
        clock.VerifyGet(c => c.Now, Times.Once());
    }
}