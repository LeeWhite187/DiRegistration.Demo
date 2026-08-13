using DiRegistrationDemo.Service1.Lib.Registration;
using DiRegistrationDemo.Service2.Lib.Registration;
using Microsoft.Extensions.DependencyInjection;

namespace DiRegistrationDemo.Sample.MicrosoftDi;

/// <summary>
/// Sample entry point. Composes the container the way any real application would —
/// inline, at the top of the program — then verifies every service registered by
/// both demonstration libraries and reports the outcome through the exit code.
/// </summary>
internal static class Program
{
    private const int ExitSuccess = 0;
    private const int ExitVerificationFailed = 1;
    private const int ExitUnhandledError = 2;

    private static int Main()
    {
        Console.WriteLine("DiRegistrationDemo sample — provider: Microsoft.Extensions.DependencyInjection");
        Console.WriteLine(new string('-', 78));

        try
        {
            // In an ASP.NET Core / Generic Host application, this registration code is
            // exactly what would sit at the top of Program.cs against builder.Services.
            IServiceCollection services = new ServiceCollection();

            // Technique 1 — container detection: the registration object is handed to
            // Service1.Lib as a plain 'object'; the library identifies the DI provider
            // at runtime and registers its services via reflection.
            Console.WriteLine($"Service1.Lib identified the registration target as: {ContainerRegistrar.IdentifyProvider(services)}");
            ContainerRegistrar.RegisterServices(services);

            // Technique 2 — registration delegate: Service2.Lib describes its services
            // and this adapter performs each registration with the provider's native API.
            DelegateRegistrar.RegisterServices((serviceType, implementationType, lifetime) =>
                services.Add(ServiceDescriptor.Describe(
                    serviceType,
                    implementationType,
                    lifetime == RegistrationLifetime.Singleton ? ServiceLifetime.Singleton : ServiceLifetime.Transient)));

            using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true,
            });

            bool allPassed = ServiceVerifier.RunAllChecks(serviceType => provider.GetRequiredService(serviceType));
            return allPassed ? ExitSuccess : ExitVerificationFailed;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("The sample failed with an unhandled error:");
            Console.Error.WriteLine(ex);
            return ExitUnhandledError;
        }
    }
}
