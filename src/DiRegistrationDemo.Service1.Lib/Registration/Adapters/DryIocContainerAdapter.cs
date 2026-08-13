using System.Reflection;

namespace DiRegistrationDemo.Service1.Lib.Registration.Adapters;

/// <summary>
/// Drives DryIoc. The registration target is any implementation of <c>IRegistrator</c>
/// (e.g. <c>Container</c>); registration is performed through the non-generic
/// <c>Registrator.Register(registrator, serviceType, implementationType, reuse, ...)</c>
/// extension method, with the reuse taken from the static <c>Reuse</c> class.
/// </summary>
internal sealed class DryIocContainerAdapter : IContainerAdapter
{
    private const string RegistratorInterfaceName = "DryIoc.IRegistrator";
    private const string RegistratorExtensionsTypeName = "DryIoc.Registrator";
    private const string ReuseTypeName = "DryIoc.Reuse";
    private const string ReuseInterfaceName = "DryIoc.IReuse";

    /// <inheritdoc />
    public string ProviderName => "DryIoc";

    /// <inheritdoc />
    public string TargetDescription => $"an object implementing '{RegistratorInterfaceName}' (e.g. Container)";

    /// <inheritdoc />
    public bool CanHandle(object registrationTarget) =>
        ReflectionSupport.TryFindInterface(registrationTarget.GetType(), RegistratorInterfaceName, out _);

    /// <inheritdoc />
    public void Register(object registrationTarget, Type serviceType, Type implementationType, RegistrationLifetime lifetime)
    {
        _ = ReflectionSupport.TryFindInterface(registrationTarget.GetType(), RegistratorInterfaceName, out Type? registratorInterface);
        Assembly dryIocAssembly = registratorInterface!.Assembly;

        Type registratorExtensions = ReflectionSupport.RequireType(ProviderName, dryIocAssembly, RegistratorExtensionsTypeName);
        Type reuseType = ReflectionSupport.RequireType(ProviderName, dryIocAssembly, ReuseTypeName);
        object reuse = ReflectionSupport.RequireStaticValue(
            ProviderName,
            reuseType,
            lifetime == RegistrationLifetime.Singleton ? "Singleton" : "Transient");

        // static Register(IRegistrator registrator, Type serviceType, Type implementationType, IReuse reuse = null, ...)
        MethodInfo register = registratorExtensions
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m =>
                string.Equals(m.Name, "Register", StringComparison.Ordinal) &&
                !m.IsGenericMethodDefinition &&
                m.GetParameters().Length >= 3 &&
                m.GetParameters()[0].ParameterType == registratorInterface &&
                m.GetParameters()[1].ParameterType == typeof(Type) &&
                m.GetParameters()[2].ParameterType == typeof(Type))
            ?? throw new ProviderIntegrationException(ProviderName, "static method 'Registrator.Register(IRegistrator, Type, Type, ...)' was not found.");

        // Fill the argument list positionally: target, service type, implementation type,
        // then the reuse into the IReuse-typed parameter and null for the remaining optionals.
        ParameterInfo[] parameters = register.GetParameters();
        object?[] arguments = new object?[parameters.Length];
        arguments[0] = registrationTarget;
        arguments[1] = serviceType;
        arguments[2] = implementationType;
        for (int i = 3; i < parameters.Length; i++)
        {
            arguments[i] = string.Equals(parameters[i].ParameterType.FullName, ReuseInterfaceName, StringComparison.Ordinal)
                ? reuse
                : null;
        }

        ReflectionSupport.InvokeUnwrapped(register, null, arguments);
    }
}
