using System.Reflection;

namespace DiRegistrationDemo.Service1.Lib.Registration.Adapters;

/// <summary>
/// Drives LightInject. The registration target is any implementation of
/// <c>IServiceRegistry</c> (e.g. <c>ServiceContainer</c>); transient services use
/// <c>Register(Type, Type)</c> and singletons use <c>Register(Type, Type, ILifetime)</c>
/// with a <c>PerContainerLifetime</c>.
/// </summary>
internal sealed class LightInjectContainerAdapter : IContainerAdapter
{
    private const string ServiceRegistryInterfaceName = "LightInject.IServiceRegistry";
    private const string LifetimeInterfaceName = "LightInject.ILifetime";
    private const string PerContainerLifetimeTypeName = "LightInject.PerContainerLifetime";

    /// <inheritdoc />
    public string ProviderName => "LightInject";

    /// <inheritdoc />
    public string TargetDescription => $"an object implementing '{ServiceRegistryInterfaceName}' (e.g. ServiceContainer)";

    /// <inheritdoc />
    public bool CanHandle(object registrationTarget) =>
        ReflectionSupport.TryFindInterface(registrationTarget.GetType(), ServiceRegistryInterfaceName, out _);

    /// <inheritdoc />
    public void Register(object registrationTarget, Type serviceType, Type implementationType, RegistrationLifetime lifetime)
    {
        _ = ReflectionSupport.TryFindInterface(registrationTarget.GetType(), ServiceRegistryInterfaceName, out Type? registryInterface);
        Assembly lightInjectAssembly = registryInterface!.Assembly;

        if (lifetime == RegistrationLifetime.Singleton)
        {
            Type lifetimeInterface = ReflectionSupport.RequireType(ProviderName, lightInjectAssembly, LifetimeInterfaceName);
            Type perContainerLifetime = ReflectionSupport.RequireType(ProviderName, lightInjectAssembly, PerContainerLifetimeTypeName);
            object lifetimeInstance = Activator.CreateInstance(perContainerLifetime)
                ?? throw new ProviderIntegrationException(ProviderName, $"could not construct '{PerContainerLifetimeTypeName}'.");

            MethodInfo register = ReflectionSupport.RequireInstanceMethod(
                ProviderName, registrationTarget, "Register", typeof(Type), typeof(Type), lifetimeInterface);
            ReflectionSupport.InvokeUnwrapped(register, registrationTarget, serviceType, implementationType, lifetimeInstance);
        }
        else
        {
            MethodInfo register = ReflectionSupport.RequireInstanceMethod(
                ProviderName, registrationTarget, "Register", typeof(Type), typeof(Type));
            ReflectionSupport.InvokeUnwrapped(register, registrationTarget, serviceType, implementationType);
        }
    }
}
