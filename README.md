# Mocking and test doubles: 20-minute student lab

The student starter is in the repository root. An instructor reference
implementation is provided separately in `Solution/`.

## What you are building

`GreetingService` chooses a greeting from the hour provided by `IClock`:

| Hour | Greeting |
| --- | --- |
| 0–11 | `Good morning!` |
| 12–17 | `Good afternoon!` |
| 18–23 | `Good evening!` |

The service must not read the computer's real clock during a unit test. The
constructor accepts an `IClock`, so a test can pass in a **stub** that returns a
known time. The existing test in `MyProject.Tests/UnitTest1.cs` is a worked
example using Moq: `SetupGet` supplies the time and `VerifyGet` checks the
interaction.

The application flow is:

```text
Program (caller / driver) -> GreetingService (module under test) -> IClock
                                                               SystemClock in the app
                                                               fixed stub in a test
```

A **stub** stands in for a dependency and supplies controlled data. A **driver**
is the caller or small test program that supplies input, invokes the module,
and observes the result. In this example, `Program.cs` calls the service and
prints its result; during the driver activity, you will make that call use a
fixed clock so you can choose the scenario.

## Start here

From the repository folder, run:

```powershell
dotnet run --project GreetingDemo
dotnet test MyProject.Tests
```

The console app should print one greeting based on the current time. The test
command should pass the existing morning test. Open
`GreetingDemo/GreetingService.cs`, `GreetingDemo/Program.cs`, and
`MyProject.Tests/UnitTest1.cs` before starting.

### 1. Read the example and identify the test double 

In `UnitTest1.cs`

- You have been given the unit test signature
- Create a mock so that you can test what the program will show in the afternoon


### 2. Add a hand-written clock stub and boundary tests 

In `MyProject.Tests/UnitTest1.cs`:

1. Add a small `IClock` implementation for tests. Give it a `DateTime` when
   you construct it, and have its `Now` property return that same value.
2. Add NUnit tests that pass this stub to `GreetingService`.
3. Cover these exact cases and expected results:

   | Test time | Expected result |
   | --- | --- |
   | 11:00 | `Good morning!` |
   | 12:00 | `Good afternoon!` |
   | 17:00 | `Good afternoon!` |
   | 18:00 | `Good evening!` |

4. Run `dotnet test MyProject.Tests`. All four new cases and the original
   example must pass.

Use descriptive test names, such as
`GetGreeting_Noon_ReturnsGoodAfternoon`. Do not change the greeting rules in
`GreetingService` to make the tests pass. If a case fails, check the supplied
hour and the service's boundary comparisons.

### 3. Use the app as a driver 

In `GreetingDemo/Program.cs`, temporarily replace `SystemClock` with a
small fixed-time `IClock` implementation and set it to 18:00. Run:

```powershell
dotnet run --project GreetingDemo
```

The driver should print `Good evening!`. Change the fixed time to 9:00 and run
it again; it should print `Good morning!`. This shows the driver's role: it
chooses the input, calls the service, and displays the output, while the
substitute clock controls the service's dependency.

After checking both outputs, restore `new SystemClock()` in `Program.cs` and
run the app once more. The committed app should use the real clock; fixed test
data belongs in the tests or in this temporary driver demonstration.

### 4. Final check 

Run both commands again:

```powershell
dotnet test MyProject.Tests
dotnet run --project GreetingDemo
```

Finish with four passing boundary cases, the original passing Moq test, and
the application restored to `SystemClock`.

## Finished early?

Choose one extension:

- **Practice Moq setup and verification:** Add an afternoon test using
  `Mock<IClock>`. Set `Now` to 14:00, assert `Good afternoon!`, and use
  `VerifyGet(c => c.Now, Times.Once())` to require exactly one clock read.
- **Reduce repetition:** Convert the four stub-based cases into a
  parameterized NUnit test using `[TestCase]`. Keep all four input/expected
  pairs and confirm they still pass.
- **Map the architecture:** Draw the driver, service under test, and clock
  dependency. Label which component is replaced by the stub. In one or two
  sentences, explain how this arrangement lets the service be tested before a
  real clock or UI exists.

## Done means

- Every test uses a controlled time; none relies on the current time.
- The four required boundary cases pass.
- The test asserts the service's greeting, not merely the value configured on
  the stub.
- `Program.cs` is restored to `SystemClock` after the driver activity.
- The app still runs and prints a greeting.