using System.Reflection;

namespace DiRegistrationDemo.Service1.Lib.Registration.Adapters;

/// <summary>
/// Drives Autofac. The registration target is a <c>ContainerBuilder</c>; registration is
/// performed through the <c>RegistrationExtensions.RegisterType(builder, type)</c> extension
/// method followed by the fluent <c>As(...)</c> and lifetime calls.
/// </summary>
internal sealed class AutofacContainerAdapter : IContainerAdapter
{
    private const string ContainerBuilderTypeName = "Autofac.ContainerBuilder";
    private const string RegistrationExtensionsTypeName = "Autofac.RegistrationExtensions";

    /// <inheritdoc />
    public string ProviderName => "Autofac";

    /// <inheritdoc />
    public string TargetDescription => $"an instance of '{ContainerBuilderTypeName}'";

    /// <inheritdoc />
    public bool CanHandle(object registrationTarget) =>
        ReflectionSupport.TryFindClass(registrationTarget.GetType(), ContainerBuilderTypeName, out _);

    /// <inheritdoc />
    public void Register(object registrationTarget, Type serviceType, Type implementationType, RegistrationLifetime lifetime)
    {
        _ = ReflectionSupport.TryFindClass(registrationTarget.GetType(), ContainerBuilderTypeName, out Type? builderType);
        Type extensionsType = ReflectionSupport.RequireType(ProviderName, builderType!.Assembly, RegistrationExtensionsTypeName);

        // static RegisterType(ContainerBuilder builder, Type implementationType)
        MethodInfo registerType = extensionsType
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m =>
                string.Equals(m.Name, "RegisterType", StringComparison.Ordinal) &&
                !m.IsGenericMethodDefinition &&
                m.GetParameters().Length == 2 &&
                m.GetParameters()[1].ParameterType == typeof(Type))
            ?? throw new ProviderIntegrationException(ProviderName, "static method 'RegistrationExtensions.RegisterType(ContainerBuilder, Type)' was not found.");

        object registration = ReflectionSupport.InvokeUnwrapped(registerType, null, registrationTarget, implementationType)
            ?? throw new ProviderIntegrationException(ProviderName, "'RegisterType(...)' returned null.");

        // Fluent: .As(new[] { serviceType })
        MethodInfo asMethod = ReflectionSupport.RequireInstanceMethod(ProviderName, registration, "As", typeof(Type[]));
        ReflectionSupport.InvokeUnwrapped(asMethod, registration, new object[] { new[] { serviceType } });

        // Fluent lifetime: .SingleInstance() / .InstancePerDependency()
        string lifetimeMethodName = lifetime == RegistrationLifetime.Singleton ? "SingleInstance" : "InstancePerDependency";
        MethodInfo lifetimeMethod = ReflectionSupport.RequireInstanceMethod(ProviderName, registration, lifetimeMethodName);
        ReflectionSupport.InvokeUnwrapped(lifetimeMethod, registration);
    }
}
