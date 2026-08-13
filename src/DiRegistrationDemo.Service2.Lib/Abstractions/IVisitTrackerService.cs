namespace DiRegistrationDemo.Service2.Lib.Abstractions;

/// <summary>
/// A process-wide visit tracker. Intended to be registered with a
/// <b>singleton</b> lifetime: every resolution yields the same instance,
/// so recorded visits are visible to all consumers.
/// </summary>
public interface IVisitTrackerService
{
    /// <summary>
    /// Gets the unique identifier assigned to this instance at construction.
    /// Consumers can compare identifiers across resolutions to confirm the
    /// singleton lifetime is honored by the container.
    /// </summary>
    Guid InstanceId { get; }

    /// <summary>Gets the total number of visits recorded so far.</summary>
    int TotalVisits { get; }

    /// <summary>Atomically records one visit.</summary>
    /// <returns>The total number of visits after this one.</returns>
    int RecordVisit();
}
