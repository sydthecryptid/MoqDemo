using Moq;
using NUnit.Framework;

namespace MyProject.Tests;

public class UnitTest1
{
    [Test]
    public void GetGreeting_Morning_ReturnsGoodMorning()
    {
        var clock = new Mock<IClock>();
        clock.SetupGet(c => c.Now).Returns(new DateTime(2026, 1, 1, 9, 0, 0)); // DateTime(Year, Month, Day, Hour, Minute, Second)

        var service = new GreetingService(clock.Object);

        Assert.That(service.GetGreeting(), Is.EqualTo("Good morning!"));
        clock.VerifyGet(c => c.Now, Times.Once());
    }
    
    // Exercise 1: write these two test cases with moq following the morning example.
    [Test]
    public void GetGreeting_Afternoon_ReturnsGoodAfternoon()
    {
        // TODO: mock the clock at 14:00, create the service, assert "Good afternoon!", verify Now was read once
         Assert.Fail("TODO: implement the Afternoon test");
    }
    [Test]
    public void GetGreeting_Evening_ReturnsGoodEvening()
    {
        // TODO: mock the clock at 20:00, create the service, assert "Good evening!", verify Now was read once
        Assert.Fail("TODO: implement the Evening test");
    }
    
    //Exercise 2: Write a hand-written stub instead of a moq mock.
    private sealed class FixedClock : IClock
    {
        // TODO: add a private readonly DateTime field
        // TODO: add a constructor that takes a DateTime and stores it
        // TODO: make Now return the stored value
        public DateTime Now => throw new NotImplementedException();
    }

    [TestCase(11, "Good morning!")]
    [TestCase(12, "Good afternoon!")]
    [TestCase(17, "Good afternoon!")]
    [TestCase(18, "Good evening!")]
    public void GetGreeting_BoundaryHour_ReturnsExpectedGreeting(int hour, string expected)
    {
        Assert.Inconclusive("TODO: create a FixedClock at the given hour, pass it to GreetingService, assert the greeting equals expected");
    }

}