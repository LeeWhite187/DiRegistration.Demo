namespace DiRegistrationDemo.Sample.SimpleInjector;

/// <summary>The outcome of a single verification check.</summary>
/// <param name="Name">What was verified.</param>
/// <param name="Passed">Whether the verification succeeded.</param>
/// <param name="Detail">Supporting detail for the report line.</param>
internal sealed record CheckResult(string Name, bool Passed, string Detail);
