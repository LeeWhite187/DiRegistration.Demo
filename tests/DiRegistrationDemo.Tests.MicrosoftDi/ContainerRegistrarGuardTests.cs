using DiRegistrationDemo.Service1.Lib.Registration;

namespace DiRegistrationDemo.Tests.MicrosoftDi;

/// <summary>
/// Verifies Service1.Lib's registrar guard behavior for null and unrecognized
/// registration targets. These checks are provider-independent and live here so
/// they run exactly once across the test suite.
/// </summary>
[TestClass]
public sealed class ContainerRegistrarGuardTests
{
    [TestMethod]
    public void RegisterServices_NullTarget_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => ContainerRegistrar.RegisterServices(null!));
    }

    [TestMethod]
    public void IdentifyProvider_NullTarget_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => ContainerRegistrar.IdentifyProvider(null!));
    }

    [TestMethod]
    public void RegisterServices_UnrecognizedTarget_ThrowsUnsupportedRegistrationTargetException()
    {
        var exception = Assert.ThrowsException<UnsupportedRegistrationTargetException>(
            () => ContainerRegistrar.RegisterServices(new object()));

        Assert.AreEqual(typeof(object), exception.TargetType);
        StringAssert.Contains(exception.Message, "Autofac");
        StringAssert.Contains(exception.Message, "DryIoc");
        StringAssert.Contains(exception.Message, "SimpleInjector");
        StringAssert.Contains(exception.Message, "LightInject");
        StringAssert.Contains(exception.Message, "Microsoft.Extensions.DependencyInjection");
    }
}
