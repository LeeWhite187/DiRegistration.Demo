using Autofac;
using DiRegistrationDemo.Service1.Lib.Registration;
using DiRegistrationDemo.Service2.Lib.Registration;

namespace DiRegistrationDemo.Sample.Autofac;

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
        Console.WriteLine("DiRegistrationDemo sample — provider: Autofac");
        Console.WriteLine(new string('-', 78));

        try
        {
            var builder = new ContainerBuilder();

            // Technique 1 — container detection: the ContainerBuilder is handed to
            // Service1.Lib as a plain 'object'; the library identifies the DI provider
            // at runtime and registers its services via reflection.
            Console.WriteLine($"Service1.Lib identified the registration target as: {ContainerRegistrar.IdentifyProvider(builder)}");
            ContainerRegistrar.RegisterServices(builder);

            // Technique 2 — registration delegate: Service2.Lib describes its services
            // and this adapter performs each registration with Autofac's native API.
            DelegateRegistrar.RegisterServices((serviceType, implementationType, lifetime) =>
            {
                var registration = builder.RegisterType(implementationType).As(serviceType);
                if (lifetime == RegistrationLifetime.Singleton)
                {
                    registration.SingleInstance();
                }
            });

            using IContainer container = builder.Build();

            bool allPassed = ServiceVerifier.RunAllChecks(serviceType => container.Resolve(serviceType));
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
