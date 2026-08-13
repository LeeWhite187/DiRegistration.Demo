namespace DiRegistrationDemo.Service2.Lib.Registration;

/// <summary>
/// A registration action supplied by the application. The library invokes it once per
/// service it wants registered; the application implements it as a one-line adapter
/// onto its chosen DI provider's registration API.
/// </summary>
/// <param name="serviceType">The service (interface) type to register.</param>
/// <param name="implementationType">The concrete type that fulfills the service.</param>
/// <param name="lifetime">The lifetime the service must be registered with.</param>
public delegate void ServiceRegistrationCallback(Type serviceType, Type implementationType, RegistrationLifetime lifetime);
