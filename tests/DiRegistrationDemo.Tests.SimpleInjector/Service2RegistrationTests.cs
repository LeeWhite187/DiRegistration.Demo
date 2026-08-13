using DiRegistrationDemo.Service2.Lib.Abstractions;
using DiRegistrationDemo.Service2.Lib.Registration;
using SimpleInjector;

namespace DiRegistrationDemo.Tests.SimpleInjector;

/// <summary>
/// Verifies that Service2.Lib's delegate-based registrar registers its services
/// correctly when adapted onto Simple Injector.
/// </summary>
[TestClass]
public sealed class Service2RegistrationTests
{
    private static Container BuildContainer()
    {
        var container = new Container();

        DelegateRegistrar.RegisterServices((serviceType, implementationType, lifetime) =>
            container.Register(
                serviceType,
                implementationType,
                lifetime == RegistrationLifetime.Singleton ? Lifestyle.Singleton : Lifestyle.Transient));

        container.Verify();
        return container;
    }

    [TestMethod]
    public void RegisterServices_TextFormattingService_ResolvesAndFormats()
    {
        using Container container = BuildContainer();

        ITextFormattingService formatter = container.GetInstance<ITextFormattingService>();

        Assert.AreEqual("noitartsiger", formatter.Reverse("registration"));
        Assert.AreEqual(3, formatter.CountWords("dependency injection demo"));
    }

    [TestMethod]
    public void RegisterServices_TextFormattingService_IsTransient()
    {
        using Container container = BuildContainer();

        ITextFormattingService first = container.GetInstance<ITextFormattingService>();
        ITextFormattingService second = container.GetInstance<ITextFormattingService>();

        Assert.AreNotEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_VisitTrackerService_IsSingleton()
    {
        using Container container = BuildContainer();

        IVisitTrackerService first = container.GetInstance<IVisitTrackerService>();
        IVisitTrackerService second = container.GetInstance<IVisitTrackerService>();

        Assert.AreEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_VisitTrackerService_SharesStateAcrossResolutions()
    {
        using Container container = BuildContainer();

        IVisitTrackerService writer = container.GetInstance<IVisitTrackerService>();
        IVisitTrackerService reader = container.GetInstance<IVisitTrackerService>();

        writer.RecordVisit();
        writer.RecordVisit();

        Assert.AreEqual(2, reader.TotalVisits);
    }
}
