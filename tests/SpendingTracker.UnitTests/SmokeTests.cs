namespace SpendingTracker.UnitTests;

// Placeholder so CI has a unit test to run. Delete it when you add the first real
// domain test in M1.
[TestClass]
public sealed class SmokeTests
{
    [TestMethod]
    public void DomainAssembly_Loads()
    {
        Assert.AreEqual("SpendingTracker.Domain", typeof(SpendingTracker.Domain.AssemblyMarker).Assembly.GetName().Name);
    }
}
