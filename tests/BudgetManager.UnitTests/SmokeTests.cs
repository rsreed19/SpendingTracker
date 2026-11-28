namespace BudgetManager.UnitTests;

// Placeholder so CI has a unit test to run. Delete it when you add the first real
// domain test in M1.
public class SmokeTests
{
    [Fact]
    public void DomainAssembly_Loads()
    {
        Assert.Equal("BudgetManager.Domain", typeof(BudgetManager.Domain.AssemblyMarker).Assembly.GetName().Name);
    }
}
