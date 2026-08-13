using DiRegistrationDemo.Service2.Lib.Abstractions;
using DiRegistrationDemo.Service2.Lib.Services;

namespace DiRegistrationDemo.Service2.Lib.Registration;

/// <summary>
/// Registers this library's services through a caller-supplied registration delegate.
/// <para>
/// The library only <i>describes</i> what must be registered (service type,
/// implementation type, lifetime); the application's delegate performs the actual
/// registration using its chosen DI provider. This technique involves no reflection,
/// is trimming/AOT-safe, and works with any container the application can adapt in
/// one line of code.
/// </para>
/// <para>
/// Registered services:
/// <list type="bullet">
///   <item><description><see cref="ITextFormattingService"/> → <see cref="TextFormattingService"/> (transient)</description></item>
///   <item><description><see cref="IVisitTrackerService"/> → <see cref="VisitTrackerService"/> (singleton)</description></item>
/// </list>
/// </para>
/// </summary>
public static class DelegateRegistrar
{
    /// <summary>
    /// Describes this library's services to <paramref name="registerService"/>, which is
    /// invoked once per service with the type pair and required lifetime.
    /// </summary>
    /// <param name="registerService">The application's adapter onto its DI provider's registration API.</param>
    /// <exception cref="ArgumentNullException">The delegate is null.</exception>
    public static void RegisterServices(ServiceRegistrationCallback registerService)
    {
        ArgumentNullException.ThrowIfNull(registerService);

        registerService(typeof(ITextFormattingService), typeof(TextFormattingService), RegistrationLifetime.Transient);
        registerService(typeof(IVisitTrackerService), typeof(VisitTrackerService), RegistrationLifetime.Singleton);
    }
}
