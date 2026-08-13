namespace DiRegistrationDemo.Service2.Lib.Registration;

/// <summary>
/// Provider-neutral service lifetimes. The application's registration delegate
/// maps these onto its chosen DI provider's own lifetime concept.
/// </summary>
public enum RegistrationLifetime
{
    /// <summary>A new instance is produced for every resolution.</summary>
    Transient = 0,

    /// <summary>A single instance is produced and shared for the container's lifetime.</summary>
    Singleton = 1,
}
