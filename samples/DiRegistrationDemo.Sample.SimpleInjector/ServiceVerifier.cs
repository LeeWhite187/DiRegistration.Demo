using DiRegistrationDemo.Service1.Lib.Abstractions;
using DiRegistrationDemo.Service2.Lib.Abstractions;

namespace DiRegistrationDemo.Sample.SimpleInjector;

/// <summary>
/// Exercises every service registered by both demonstration libraries and confirms
/// its behavior and lifetime semantics, independent of which DI provider resolved it.
/// </summary>
internal static class ServiceVerifier
{
    /// <summary>
    /// Runs all verification checks, printing one report line per check.
    /// </summary>
    /// <param name="resolve">Resolves a service instance from the application's container.</param>
    /// <returns>True when every check passed.</returns>
    public static bool RunAllChecks(Func<Type, object> resolve)
    {
        ArgumentNullException.ThrowIfNull(resolve);

        var results = new List<CheckResult>
        {
            CheckCalculationBehavior(resolve),
            CheckCalculationIsTransient(resolve),
            CheckSessionCounterIsSingleton(resolve),
            CheckSessionCounterStateIsShared(resolve),
            CheckTextFormattingBehavior(resolve),
            CheckTextFormattingIsTransient(resolve),
            CheckVisitTrackerIsSingleton(resolve),
            CheckVisitTrackerStateIsShared(resolve),
        };

        Console.WriteLine();
        Console.WriteLine("Verification:");
        foreach (CheckResult result in results)
        {
            Console.WriteLine($"  [{(result.Passed ? "PASS" : "FAIL")}] {result.Name} — {result.Detail}");
        }

        int passedCount = results.Count(r => r.Passed);
        Console.WriteLine();
        Console.WriteLine($"Result: {passedCount}/{results.Count} checks passed.");
        return passedCount == results.Count;
    }

    private static T Resolve<T>(Func<Type, object> resolve) where T : class =>
        resolve(typeof(T)) as T
        ?? throw new InvalidOperationException($"The container returned no usable instance for '{typeof(T).FullName}'.");

    private static CheckResult CheckCalculationBehavior(Func<Type, object> resolve)
    {
        ICalculationService calculator = Resolve<ICalculationService>(resolve);
        int sum = calculator.Add(19, 23);
        int product = calculator.Multiply(6, 7);

        return new CheckResult(
            "ICalculationService behavior (Service1.Lib)",
            sum == 42 && product == 42,
            $"Add(19, 23) = {sum}, Multiply(6, 7) = {product}");
    }

    private static CheckResult CheckCalculationIsTransient(Func<Type, object> resolve)
    {
        ICalculationService first = Resolve<ICalculationService>(resolve);
        ICalculationService second = Resolve<ICalculationService>(resolve);
        bool passed = first.InstanceId != second.InstanceId;

        return new CheckResult(
            "ICalculationService transient lifetime (Service1.Lib)",
            passed,
            $"two resolutions yielded {(passed ? "distinct instances" : "the same instance")}");
    }

    private static CheckResult CheckSessionCounterIsSingleton(Func<Type, object> resolve)
    {
        ISessionCounterService first = Resolve<ISessionCounterService>(resolve);
        ISessionCounterService second = Resolve<ISessionCounterService>(resolve);
        bool passed = first.InstanceId == second.InstanceId;

        return new CheckResult(
            "ISessionCounterService singleton lifetime (Service1.Lib)",
            passed,
            $"two resolutions yielded {(passed ? "the same instance" : "distinct instances")}");
    }

    private static CheckResult CheckSessionCounterStateIsShared(Func<Type, object> resolve)
    {
        ISessionCounterService writer = Resolve<ISessionCounterService>(resolve);
        ISessionCounterService reader = Resolve<ISessionCounterService>(resolve);
        int before = reader.CurrentCount;
        writer.Increment();
        int after = reader.CurrentCount;

        return new CheckResult(
            "ISessionCounterService shared state (Service1.Lib)",
            after == before + 1,
            $"count observed through a second handle went {before} -> {after}");
    }

    private static CheckResult CheckTextFormattingBehavior(Func<Type, object> resolve)
    {
        ITextFormattingService formatter = Resolve<ITextFormattingService>(resolve);
        string reversed = formatter.Reverse("registration");
        int wordCount = formatter.CountWords("dependency injection demo");

        return new CheckResult(
            "ITextFormattingService behavior (Service2.Lib)",
            reversed == "noitartsiger" && wordCount == 3,
            $"Reverse(\"registration\") = \"{reversed}\", CountWords(\"dependency injection demo\") = {wordCount}");
    }

    private static CheckResult CheckTextFormattingIsTransient(Func<Type, object> resolve)
    {
        ITextFormattingService first = Resolve<ITextFormattingService>(resolve);
        ITextFormattingService second = Resolve<ITextFormattingService>(resolve);
        bool passed = first.InstanceId != second.InstanceId;

        return new CheckResult(
            "ITextFormattingService transient lifetime (Service2.Lib)",
            passed,
            $"two resolutions yielded {(passed ? "distinct instances" : "the same instance")}");
    }

    private static CheckResult CheckVisitTrackerIsSingleton(Func<Type, object> resolve)
    {
        IVisitTrackerService first = Resolve<IVisitTrackerService>(resolve);
        IVisitTrackerService second = Resolve<IVisitTrackerService>(resolve);
        bool passed = first.InstanceId == second.InstanceId;

        return new CheckResult(
            "IVisitTrackerService singleton lifetime (Service2.Lib)",
            passed,
            $"two resolutions yielded {(passed ? "the same instance" : "distinct instances")}");
    }

    private static CheckResult CheckVisitTrackerStateIsShared(Func<Type, object> resolve)
    {
        IVisitTrackerService writer = Resolve<IVisitTrackerService>(resolve);
        IVisitTrackerService reader = Resolve<IVisitTrackerService>(resolve);
        int before = reader.TotalVisits;
        writer.RecordVisit();
        int after = reader.TotalVisits;

        return new CheckResult(
            "IVisitTrackerService shared state (Service2.Lib)",
            after == before + 1,
            $"visits observed through a second handle went {before} -> {after}");
    }
}
