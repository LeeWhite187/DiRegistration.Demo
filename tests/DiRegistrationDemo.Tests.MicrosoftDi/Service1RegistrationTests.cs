using DiRegistrationDemo.Service1.Lib.Abstractions;
using DiRegistrationDemo.Service1.Lib.Registration;
using Microsoft.Extensions.DependencyInjection;

namespace DiRegistrationDemo.Tests.MicrosoftDi;

/// <summary>
/// Verifies that Service1.Lib's container-detection registrar registers its services
/// correctly with Microsoft.Extensions.DependencyInjection.
/// </summary>
[TestClass]
public sealed class Service1RegistrationTests
{
    private static ServiceProvider BuildProvider()
    {
        IServiceCollection services = new ServiceCollection();
        ContainerRegistrar.RegisterServices(services);
        return services.BuildServiceProvider();
    }

    [TestMethod]
    public void IdentifyProvider_ReturnsMicrosoftDi_ForServiceCollection()
    {
        string provider = ContainerRegistrar.IdentifyProvider(new ServiceCollection());

        Assert.AreEqual("Microsoft.Extensions.DependencyInjection", provider);
    }

    [TestMethod]
    public void RegisterServices_CalculationService_ResolvesAndComputes()
    {
        using ServiceProvider provider = BuildProvider();

        ICalculationService calculator = provider.GetRequiredService<ICalculationService>();

        Assert.AreEqual(42, calculator.Add(19, 23));
        Assert.AreEqual(42, calculator.Multiply(6, 7));
    }

    [TestMethod]
    public void RegisterServices_CalculationService_IsTransient()
    {
        using ServiceProvider provider = BuildProvider();

        ICalculationService first = provider.GetRequiredService<ICalculationService>();
        ICalculationService second = provider.GetRequiredService<ICalculationService>();

        Assert.AreNotEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_SessionCounterService_IsSingleton()
    {
        using ServiceProvider provider = BuildProvider();

        ISessionCounterService first = provider.GetRequiredService<ISessionCounterService>();
        ISessionCounterService second = provider.GetRequiredService<ISessionCounterService>();

        Assert.AreEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_SessionCounterService_SharesStateAcrossResolutions()
    {
        using ServiceProvider provider = BuildProvider();

        ISessionCounterService writer = provider.GetRequiredService<ISessionCounterService>();
        ISessionCounterService reader = provider.GetRequiredService<ISessionCounterService>();

        writer.Increment();
        writer.Increment();

        Assert.AreEqual(2, reader.CurrentCount);
    }
}
