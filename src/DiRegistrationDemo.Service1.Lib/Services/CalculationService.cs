using DiRegistrationDemo.Service1.Lib.Abstractions;

namespace DiRegistrationDemo.Service1.Lib.Services;

/// <summary>
/// Default implementation of <see cref="ICalculationService"/>.
/// Stateless apart from its <see cref="InstanceId"/>, and safe for concurrent use.
/// </summary>
public sealed class CalculationService : ICalculationService
{
    /// <inheritdoc />
    public Guid InstanceId { get; } = Guid.NewGuid();

    /// <inheritdoc />
    public int Add(int left, int right) => checked(left + right);

    /// <inheritdoc />
    public int Multiply(int left, int right) => checked(left * right);
}
