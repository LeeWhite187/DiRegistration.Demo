namespace DiRegistrationDemo.Service1.Lib.Registration;

/// <summary>
/// Provider-neutral service lifetimes used internally when instructing a
/// container adapter how to register a service.
/// </summary>
internal enum RegistrationLifetime
{
    /// <summary>A new instance is produced for every resolution.</summary>
    Transient = 0,

    /// <summary>A single instance is produced and shared for the container's lifetime.</summary>
    Singleton = 1,
}
