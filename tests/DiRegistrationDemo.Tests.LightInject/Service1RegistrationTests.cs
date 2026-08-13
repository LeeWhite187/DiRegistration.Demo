using DiRegistrationDemo.Service1.Lib.Abstractions;
using DiRegistrationDemo.Service1.Lib.Registration;
using LightInject;

namespace DiRegistrationDemo.Tests.LightInject;

/// <summary>
/// Verifies that Service1.Lib's container-detection registrar registers its services
/// correctly with LightInject.
/// </summary>
[TestClass]
public sealed class Service1RegistrationTests
{
    private static ServiceContainer BuildContainer()
    {
        var container = new ServiceContainer();
        ContainerRegistrar.RegisterServices(container);
        return container;
    }

    [TestMethod]
    public void IdentifyProvider_ReturnsLightInject_ForServiceContainer()
    {
        using var container = new ServiceContainer();

        string provider = ContainerRegistrar.IdentifyProvider(container);

        Assert.AreEqual("LightInject", provider);
    }

    [TestMethod]
    public void RegisterServices_CalculationService_ResolvesAndComputes()
    {
        using ServiceContainer container = BuildContainer();

        ICalculationService calculator = container.GetInstance<ICalculationService>();

        Assert.AreEqual(42, calculator.Add(19, 23));
        Assert.AreEqual(42, calculator.Multiply(6, 7));
    }

    [TestMethod]
    public void RegisterServices_CalculationService_IsTransient()
    {
        using ServiceContainer container = BuildContainer();

        ICalculationService first = container.GetInstance<ICalculationService>();
        ICalculationService second = container.GetInstance<ICalculationService>();

        Assert.AreNotEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_SessionCounterService_IsSingleton()
    {
        using ServiceContainer container = BuildContainer();

        ISessionCounterService first = container.GetInstance<ISessionCounterService>();
        ISessionCounterService second = container.GetInstance<ISessionCounterService>();

        Assert.AreEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_SessionCounterService_SharesStateAcrossResolutions()
    {
        using ServiceContainer container = BuildContainer();

        ISessionCounterService writer = container.GetInstance<ISessionCounterService>();
        ISessionCounterService reader = container.GetInstance<ISessionCounterService>();

        writer.Increment();
        writer.Increment();

        Assert.AreEqual(2, reader.CurrentCount);
    }
}
