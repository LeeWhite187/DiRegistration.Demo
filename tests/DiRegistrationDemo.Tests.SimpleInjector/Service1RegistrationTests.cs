using DiRegistrationDemo.Service1.Lib.Abstractions;
using DiRegistrationDemo.Service1.Lib.Registration;
using SimpleInjector;

namespace DiRegistrationDemo.Tests.SimpleInjector;

/// <summary>
/// Verifies that Service1.Lib's container-detection registrar registers its services
/// correctly with Simple Injector.
/// </summary>
[TestClass]
public sealed class Service1RegistrationTests
{
    private static Container BuildContainer()
    {
        var container = new Container();
        ContainerRegistrar.RegisterServices(container);
        container.Verify();
        return container;
    }

    [TestMethod]
    public void IdentifyProvider_ReturnsSimpleInjector_ForContainer()
    {
        using var container = new Container();

        string provider = ContainerRegistrar.IdentifyProvider(container);

        Assert.AreEqual("SimpleInjector", provider);
    }

    [TestMethod]
    public void RegisterServices_CalculationService_ResolvesAndComputes()
    {
        using Container container = BuildContainer();

        ICalculationService calculator = container.GetInstance<ICalculationService>();

        Assert.AreEqual(42, calculator.Add(19, 23));
        Assert.AreEqual(42, calculator.Multiply(6, 7));
    }

    [TestMethod]
    public void RegisterServices_CalculationService_IsTransient()
    {
        using Container container = BuildContainer();

        ICalculationService first = container.GetInstance<ICalculationService>();
        ICalculationService second = container.GetInstance<ICalculationService>();

        Assert.AreNotEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_SessionCounterService_IsSingleton()
    {
        using Container container = BuildContainer();

        ISessionCounterService first = container.GetInstance<ISessionCounterService>();
        ISessionCounterService second = container.GetInstance<ISessionCounterService>();

        Assert.AreEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_SessionCounterService_SharesStateAcrossResolutions()
    {
        using Container container = BuildContainer();

        ISessionCounterService writer = container.GetInstance<ISessionCounterService>();
        ISessionCounterService reader = container.GetInstance<ISessionCounterService>();

        writer.Increment();
        writer.Increment();

        Assert.AreEqual(2, reader.CurrentCount);
    }
}
