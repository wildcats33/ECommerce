# Behavior-Driven Development (BDD) with SpecFlow

## 🎯 What is BDD?

**Behavior-Driven Development (BDD)** is a software development approach that:
- **Bridges the gap** between business stakeholders and technical teams
- **Documents requirements** in plain English (or other natural languages)
- **Creates executable specifications** that serve as both documentation and tests
- **Focuses on behavior** rather than implementation details

## 🔄 The BDD Flow: From Specification to Test

```
Business Requirement
       ↓
Feature File (Gherkin)
       ↓
Step Definitions (C# Code)
       ↓
Test Execution
       ↓
Living Documentation
```

## 📋 Key Components

### 1. **Feature Files** (.feature)
Written in **Gherkin syntax** - a business-readable language that describes software behavior.

**Location:** `Features/` directory

**Structure:**
```gherkin
Feature: [Feature Name]
    As a [role]
    I want to [action]
    So that [benefit]

Background:
    [Common setup for all scenarios]

Scenario: [Scenario Name]
    Given [precondition]
    When [action]
    Then [expected outcome]
```

### 2. **Step Definitions** (.cs)
C# methods that implement the steps written in Gherkin.

**Location:** `StepDefinitions/` directory

**Attributes:**
- `[Given]` - Sets up the initial state
- `[When]` - Performs an action
- `[Then]` - Verifies the outcome

### 3. **Test Context**
Shared state between step definitions within a scenario.

### 4. **Hooks**
Special methods that run at specific points in the test lifecycle.

## 📖 Complete Example Walkthrough

### Example 1: Simple Product Search

#### Feature File (ProductSearch.feature)
```gherkin
Scenario: Search products by name
    Given I am on the products page
    When I search for "Jeans"
    Then I should see 1 product in the results
    And the results should contain "Blue Denim Jeans"
```

#### Step Definitions (ProductSearchStepDefinitions.cs)
```csharp
[Given(@"I am on the products page")]
public void GivenIAmOnTheProductsPage()
{
    // Setup: Navigate to products page
    _scenarioContext["CurrentPage"] = "Products";
}

[When(@"I search for ""([^""]*)""")]
public void WhenISearchFor(string searchTerm)
{
    // Action: Perform search
    _searchResults = _testContext.Products
        .Where(p => p.Name.Contains(searchTerm))
        .ToList();
}

[Then(@"I should see (.*) product in the results")]
public void ThenIShouldSeeProductsInTheResults(int expectedCount)
{
    // Verification: Assert results
    _searchResults.Should().HaveCount(expectedCount);
}

[Then(@"the results should contain ""([^""]*)""")]
public void ThenTheResultsShouldContain(string productName)
{
    // Verification: Check specific product
    _searchResults.Should().Contain(p => p.Name == productName);
}
```

#### Execution Flow
1. **Given** → Sets up test state (navigates to page)
2. **When** → Executes the action (searches for "Jeans")
3. **Then** → Verifies the first expectation (1 result)
4. **And** → Verifies the second expectation (contains "Blue Denim Jeans")

### Example 2: Data Tables

#### Feature File
```gherkin
Given the following products exist in the catalog:
    | Name                | Category | Price | Stock |
    | Blue Denim Jeans    | Pants    | 59.99 | 10    |
    | Red Cotton T-Shirt  | Shirts   | 24.99 | 25    |
```

#### Step Definition
```csharp
[Given(@"the following products exist in the catalog:")]
public void GivenTheFollowingProductsExist(Table table)
{
    // Convert table to objects automatically
    var products = table.CreateSet<ProductTableRow>();
    
    foreach (var productRow in products)
    {
        var product = new Product
        {
            Name = productRow.Name,
            Price = productRow.Price,
            StockQuantity = productRow.Stock
        };
        _testContext.Products.Add(product);
    }
}
```

**Benefits:**
- ✅ Multiple test data in one step
- ✅ Readable format for stakeholders
- ✅ Easy to maintain and extend

### Example 3: Scenario Outlines (Data-Driven Tests)

#### Feature File
```gherkin
Scenario Outline: Search multiple product types
    When I search for "<SearchTerm>"
    Then I should see <ResultCount> product in the results

    Examples:
        | SearchTerm | ResultCount |
        | Jacket     | 1           |
        | Sneakers   | 1           |
        | Dress      | 1           |
```

**Result:** One scenario definition → Three test executions

## 🏗️ Project Structure

```
ApparelStore.BDD.Tests/
├── Features/
│   ├── ProductSearch.feature       # Product search scenarios
│   ├── ShoppingCart.feature        # Cart management scenarios
│   └── OrderPlacement.feature      # Order processing scenarios
├── StepDefinitions/
│   ├── ProductSearchStepDefinitions.cs
│   ├── ShoppingCartStepDefinitions.cs
│   └── OrderPlacementStepDefinitions.cs
├── TestContext.cs                  # Shared test state
├── Hooks.cs                        # Test lifecycle hooks
├── specflow.json                   # SpecFlow configuration
└── ApparelStore.BDD.Tests.csproj   # Project file
```

## 🎭 Gherkin Keywords

| Keyword | Purpose | Example |
|---------|---------|---------|
| **Feature** | Describes the feature | `Feature: Product Search` |
| **Scenario** | Describes a test case | `Scenario: Search by name` |
| **Given** | Sets up preconditions | `Given I am logged in` |
| **When** | Performs an action | `When I add item to cart` |
| **Then** | Verifies outcome | `Then cart should contain 1 item` |
| **And** | Continues previous step type | `And the total should be $9.99` |
| **But** | Negative continuation | `But the item should not be "Shoes"` |
| **Background** | Common steps for all scenarios | `Background: User is logged in` |
| **Scenario Outline** | Template for multiple tests | See Example 3 above |
| **Examples** | Data for Scenario Outline | See Example 3 above |

## 🔍 Regular Expressions in Step Definitions

Step definitions use regex to capture parameters:

```csharp
// Capture string in quotes
[When(@"I search for ""([^""]*)""")]
public void WhenISearchFor(string searchTerm) { }

// Capture number
[Then(@"I should see (.*) products")]
public void ThenIShouldSeeProducts(int count) { }

// Capture decimal
[Then(@"the total should be (.*)")]
public void ThenTheTotalShouldBe(decimal total) { }

// Optional plural handling
[Then(@"my cart should contain (.*) (?:item|items)")]
public void ThenMyCartShouldContain(int count) { }
```

## 🧪 Running the Tests

### Via Command Line
```powershell
# Navigate to the BDD test project
cd backend\ApparelStore.BDD.Tests

# Run all BDD tests
dotnet test

# Run specific feature
dotnet test --filter "FullyQualifiedName~ProductSearch"

# Run with verbose output
dotnet test --logger "console;verbosity=detailed"
```

### Via Visual Studio
1. Open Test Explorer (Test → Test Explorer)
2. Tests are organized by feature
3. Right-click to run individual scenarios or entire features

## 📊 Test Output

When you run a scenario, you'll see:

```
========================================
Starting new scenario...
========================================
  Executing: Given I am on the products page
  ✓ Step passed
  Executing: When I search for "Jeans"
  ✓ Step passed
  Executing: Then I should see 1 product in the results
  ✓ Step passed
  Executing: And the results should contain "Blue Denim Jeans"
  ✓ Step passed
========================================
Scenario completed: Search products by name
Status: OK
========================================
```

## 🎯 Benefits of BDD

### 1. **Common Language**
- Business analysts can read and understand tests
- Reduces miscommunication between teams
- Features serve as living documentation

### 2. **Executable Specifications**
```
Traditional Requirements Doc ❌ Gets outdated
BDD Feature Files ✅ Always reflect current behavior
```

### 3. **Test-First Development**
1. Write feature file (what should happen)
2. Run tests (they fail - steps not implemented)
3. Implement step definitions
4. Implement actual code
5. Tests pass ✅

### 4. **Regression Testing**
- Business scenarios become automated tests
- Confidence in refactoring
- Living documentation stays current

## 📝 Best Practices

### ✅ DO:
- **Write from user perspective**: "I want to add items to cart"
- **Focus on behavior, not implementation**: Don't mention buttons or HTML elements
- **Keep scenarios independent**: Each should run standalone
- **Use Background for common setup**: Reduces duplication
- **Make scenarios readable**: Business stakeholders should understand them

### ❌ DON'T:
- **Include technical details**: "Click button with ID 'btn-submit'" ❌
- **Make scenarios depend on each other**: They should be isolated
- **Over-specify**: Keep steps high-level and focused on behavior
- **Test every edge case**: Focus on business-critical paths
- **Put assertions in Given/When steps**: Only in Then steps

## 🔄 BDD Workflow Example

### 1. **Business Requirement**
> "As a customer, I want to add items to my cart so I can purchase multiple products at once."

### 2. **Translate to Feature**
```gherkin
Feature: Shopping Cart Management
    As a customer
    I want to manage items in my shopping cart
    So that I can control what I'm going to purchase

Scenario: Add single item to empty cart
    Given my shopping cart is empty
    When I add 1 "White T-Shirt" to my cart
    Then my cart should contain 1 item
    And the cart total should be 19.99
```

### 3. **Run Test** (Fails - no implementation)
```
UndefinedStepException: No matching step definition found
```

### 4. **Implement Step Definitions**
```csharp
[When(@"I add (.*) ""([^""]*)"" to my cart")]
public void WhenIAddToMyCart(int quantity, string productName)
{
    var product = _testContext.Products.First(p => p.Name == productName);
    // Implementation...
}
```

### 5. **Implement Business Logic**
```csharp
// CartService.cs
public void AddItemToCart(int productId, int quantity)
{
    // Actual business logic
}
```

### 6. **Run Test** (Passes ✅)

### 7. **Living Documentation**
The feature file now documents **exactly** how the system behaves.

## 🚀 Getting Started

1. **Add BDD project to solution:**
   ```powershell
   dotnet sln add backend\ApparelStore.BDD.Tests\ApparelStore.BDD.Tests.csproj
   ```

2. **Restore packages:**
   ```powershell
   cd backend\ApparelStore.BDD.Tests
   dotnet restore
   ```

3. **Build the project:**
   ```powershell
   dotnet build
   ```

4. **Run the tests:**
   ```powershell
   dotnet test
   ```

## 📚 Learning Resources

- **SpecFlow Documentation**: https://docs.specflow.org/
- **Gherkin Reference**: https://cucumber.io/docs/gherkin/reference/
- **BDD Best Practices**: https://cucumber.io/docs/bdd/

## 🎓 Key Takeaways

1. **BDD bridges business and technical teams** through a common language
2. **Feature files are executable specifications** - they're both documentation and tests
3. **Given-When-Then structure** clearly defines test scenarios
4. **Step definitions translate** plain English to code
5. **Living documentation** stays synchronized with actual system behavior

---

**Remember:** The goal of BDD is not just testing - it's creating a shared understanding of how the system should behave! 🎯
