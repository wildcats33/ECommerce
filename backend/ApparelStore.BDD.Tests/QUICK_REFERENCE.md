# BDD Quick Reference

## Running Tests

```powershell
# Run all BDD tests
dotnet test

# Run specific feature
dotnet test --filter "FullyQualifiedName~ProductSearch"
dotnet test --filter "FullyQualifiedName~ShoppingCart"
dotnet test --filter "FullyQualifiedName~OrderPlacement"

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"
```

## Feature Files Overview

### 1. ProductSearch.feature
**Tests:** Product discovery and filtering
- Search by name
- Filter by category
- Filter by price range
- Sort products
- Handle out of stock items

**Key Scenarios:**
- Basic search functionality
- Category filtering
- Price range filtering
- Empty search results
- Sorting by price

### 2. ShoppingCart.feature
**Tests:** Cart management operations
- Add items to cart
- Update quantities
- Remove items
- Clear cart
- Stock validation
- Cart persistence

**Key Scenarios:**
- Adding single/multiple items
- Updating item quantities
- Removing items
- Clearing entire cart
- Stock availability checks
- Session persistence

### 3. OrderPlacement.feature
**Tests:** Order processing workflow
- Place orders
- Calculate shipping costs
- Manage order history
- Cancel orders
- Stock management

**Key Scenarios:**
- Single/multiple item orders
- Shipping cost calculation
- Stock reduction
- Order cancellation
- Order history viewing

## Gherkin Syntax Quick Reference

```gherkin
Feature: [Feature Name]
    As a [role]
    I want [feature]
    So that [benefit]

Background:
    Given [common setup for all scenarios]

Scenario: [Scenario Name]
    Given [precondition]
    And [additional precondition]
    When [action]
    And [additional action]
    Then [expected result]
    And [additional expected result]

Scenario Outline: [Template Name]
    When I [action with <Parameter>]
    Then [expected <Result>]
    
    Examples:
        | Parameter | Result |
        | value1    | result1|
        | value2    | result2|
```

## Step Definition Patterns

### Capturing Parameters

```csharp
// String in quotes
[When(@"I search for ""([^""]*)""")]
public void WhenISearchFor(string searchTerm) { }

// Numbers
[Then(@"I should see (.*) products")]
public void ThenIShouldSeeProducts(int count) { }

// Decimals
[Then(@"the total should be (.*)")]
public void ThenTheTotal(decimal amount) { }
```

### Using Tables

```csharp
[Given(@"the following products exist:")]
public void GivenTheFollowingProducts(Table table)
{
    var products = table.CreateSet<ProductDto>();
    // Use products...
}
```

## Common Assertions (FluentAssertions)

```csharp
// Collections
result.Should().HaveCount(5);
result.Should().Contain(x => x.Name == "Product");
result.Should().NotBeEmpty();
result.Should().AllSatisfy(x => x.Price > 0);

// Values
value.Should().Be(expected);
value.Should().BeGreaterThan(10);
value.Should().BeLessThanOrEqualTo(100);

// Objects
object.Should().NotBeNull();
object.Should().BeOfType<Product>();
```

## Test Lifecycle

```
BeforeTestRun
    ↓
BeforeFeature
    ↓
    ┌─────────────────┐
    │ BeforeScenario  │ ← Runs for each scenario
    │      ↓          │
    │ BeforeStep      │ ← Runs for each step
    │      ↓          │
    │ [Step Execution]│
    │      ↓          │
    │ AfterStep       │
    │      ↓          │
    │ AfterScenario   │
    └─────────────────┘
    ↓
AfterFeature
    ↓
AfterTestRun
```

## Adding New Scenarios

1. **Write the scenario** in a .feature file
2. **Run tests** - SpecFlow will suggest step definitions
3. **Implement step definitions** in StepDefinitions classes
4. **Run tests again** to verify

## Debugging Tips

### View generated code
After building, check:
```
obj/Debug/net8.0/[FeatureName].feature.cs
```

### Missing step definitions
Error message shows the regex pattern to use:
```
No matching step definition found for:
  When I do something
  
Suggested step definition:
  [When(@"I do something")]
  public void WhenIDoSomething() { }
```

### Table mapping issues
Ensure property names in your class match table headers exactly.

## Project Structure

```
ApparelStore.BDD.Tests/
├── Features/                  # Gherkin feature files
│   ├── ProductSearch.feature
│   ├── ShoppingCart.feature
│   └── OrderPlacement.feature
├── StepDefinitions/          # C# step implementations
│   ├── ProductSearchStepDefinitions.cs
│   ├── ShoppingCartStepDefinitions.cs
│   └── OrderPlacementStepDefinitions.cs
├── TestContext.cs            # Shared test state
├── Hooks.cs                  # Lifecycle hooks
└── specflow.json             # Configuration
```

## Common Issues & Solutions

### Issue: Step not found
**Solution:** Check regex pattern matches exactly, including spaces and punctuation

### Issue: Table mapping fails
**Solution:** Verify class property names match table headers (case-sensitive)

### Issue: Step definitions in wrong class
**Solution:** Ensure `[Binding]` attribute is on the class

### Issue: Shared state between scenarios
**Solution:** Use TestContext and reset in BeforeScenario hook

## Best Practices Checklist

- ✅ Each scenario is independent
- ✅ Use Background for repeated setup
- ✅ Descriptive scenario names
- ✅ Focus on behavior, not implementation
- ✅ Keep steps reusable
- ✅ Use Scenario Outline for similar cases
- ✅ Assertions only in Then steps
- ✅ Clear error messages in assertions

## Example: Adding a New Feature

```gherkin
# 1. Create new feature file: Features/UserRegistration.feature

Feature: User Registration
    As a new user
    I want to create an account
    So that I can make purchases

Scenario: Register with valid details
    Given I am on the registration page
    When I enter my email "user@example.com"
    And I enter my password "SecurePass123"
    And I click register
    Then I should be logged in
    And I should see a welcome message
```

```csharp
// 2. Create step definitions: StepDefinitions/UserRegistrationStepDefinitions.cs

[Binding]
public class UserRegistrationStepDefinitions
{
    [Given(@"I am on the registration page")]
    public void GivenIAmOnRegistrationPage() { }
    
    [When(@"I enter my email ""([^""]*)""")]
    public void WhenIEnterEmail(string email) { }
    
    // ... implement remaining steps
}
```

```powershell
# 3. Run tests
dotnet test --filter "FullyQualifiedName~UserRegistration"
```

---

**Quick Start:** Run `dotnet test` to see all scenarios execute! 🚀
