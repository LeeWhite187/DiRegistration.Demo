using DiRegistrationDemo.Service2.Lib.Abstractions;

namespace DiRegistrationDemo.Service2.Lib.Services;

/// <summary>
/// Default implementation of <see cref="IVisitTrackerService"/>.
/// Thread-safe; visits are recorded atomically.
/// </summary>
public sealed class VisitTrackerService : IVisitTrackerService
{
    private int _totalVisits;

    /// <inheritdoc />
    public Guid InstanceId { get; } = Guid.NewGuid();

    /// <inheritdoc />
    public int TotalVisits => Volatile.Read(ref _totalVisits);

    /// <inheritdoc />
    public int RecordVisit() => Interlocked.Increment(ref _totalVisits);
}
