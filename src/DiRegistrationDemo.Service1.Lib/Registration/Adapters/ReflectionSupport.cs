using System.Reflection;

namespace DiRegistrationDemo.Service1.Lib.Registration.Adapters;

/// <summary>
/// Shared reflection primitives used by the container adapters. All lookups are
/// name-based so that this library never needs a compile-time reference to any
/// DI provider package.
/// </summary>
internal static class ReflectionSupport
{
    /// <summary>
    /// Attempts to find an interface with the given full name on <paramref name="type"/>
    /// (including <paramref name="type"/> itself, when it is that interface).
    /// </summary>
    /// <param name="type">The type whose interface set is inspected.</param>
    /// <param name="interfaceFullName">The namespace-qualified interface name to look for.</param>
    /// <param name="match">The matching interface type, when found.</param>
    public static bool TryFindInterface(Type type, string interfaceFullName, out Type? match)
    {
        if (type.IsInterface && string.Equals(type.FullName, interfaceFullName, StringComparison.Ordinal))
        {
            match = type;
            return true;
        }

        match = Array.Find(type.GetInterfaces(), i => string.Equals(i.FullName, interfaceFullName, StringComparison.Ordinal));
        return match is not null;
    }

    /// <summary>
    /// Attempts to find a class with the given full name in the inheritance chain
    /// of <paramref name="type"/> (including <paramref name="type"/> itself).
    /// </summary>
    /// <param name="type">The type whose base-type chain is inspected.</param>
    /// <param name="classFullName">The namespace-qualified class name to look for.</param>
    /// <param name="match">The matching class type, when found.</param>
    public static bool TryFindClass(Type type, string classFullName, out Type? match)
    {
        for (Type? current = type; current is not null; current = current.BaseType)
        {
            if (string.Equals(current.FullName, classFullName, StringComparison.Ordinal))
            {
                match = current;
                return true;
            }
        }

        match = null;
        return false;
    }

    /// <summary>
    /// Loads a type by full name from the given provider assembly, throwing a
    /// <see cref="ProviderIntegrationException"/> when it is absent.
    /// </summary>
    /// <param name="providerName">The provider display name, for diagnostics.</param>
    /// <param name="assembly">The provider assembly to search.</param>
    /// <param name="typeFullName">The namespace-qualified type name to load.</param>
    public static Type RequireType(string providerName, Assembly assembly, string typeFullName)
    {
        return assembly.GetType(typeFullName)
            ?? throw new ProviderIntegrationException(
                providerName,
                $"type '{typeFullName}' was not found in assembly '{assembly.GetName().Name}'.");
    }

    /// <summary>
    /// Finds a public instance method by name and exact parameter list, searching the
    /// concrete type first and then every interface it implements. This also finds
    /// interface methods that the concrete type implements explicitly.
    /// </summary>
    /// <param name="providerName">The provider display name, for diagnostics.</param>
    /// <param name="instance">The object on which the method must be callable.</param>
    /// <param name="methodName">The method name to look for.</param>
    /// <param name="parameterTypes">The exact parameter types of the desired overload.</param>
    public static MethodInfo RequireInstanceMethod(string providerName, object instance, string methodName, params Type[] parameterTypes)
    {
        Type type = instance.GetType();

        MethodInfo? method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, binder: null, parameterTypes, modifiers: null);
        if (method is not null)
        {
            return method;
        }

        foreach (Type contract in type.GetInterfaces())
        {
            method = contract.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, binder: null, parameterTypes, modifiers: null);
            if (method is not null)
            {
                return method;
            }
        }

        throw new ProviderIntegrationException(
            providerName,
            $"method '{methodName}({string.Join(", ", parameterTypes.Select(p => p.Name))})' was not found on '{type.FullName}' or its interfaces.");
    }

    /// <summary>
    /// Reads the value of a public static field or property, throwing a
    /// <see cref="ProviderIntegrationException"/> when neither exists or the value is null.
    /// </summary>
    /// <param name="providerName">The provider display name, for diagnostics.</param>
    /// <param name="declaringType">The type declaring the static member.</param>
    /// <param name="memberName">The field or property name to read.</param>
    public static object RequireStaticValue(string providerName, Type declaringType, string memberName)
    {
        FieldInfo? field = declaringType.GetField(memberName, BindingFlags.Public | BindingFlags.Static);
        if (field is not null)
        {
            return field.GetValue(null)
                ?? throw new ProviderIntegrationException(providerName, $"static field '{declaringType.FullName}.{memberName}' returned null.");
        }

        PropertyInfo? property = declaringType.GetProperty(memberName, BindingFlags.Public | BindingFlags.Static);
        if (property is not null)
        {
            return property.GetValue(null)
                ?? throw new ProviderIntegrationException(providerName, $"static property '{declaringType.FullName}.{memberName}' returned null.");
        }

        throw new ProviderIntegrationException(
            providerName,
            $"no public static field or property named '{memberName}' was found on '{declaringType.FullName}'.");
    }

    /// <summary>
    /// Invokes a method and unwraps <see cref="TargetInvocationException"/> so the
    /// provider's own exception surfaces to the caller unaltered.
    /// </summary>
    /// <param name="method">The method to invoke.</param>
    /// <param name="instance">The instance to invoke it on, or null for static methods.</param>
    /// <param name="arguments">The invocation arguments.</param>
    public static object? InvokeUnwrapped(MethodInfo method, object? instance, params object?[] arguments)
    {
        try
        {
            return method.Invoke(instance, arguments);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw; // Unreachable; satisfies definite assignment.
        }
    }
}
