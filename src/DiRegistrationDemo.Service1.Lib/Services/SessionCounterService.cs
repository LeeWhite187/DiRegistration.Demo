using DiRegistrationDemo.Service1.Lib.Abstractions;

namespace DiRegistrationDemo.Service1.Lib.Services;

/// <summary>
/// Default implementation of <see cref="ISessionCounterService"/>.
/// Thread-safe; increments are performed atomically.
/// </summary>
public sealed class SessionCounterService : ISessionCounterService
{
    private int _count;

    /// <inheritdoc />
    public Guid InstanceId { get; } = Guid.NewGuid();

    /// <inheritdoc />
    public int CurrentCount => Volatile.Read(ref _count);

    /// <inheritdoc />
    public int Increment() => Interlocked.Increment(ref _count);
}
