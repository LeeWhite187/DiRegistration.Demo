using Autofac;
using DiRegistrationDemo.Service1.Lib.Abstractions;
using DiRegistrationDemo.Service1.Lib.Registration;

namespace DiRegistrationDemo.Tests.Autofac;

/// <summary>
/// Verifies that Service1.Lib's container-detection registrar registers its services
/// correctly with Autofac.
/// </summary>
[TestClass]
public sealed class Service1RegistrationTests
{
    private static IContainer BuildContainer()
    {
        var builder = new ContainerBuilder();
        ContainerRegistrar.RegisterServices(builder);
        return builder.Build();
    }

    [TestMethod]
    public void IdentifyProvider_ReturnsAutofac_ForContainerBuilder()
    {
        string provider = ContainerRegistrar.IdentifyProvider(new ContainerBuilder());

        Assert.AreEqual("Autofac", provider);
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
