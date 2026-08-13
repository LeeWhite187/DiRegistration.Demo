using DiRegistrationDemo.Service2.Lib.Abstractions;
using DiRegistrationDemo.Service2.Lib.Registration;
using LightInject;

namespace DiRegistrationDemo.Tests.LightInject;

/// <summary>
/// Verifies that Service2.Lib's delegate-based registrar registers its services
/// correctly when adapted onto LightInject.
/// </summary>
[TestClass]
public sealed class Service2RegistrationTests
{
    private static ServiceContainer BuildContainer()
    {
        var container = new ServiceContainer();

        DelegateRegistrar.RegisterServices((serviceType, implementationType, lifetime) =>
        {
            if (lifetime == RegistrationLifetime.Singleton)
            {
                container.Register(serviceType, implementationType, new PerContainerLifetime());
            }
            else
            {
                container.Register(serviceType, implementationType);
            }
        });

        return container;
    }

    [TestMethod]
    public void RegisterServices_TextFormattingService_ResolvesAndFormats()
    {
        using ServiceContainer container = BuildContainer();

        ITextFormattingService formatter = container.GetInstance<ITextFormattingService>();

        Assert.AreEqual("noitartsiger", formatter.Reverse("registration"));
        Assert.AreEqual(3, formatter.CountWords("dependency injection demo"));
    }

    [TestMethod]
    public void RegisterServices_TextFormattingService_IsTransient()
    {
        using ServiceContainer container = BuildContainer();

        ITextFormattingService first = container.GetInstance<ITextFormattingService>();
        ITextFormattingService second = container.GetInstance<ITextFormattingService>();

        Assert.AreNotEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_VisitTrackerService_IsSingleton()
    {
        using ServiceContainer container = BuildContainer();

        IVisitTrackerService first = container.GetInstance<IVisitTrackerService>();
        IVisitTrackerService second = container.GetInstance<IVisitTrackerService>();

        Assert.AreEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_VisitTrackerService_SharesStateAcrossResolutions()
    {
        using ServiceContainer container = BuildContainer();

        IVisitTrackerService writer = container.GetInstance<IVisitTrackerService>();
        IVisitTrackerService reader = container.GetInstance<IVisitTrackerService>();

        writer.RecordVisit();
        writer.RecordVisit();

        Assert.AreEqual(2, reader.TotalVisits);
    }
}
