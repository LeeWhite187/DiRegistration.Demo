using System.Reflection;

namespace DiRegistrationDemo.Service1.Lib.Registration.Adapters;

/// <summary>
/// Drives Simple Injector. The registration target is a <c>Container</c>; registration is
/// performed through the instance method <c>Register(Type, Type, Lifestyle)</c>, with the
/// lifestyle taken from the static members of the <c>Lifestyle</c> class.
/// </summary>
internal sealed class SimpleInjectorContainerAdapter : IContainerAdapter
{
    private const string ContainerTypeName = "SimpleInjector.Container";
    private const string LifestyleTypeName = "SimpleInjector.Lifestyle";

    /// <inheritdoc />
    public string ProviderName => "SimpleInjector";

    /// <inheritdoc />
    public string TargetDescription => $"an instance of '{ContainerTypeName}'";

    /// <inheritdoc />
    public bool CanHandle(object registrationTarget) =>
        ReflectionSupport.TryFindClass(registrationTarget.GetType(), ContainerTypeName, out _);

    /// <inheritdoc />
    public void Register(object registrationTarget, Type serviceType, Type implementationType, RegistrationLifetime lifetime)
    {
        _ = ReflectionSupport.TryFindClass(registrationTarget.GetType(), ContainerTypeName, out Type? containerType);

        Type lifestyleType = ReflectionSupport.RequireType(ProviderName, containerType!.Assembly, LifestyleTypeName);
        object lifestyle = ReflectionSupport.RequireStaticValue(
            ProviderName,
            lifestyleType,
            lifetime == RegistrationLifetime.Singleton ? "Singleton" : "Transient");

        MethodInfo register = containerType.GetMethod(
                "Register",
                BindingFlags.Public | BindingFlags.Instance,
                binder: null,
                new[] { typeof(Type), typeof(Type), lifestyleType },
                modifiers: null)
            ?? throw new ProviderIntegrationException(ProviderName, "instance method 'Container.Register(Type, Type, Lifestyle)' was not found.");

        ReflectionSupport.InvokeUnwrapped(register, registrationTarget, serviceType, implementationType, lifestyle);
    }
}
