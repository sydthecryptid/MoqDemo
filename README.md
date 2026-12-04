# Mocking and Test Doubles: Student Lab

## What you are building

`GreetingService` chooses a greeting from the hour provided by an `IClock`:

| Hour  | Greeting          |
| ----- | ----------------- |
| 0–11  | `Good morning!`   |
| 12–17 | `Good afternoon!` |
| 18–23 | `Good evening!`   |

In the app, the service reads the real clock through `SystemClock`. That makes
it hard to test, because the result depends on when you run it. The constructor
accepts an `IClock`, so a test can pass in a **test double** that returns a
known time. In this lab you will test the service with two kinds of double and
then use the app itself as a driver.

```text
Program / test (driver)  ->  GreetingService (module under test)  ->  IClock
                                                                      SystemClock in the app
                                                                      a stub or mock in a test
```

**Vocabulary**

- **Stub:** a stand-in that gives fixed, pre-set answers.
- **Mock:** a stand-in that also records how it was used, so the test can verify it.
- **Driver:** the caller that supplies input, runs the module and checks or shows the result.

## Before you start

You need the .NET 10 SDK. Check with `dotnet --version`.

From the repository folder, run:

```powershell
dotnet run --project GreetingDemo
dotnet test MyProject.Tests
```

The app prints one greeting based on the current time.

When you run the tests, **the Morning test passes and the unfinished tests fail**
(Afternoon, Evening and the boundary cases). Each failing test says what it
needs. Your goal is to turn them all green by finishing each TODO.

Open `GreetingService.cs`, `Program.cs` and `UnitTest1.cs` before you begin.

## Exercise 1: Create test doubles with Moq

`GetGreeting_Morning_ReturnsGoodMorning` is already written. Read it first and
identify:

- The line that creates the mock.
- The setup that supplies the test time (`SetupGet`, because `Now` is a property).
- The line that passes the mock into the service.
- The assertion on the greeting.
- The verification of how often the clock was read (`VerifyGet`).

Then write two tests of your own, following the same pattern:

1. `GetGreeting_Afternoon_ReturnsGoodAfternoon`: set the time to 14:00.
2. `GetGreeting_Evening_ReturnsGoodEvening`: set the time to 20:00.

Each test should create a `GreetingService` with the mock, assert the greeting
text and verify that `Now` was read exactly once.

After you finish both tests, run `dotnet test MyProject.Tests`. The Afternoon
and Evening tests should now pass.

Be ready to explain why none of these tests depends on the real time of day.

## Exercise 2: Write a hand-written stub and boundary tests

1. Complete the private `FixedClock` class in `UnitTest1.cs`. It should take a
   `DateTime` in its constructor, store it, and return it from `Now`.
2. Complete the `[TestCase]` test, `GetGreeting_BoundaryHour_ReturnsExpectedGreeting`.
   For each case, create a `FixedClock` at the given hour, pass it to
   `GreetingService`, and assert that the greeting equals `expected`.

The four boundary cases stay red until both the `FixedClock` and the test body
are finished. If you see a "not implemented" error, `FixedClock.Now` still
needs to return the stored time.

The four cases are already listed above the test:

| Test time | Expected result   |
| --------- | ----------------- |
| 11:00     | `Good morning!`   |
| 12:00     | `Good afternoon!` |
| 17:00     | `Good afternoon!` |
| 18:00     | `Good evening!`   |

Run `dotnet test MyProject.Tests`. Every test should pass.

Do not change the greeting rules in `GreetingService` to make a test pass. If a
case fails, check the hour you supplied and the service's boundary comparisons.

Compare your stub-based tests with your Moq tests: which was easier to write?
Which would be easier to reuse across many times of day?

## Exercise 3: Use the app as a driver

In `GreetingDemo/Program.cs`, temporarily replace `new SystemClock()` with a
small fixed-time `IClock` of your own, set to 18:00 (hour 18). Then run:

```powershell
dotnet run --project GreetingDemo
```

The app should print `Good evening!`. Change the time to 9:00 and run it
again. It should print `Good morning!`.

This shows the driver's role: it chooses the input, calls the service and
displays the output, while the stand-in clock controls the dependency.

Hints:

- If you add a class to `Program.cs`, put it *below* the top-level statements
  (or in its own file), or the compiler will complain.
- Try a small helper that takes an hour and prints the greeting, so you can run
  both times in one go.

When you have seen both outputs, **restore `new SystemClock()`** in `Program.cs`
and run the app once more. The finished app should use the real clock. Fixed
test data belongs in the tests or in this temporary driver activity.

## Exercise 4: Final check

Run both commands again:

```powershell
dotnet test MyProject.Tests
dotnet run --project GreetingDemo
```

You should finish with **no failing tests**, and the app restored to
`SystemClock`.

## Finished early? Choose one

- **Simulate a failing dependency:** write a test where reading the clock throws
  an exception. With Moq, use `SetupGet(c => c.Now).Throws(...)`, then use
  `Assert.Throws<...>` to check that `GetGreeting()` lets the exception through.
- **Change results between calls:** use `SetupSequence` on `Now` so the first
  read returns 9:00 and the second returns 20:00. Call `GetGreeting()` twice,
  assert both greetings, and verify `Now` was read exactly twice.
- **Cover the edges of the day:** add test cases for 0:00 and 23:00.
- **Map the architecture:** draw the driver, the service under test and the clock
  dependency. Label which component is replaced by a stub. In one or two
  sentences, explain how this lets the service be tested before a real clock or
  UI exists.

## Done means

- `dotnet test MyProject.Tests` shows no failing tests.
- No test depends on the current time.
- Each test asserts the service's greeting, not just the value you configured.
- `Program.cs` is restored to `SystemClock`.
- The app still runs and prints a greeting.