using DiRegistrationDemo.Service2.Lib.Abstractions;
using DiRegistrationDemo.Service2.Lib.Registration;
using DryIoc;

namespace DiRegistrationDemo.Tests.DryIoc;

/// <summary>
/// Verifies that Service2.Lib's delegate-based registrar registers its services
/// correctly when adapted onto DryIoc.
/// </summary>
[TestClass]
public sealed class Service2RegistrationTests
{
    private static IContainer BuildContainer()
    {
        var container = new Container();

        DelegateRegistrar.RegisterServices((serviceType, implementationType, lifetime) =>
            container.Register(
                serviceType,
                implementationType,
                reuse: lifetime == RegistrationLifetime.Singleton ? Reuse.Singleton : Reuse.Transient));

        return container;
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
