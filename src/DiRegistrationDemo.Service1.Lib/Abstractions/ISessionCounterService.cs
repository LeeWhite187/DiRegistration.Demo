namespace DiRegistrationDemo.Service1.Lib.Abstractions;

/// <summary>
/// A process-wide counter service. Intended to be registered with a
/// <b>singleton</b> lifetime: every resolution yields the same instance,
/// so incremented state is visible to all consumers.
/// </summary>
public interface ISessionCounterService
{
    /// <summary>
    /// Gets the unique identifier assigned to this instance at construction.
    /// Consumers can compare identifiers across resolutions to confirm the
    /// singleton lifetime is honored by the container.
    /// </summary>
    Guid InstanceId { get; }

    /// <summary>Gets the current counter value.</summary>
    int CurrentCount { get; }

    /// <summary>Atomically increments the counter.</summary>
    /// <returns>The counter value after the increment.</returns>
    int Increment();
}
