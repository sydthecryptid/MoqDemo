using System;

var service = new GreetingService(new SystemClock());
Console.WriteLine(service.GetGreeting());