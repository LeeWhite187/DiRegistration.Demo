using DiRegistrationDemo.Service2.Lib.Abstractions;
using DiRegistrationDemo.Service2.Lib.Registration;
using Microsoft.Extensions.DependencyInjection;

namespace DiRegistrationDemo.Tests.MicrosoftDi;

/// <summary>
/// Verifies that Service2.Lib's delegate-based registrar registers its services
/// correctly when adapted onto Microsoft.Extensions.DependencyInjection.
/// </summary>
[TestClass]
public sealed class Service2RegistrationTests
{
    private static ServiceProvider BuildProvider()
    {
        IServiceCollection services = new ServiceCollection();

        DelegateRegistrar.RegisterServices((serviceType, implementationType, lifetime) =>
            services.Add(ServiceDescriptor.Describe(
                serviceType,
                implementationType,
                lifetime == RegistrationLifetime.Singleton ? ServiceLifetime.Singleton : ServiceLifetime.Transient)));

        return services.BuildServiceProvider();
    }

    [TestMethod]
    public void RegisterServices_NullCallback_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => DelegateRegistrar.RegisterServices(null!));
    }

    [TestMethod]
    public void RegisterServices_TextFormattingService_ResolvesAndFormats()
    {
        using ServiceProvider provider = BuildProvider();

        ITextFormattingService formatter = provider.GetRequiredService<ITextFormattingService>();

        Assert.AreEqual("noitartsiger", formatter.Reverse("registration"));
        Assert.AreEqual(3, formatter.CountWords("dependency injection demo"));
    }

    [TestMethod]
    public void RegisterServices_TextFormattingService_IsTransient()
    {
        using ServiceProvider provider = BuildProvider();

        ITextFormattingService first = provider.GetRequiredService<ITextFormattingService>();
        ITextFormattingService second = provider.GetRequiredService<ITextFormattingService>();

        Assert.AreNotEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_VisitTrackerService_IsSingleton()
    {
        using ServiceProvider provider = BuildProvider();

        IVisitTrackerService first = provider.GetRequiredService<IVisitTrackerService>();
        IVisitTrackerService second = provider.GetRequiredService<IVisitTrackerService>();

        Assert.AreEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_VisitTrackerService_SharesStateAcrossResolutions()
    {
        using ServiceProvider provider = BuildProvider();

        IVisitTrackerService writer = provider.GetRequiredService<IVisitTrackerService>();
        IVisitTrackerService reader = provider.GetRequiredService<IVisitTrackerService>();

        writer.RecordVisit();
        writer.RecordVisit();

        Assert.AreEqual(2, reader.TotalVisits);
    }
}
