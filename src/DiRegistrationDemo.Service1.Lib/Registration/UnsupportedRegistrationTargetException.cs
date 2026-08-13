namespace DiRegistrationDemo.Service1.Lib.Registration;

/// <summary>
/// Thrown when <see cref="ContainerRegistrar"/> is handed an object that does not
/// belong to any DI provider this library knows how to register with.
/// </summary>
public sealed class UnsupportedRegistrationTargetException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new instance for the given unrecognized registration target type.
    /// </summary>
    /// <param name="targetType">The runtime type of the object that could not be matched to a provider.</param>
    /// <param name="supportedTargets">Human-readable descriptions of the registration targets that are supported.</param>
    public UnsupportedRegistrationTargetException(Type targetType, IEnumerable<string> supportedTargets)
        : base(BuildMessage(targetType, supportedTargets))
    {
        TargetType = targetType;
    }

    /// <summary>Gets the runtime type of the rejected registration target.</summary>
    public Type? TargetType { get; }

    private static string BuildMessage(Type targetType, IEnumerable<string> supportedTargets)
    {
        ArgumentNullException.ThrowIfNull(targetType);
        ArgumentNullException.ThrowIfNull(supportedTargets);

        return
            $"The object of type '{targetType.FullName}' was not recognized as a registration target " +
            "of any supported DI provider. Supported targets are: " +
            string.Join("; ", supportedTargets) + ".";
    }
}
