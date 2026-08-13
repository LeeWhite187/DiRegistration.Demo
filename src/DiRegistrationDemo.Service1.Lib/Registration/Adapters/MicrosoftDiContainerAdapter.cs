using System.Reflection;

namespace DiRegistrationDemo.Service1.Lib.Registration.Adapters;

/// <summary>
/// Drives Microsoft.Extensions.DependencyInjection. The registration target is any
/// implementation of <c>IServiceCollection</c>; a <c>ServiceDescriptor</c> is built via
/// <c>ServiceDescriptor.Describe(...)</c> and appended to the collection.
/// </summary>
internal sealed class MicrosoftDiContainerAdapter : IContainerAdapter
{
    private const string ServiceCollectionInterfaceName = "Microsoft.Extensions.DependencyInjection.IServiceCollection";
    private const string ServiceDescriptorTypeName = "Microsoft.Extensions.DependencyInjection.ServiceDescriptor";
    private const string ServiceLifetimeTypeName = "Microsoft.Extensions.DependencyInjection.ServiceLifetime";

    /// <inheritdoc />
    public string ProviderName => "Microsoft.Extensions.DependencyInjection";

    /// <inheritdoc />
    public string TargetDescription => $"an object implementing '{ServiceCollectionInterfaceName}' (e.g. ServiceCollection)";

    /// <inheritdoc />
    public bool CanHandle(object registrationTarget) =>
        ReflectionSupport.TryFindInterface(registrationTarget.GetType(), ServiceCollectionInterfaceName, out _);

    /// <inheritdoc />
    public void Register(object registrationTarget, Type serviceType, Type implementationType, RegistrationLifetime lifetime)
    {
        _ = ReflectionSupport.TryFindInterface(registrationTarget.GetType(), ServiceCollectionInterfaceName, out Type? collectionInterface);
        Assembly abstractionsAssembly = collectionInterface!.Assembly;

        Type descriptorType = ReflectionSupport.RequireType(ProviderName, abstractionsAssembly, ServiceDescriptorTypeName);
        Type lifetimeType = ReflectionSupport.RequireType(ProviderName, abstractionsAssembly, ServiceLifetimeTypeName);

        object lifetimeValue = Enum.Parse(lifetimeType, lifetime == RegistrationLifetime.Singleton ? "Singleton" : "Transient");

        MethodInfo describe = descriptorType.GetMethod(
                "Describe",
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                new[] { typeof(Type), typeof(Type), lifetimeType },
                modifiers: null)
            ?? throw new ProviderIntegrationException(ProviderName, $"static method 'ServiceDescriptor.Describe(Type, Type, ServiceLifetime)' was not found.");

        object descriptor = ReflectionSupport.InvokeUnwrapped(describe, null, serviceType, implementationType, lifetimeValue)
            ?? throw new ProviderIntegrationException(ProviderName, "'ServiceDescriptor.Describe(...)' returned null.");

        // IServiceCollection is ICollection<ServiceDescriptor>; add through that contract.
        MethodInfo add = typeof(ICollection<>).MakeGenericType(descriptorType).GetMethod("Add")
            ?? throw new ProviderIntegrationException(ProviderName, "'ICollection<ServiceDescriptor>.Add' was not found.");

        ReflectionSupport.InvokeUnwrapped(add, registrationTarget, descriptor);
    }
}
