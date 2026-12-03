public interface IClock
{
    DateTime Now { get; }
}

public class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;   // the real clock
}

public class GreetingService
{
    private readonly IClock clock;

    public GreetingService(IClock clock)
    {
        this.clock = clock;
    }

    public string GetGreeting()
    {
        int hour = this.clock.Now.Hour;

        if (hour < 12) return "Good morning!";
        else if (hour < 18) return "Good afternoon!";
        else return "Good evening!";
    }
}