namespace DiRegistrationDemo.Service1.Lib.Abstractions;

/// <summary>
/// A simple arithmetic domain service. Intended to be registered with a
/// <b>transient</b> lifetime: every resolution yields a new instance.
/// </summary>
public interface ICalculationService
{
    /// <summary>
    /// Gets the unique identifier assigned to this instance at construction.
    /// Consumers can compare identifiers across resolutions to confirm the
    /// transient lifetime is honored by the container.
    /// </summary>
    Guid InstanceId { get; }

    /// <summary>Returns the sum of <paramref name="left"/> and <paramref name="right"/>.</summary>
    /// <param name="left">The first addend.</param>
    /// <param name="right">The second addend.</param>
    /// <returns>The sum of the two operands.</returns>
    int Add(int left, int right);

    /// <summary>Returns the product of <paramref name="left"/> and <paramref name="right"/>.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>The product of the two operands.</returns>
    int Multiply(int left, int right);
}
