using Autofac;
using DiRegistrationDemo.Service2.Lib.Abstractions;
using DiRegistrationDemo.Service2.Lib.Registration;

namespace DiRegistrationDemo.Tests.Autofac;

/// <summary>
/// Verifies that Service2.Lib's delegate-based registrar registers its services
/// correctly when adapted onto Autofac.
/// </summary>
[TestClass]
public sealed class Service2RegistrationTests
{
    private static IContainer BuildContainer()
    {
        var builder = new ContainerBuilder();

        DelegateRegistrar.RegisterServices((serviceType, implementationType, lifetime) =>
        {
            var registration = builder.RegisterType(implementationType).As(serviceType);
            if (lifetime == RegistrationLifetime.Singleton)
            {
                registration.SingleInstance();
            }
        });

        return builder.Build();
    }

    [TestMethod]
    public void RegisterServices_TextFormattingService_ResolvesAndFormats()
    {
        using IContainer container = BuildContainer();

        ITextFormattingService formatter = container.Resolve<ITextFormattingService>();

        Assert.AreEqual("noitartsiger", formatter.Reverse("registration"));
        Assert.AreEqual(3, formatter.CountWords("dependency injection demo"));
    }

    [TestMethod]
    public void RegisterServices_TextFormattingService_IsTransient()
    {
        using IContainer container = BuildContainer();

        ITextFormattingService first = container.Resolve<ITextFormattingService>();
        ITextFormattingService second = container.Resolve<ITextFormattingService>();

        Assert.AreNotEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_VisitTrackerService_IsSingleton()
    {
        using IContainer container = BuildContainer();

        IVisitTrackerService first = container.Resolve<IVisitTrackerService>();
        IVisitTrackerService second = container.Resolve<IVisitTrackerService>();

        Assert.AreEqual(first.InstanceId, second.InstanceId);
    }

    [TestMethod]
    public void RegisterServices_VisitTrackerService_SharesStateAcrossResolutions()
    {
        using IContainer container = BuildContainer();

        IVisitTrackerService writer = container.Resolve<IVisitTrackerService>();
        IVisitTrackerService reader = container.Resolve<IVisitTrackerService>();

        writer.RecordVisit();
        writer.RecordVisit();

        Assert.AreEqual(2, reader.TotalVisits);
    }
}
