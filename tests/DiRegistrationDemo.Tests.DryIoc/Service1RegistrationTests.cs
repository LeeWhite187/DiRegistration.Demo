using DiRegistrationDemo.Service1.Lib.Abstractions;
using DiRegistrationDemo.Service1.Lib.Registration;
using DryIoc;

namespace DiRegistrationDemo.Tests.DryIoc;

/// <summary>
/// Verifies that Service1.Lib's container-detection registrar registers its services
/// correctly with DryIoc.
/// </summary>
[TestClass]
public sealed class Service1RegistrationTests
{
    private static IContainer BuildContainer()
    {
        var container = new Container();
        ContainerRegistrar.RegisterServices(container);
        return container;
    }

    [TestMethod]
    public void IdentifyProvider_ReturnsDryIoc_ForContainer()
    {
        using var container = new Container();

        string provider = ContainerRegistrar.IdentifyProvider(container);

        Assert.AreEqual("DryIoc", provider);
    }

    [TestMethod]
    public void RegisterServices_CalculationService_ResolvesAndComputes()
    {
        using IContainer container = BuildContainer();

        ICalculationService calculator = container.Resolve<ICalculationService>();

        Assert.AreEqual(42, calculator.Add(19, 23));
        Assert.AreEqual(42, calculator.Multiply(6, 7));
    }

    [TestMethod]
    public void RegisterServices_CalculationService_IsTransient()
    {
        using IContainer container = BuildContainer();

        ICalculationService first = container.Resolve<ICalculationService>();
        ICalculationService second = container.Resolve<ICalculationService>();

        Assert.AreNotEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_SessionCounterService_IsSingleton()
    {
        using IContainer container = BuildContainer();

        ISessionCounterService first = container.Resolve<ISessionCounterService>();
        ISessionCounterService second = container.Resolve<ISessionCounterService>();

        Assert.AreEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_SessionCounterService_SharesStateAcrossResolutions()
    {
        using IContainer container = BuildContainer();

        ISessionCounterService writer = container.Resolve<ISessionCounterService>();
        ISessionCounterService reader = container.Resolve<ISessionCounterService>();

        writer.Increment();
        writer.Increment();

        Assert.AreEqual(2, reader.CurrentCount);
    }
}
