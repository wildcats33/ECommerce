using TechTalk.SpecFlow;

namespace ApparelStore.BDD.Tests;

/// <summary>
/// SpecFlow Hooks - These methods run at various points in the test lifecycle
/// and help set up and tear down test scenarios.
/// </summary>
[Binding]
public class Hooks
{
    private readonly TestContext _testContext;

    public Hooks(TestContext testContext)
    {
        _testContext = testContext;
    }

    /// <summary>
    /// Runs before each scenario
    /// This ensures each scenario starts with a clean slate
    /// </summary>
    [BeforeScenario]
    public void BeforeScenario()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("Starting new scenario...");
        Console.WriteLine("========================================");
        
        // Reset test context for scenario isolation
        _testContext.Reset();
    }

    /// <summary>
    /// Runs after each scenario
    /// Useful for cleanup and logging
    /// </summary>
    [AfterScenario]
    public void AfterScenario(ScenarioContext scenarioContext)
    {
        Console.WriteLine("========================================");
        Console.WriteLine($"Scenario completed: {scenarioContext.ScenarioInfo.Title}");
        Console.WriteLine($"Status: {scenarioContext.ScenarioExecutionStatus}");
        Console.WriteLine("========================================");
    }

    /// <summary>
    /// Runs before each step
    /// Useful for debugging and detailed logging
    /// </summary>
    [BeforeStep]
    public void BeforeStep(ScenarioContext scenarioContext)
    {
        var stepInfo = scenarioContext.StepContext.StepInfo;
        Console.WriteLine($"  Executing: {stepInfo.StepDefinitionType} {stepInfo.Text}");
    }

    /// <summary>
    /// Runs after each step
    /// Can log step results or capture screenshots in UI tests
    /// </summary>
    [AfterStep]
    public void AfterStep(ScenarioContext scenarioContext)
    {
        if (scenarioContext.TestError != null)
        {
            Console.WriteLine($"  ❌ Step failed: {scenarioContext.TestError.Message}");
        }
        else
        {
            Console.WriteLine($"  ✓ Step passed");
        }
    }
}
