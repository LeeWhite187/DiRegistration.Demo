namespace DiRegistrationDemo.Service1.Lib.Registration.Adapters;

/// <summary>
/// Bridges the provider-neutral registration request onto one concrete DI
/// provider's registration API, using reflection only. One implementation
/// exists per supported provider.
/// </summary>
internal interface IContainerAdapter
{
    /// <summary>Gets the display name of the DI provider this adapter drives.</summary>
    string ProviderName { get; }

    /// <summary>
    /// Gets a human-readable description of the registration target object this
    /// adapter accepts (used in diagnostics when no adapter matches).
    /// </summary>
    string TargetDescription { get; }

    /// <summary>
    /// Determines whether <paramref name="registrationTarget"/> is a registration
    /// object belonging to this adapter's provider.
    /// </summary>
    /// <param name="registrationTarget">The application-supplied container or builder object.</param>
    bool CanHandle(object registrationTarget);

    /// <summary>
    /// Registers <paramref name="implementationType"/> as <paramref name="serviceType"/>
    /// on <paramref name="registrationTarget"/> with the requested lifetime.
    /// </summary>
    /// <param name="registrationTarget">The application-supplied container or builder object.</param>
    /// <param name="serviceType">The service (interface) type to register.</param>
    /// <param name="implementationType">The concrete type that fulfills the service.</param>
    /// <param name="lifetime">The lifetime to register the service with.</param>
    void Register(object registrationTarget, Type serviceType, Type implementationType, RegistrationLifetime lifetime);
}
