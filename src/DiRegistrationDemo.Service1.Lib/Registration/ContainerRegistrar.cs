using DiRegistrationDemo.Service1.Lib.Abstractions;
using DiRegistrationDemo.Service1.Lib.Registration.Adapters;
using DiRegistrationDemo.Service1.Lib.Services;

namespace DiRegistrationDemo.Service1.Lib.Registration;

/// <summary>
/// Registers this library's services into an application-owned DI container.
/// <para>
/// The application passes its container (or container builder) as a plain
/// <see cref="object"/>; the registrar identifies which supported DI provider the
/// object belongs to at runtime and performs the registrations through that
/// provider's own API via reflection. This library therefore carries no
/// compile-time reference to any DI provider package.
/// </para>
/// <para>
/// Registered services:
/// <list type="bullet">
///   <item><description><see cref="ICalculationService"/> → <see cref="CalculationService"/> (transient)</description></item>
///   <item><description><see cref="ISessionCounterService"/> → <see cref="SessionCounterService"/> (singleton)</description></item>
/// </list>
/// </para>
/// </summary>
public static class ContainerRegistrar
{
    private static readonly IReadOnlyList<IContainerAdapter> Adapters = new IContainerAdapter[]
    {
        new MicrosoftDiContainerAdapter(),
        new AutofacContainerAdapter(),
        new DryIocContainerAdapter(),
        new SimpleInjectorContainerAdapter(),
        new LightInjectContainerAdapter(),
    };

    /// <summary>
    /// Identifies which supported DI provider <paramref name="registrationTarget"/> belongs to.
    /// </summary>
    /// <param name="registrationTarget">The application's container or container-builder object.</param>
    /// <returns>The display name of the detected DI provider.</returns>
    /// <exception cref="ArgumentNullException">The target is null.</exception>
    /// <exception cref="UnsupportedRegistrationTargetException">The object belongs to no supported provider.</exception>
    public static string IdentifyProvider(object registrationTarget)
    {
        ArgumentNullException.ThrowIfNull(registrationTarget);
        return ResolveAdapter(registrationTarget).ProviderName;
    }

    /// <summary>
    /// Detects the DI provider that owns <paramref name="registrationTarget"/> and registers
    /// this library's services with it, using each service's intended lifetime.
    /// </summary>
    /// <param name="registrationTarget">The application's container or container-builder object.</param>
    /// <exception cref="ArgumentNullException">The target is null.</exception>
    /// <exception cref="UnsupportedRegistrationTargetException">The object belongs to no supported provider.</exception>
    /// <exception cref="ProviderIntegrationException">The provider was identified but its API could not be driven.</exception>
    public static void RegisterServices(object registrationTarget)
    {
        ArgumentNullException.ThrowIfNull(registrationTarget);
        IContainerAdapter adapter = ResolveAdapter(registrationTarget);

        adapter.Register(registrationTarget, typeof(ICalculationService), typeof(CalculationService), RegistrationLifetime.Transient);
        adapter.Register(registrationTarget, typeof(ISessionCounterService), typeof(SessionCounterService), RegistrationLifetime.Singleton);
    }

    private static IContainerAdapter ResolveAdapter(object registrationTarget)
    {
        foreach (IContainerAdapter adapter in Adapters)
        {
            if (adapter.CanHandle(registrationTarget))
            {
                return adapter;
            }
        }

        throw new UnsupportedRegistrationTargetException(
            registrationTarget.GetType(),
            Adapters.Select(a => $"{a.ProviderName}: {a.TargetDescription}"));
    }
}
