namespace DiRegistrationDemo.Service1.Lib.Registration;

/// <summary>
/// Thrown when a DI provider was positively identified but its registration API
/// could not be driven via reflection — typically because the installed provider
/// version has a different API shape than this library understands.
/// </summary>
public sealed class ProviderIntegrationException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new instance with a description of the API member that could not be used.
    /// </summary>
    /// <param name="providerName">The display name of the identified DI provider.</param>
    /// <param name="detail">A description of the API member that was missing or unusable.</param>
    public ProviderIntegrationException(string providerName, string detail)
        : base($"The '{providerName}' provider was detected, but its registration API could not be used: {detail}")
    {
        ProviderName = providerName;
    }

    /// <summary>Gets the display name of the provider whose API could not be driven.</summary>
    public string? ProviderName { get; }
}
