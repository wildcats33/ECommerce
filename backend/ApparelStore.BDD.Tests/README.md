# ApparelStore BDD Tests

This project contains **Behavior-Driven Development (BDD)** tests for the ApparelStore e-commerce application using **SpecFlow**.

> **📝 IMPORTANT:** This is an **educational project** designed to teach BDD concepts. The step definitions use simplified entities for clarity. Read [IMPORTANT_NOTE.md](IMPORTANT_NOTE.md) for details on how to use this project for learning vs. production use.

## 📁 What's Inside

### Feature Files (Plain English Specifications)
- **ProductSearch.feature** - Product discovery and filtering scenarios
- **ShoppingCart.feature** - Shopping cart management scenarios  
- **OrderPlacement.feature** - Order processing and checkout scenarios

### Step Definitions (C# Implementations)
- **ProductSearchStepDefinitions.cs** - Implements product search steps
- **ShoppingCartStepDefinitions.cs** - Implements cart management steps
- **OrderPlacementStepDefinitions.cs** - Implements order placement steps

### Supporting Files
- **TestContext.cs** - Shared test state across scenarios
- **Hooks.cs** - Test lifecycle management
- **BDD_GUIDE.md** - Comprehensive BDD tutorial and concepts
- **QUICK_REFERENCE.md** - Quick command and syntax reference

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code with C# extension

### Run All Tests
```powershell
cd backend\ApparelStore.BDD.Tests
dotnet test
```

### Run Specific Feature
```powershell
# Product search tests
dotnet test --filter "FullyQualifiedName~ProductSearch"

# Shopping cart tests
dotnet test --filter "FullyQualifiedName~ShoppingCart"

# Order placement tests
dotnet test --filter "FullyQualifiedName~OrderPlacement"
```

## 📖 Learning BDD

### New to BDD?
Start with [BDD_GUIDE.md](BDD_GUIDE.md) for a complete tutorial covering:
- What is BDD and why use it
- How Gherkin translates to code
- Complete examples with explanations
- Best practices and patterns

### Need Quick Reference?
Check [QUICK_REFERENCE.md](QUICK_REFERENCE.md) for:
- Common commands
- Gherkin syntax
- Step definition patterns
- Assertion examples

## 🎯 Example Scenario

**Feature File (Gherkin):**
```gherkin
Scenario: Add single item to empty cart
    Given my shopping cart is empty
    When I add 1 "White T-Shirt" to my cart
    Then my cart should contain 1 item
    And the cart total should be 19.99
```

**Step Definition (C#):**
```csharp
[When(@"I add (.*) ""([^""]*)"" to my cart")]
public void WhenIAddToMyCart(int quantity, string productName)
{
    var product = _testContext.Products.First(p => p.Name == productName);
    var cartItem = new CartItem
    {
        ProductId = product.Id,
        Quantity = quantity
    };
    _currentCart.Items.Add(cartItem);
}
```

**Assertion:**
```csharp
[Then(@"my cart should contain (.*) item")]
public void ThenMyCartShouldContain(int expectedCount)
{
    _currentCart.Items.Count.Should().Be(expectedCount);
}
```

## 🔍 What You'll Learn

By exploring these tests, you'll understand:

1. **How BDD bridges business and tech teams**
   - Feature files use plain English
   - Business stakeholders can read and validate scenarios
   - Tests become living documentation

2. **Given-When-Then pattern**
   - **Given** = Setup the initial state
   - **When** = Perform an action
   - **Then** = Verify the outcome

3. **How Gherkin translates to code**
   - Each step in a feature file maps to a C# method
   - Regular expressions extract parameters
   - Tables become structured data

4. **Scenario organization**
   - Background for common setup
   - Scenario Outline for data-driven tests
   - Examples for multiple test cases

## 📊 Test Coverage

### Product Search (7 scenarios)
✅ Basic text search  
✅ Category filtering  
✅ Price range filtering  
✅ Empty results  
✅ Multiple search terms (Scenario Outline)  
✅ Sorting  
✅ Out of stock handling  

### Shopping Cart (9 scenarios)
✅ Add items  
✅ Update quantities  
✅ Remove items  
✅ Clear cart  
✅ Stock validation  
✅ Cart persistence  
✅ Error handling  

### Order Placement (9 scenarios)
✅ Place single/multiple item orders  
✅ Shipping cost calculation  
✅ Stock management  
✅ Order history  
✅ Order cancellation  
✅ Validation rules  

## 🛠️ Technology Stack

- **SpecFlow 3.9** - BDD framework for .NET
- **NUnit 3** - Test runner
- **FluentAssertions 6** - Readable assertions
- **.NET 8.0** - Target framework

## 📦 Dependencies

```xml
<PackageReference Include="SpecFlow.NUnit" Version="3.9.74" />
<PackageReference Include="SpecFlow.Plus.LivingDocPlugin" Version="3.9.57" />
<PackageReference Include="NUnit" Version="3.13.3" />
<PackageReference Include="FluentAssertions" Version="6.12.0" />
```

## 🎓 Next Steps

1. **Read the guides:**
   - Start with [BDD_GUIDE.md](BDD_GUIDE.md)
   - Keep [QUICK_REFERENCE.md](QUICK_REFERENCE.md) handy

2. **Run the tests:**
   ```powershell
   dotnet test
   ```

3. **Explore the code:**
   - Open a feature file to see business scenarios
   - Check the corresponding step definition to see implementation
   - Notice how they connect via regex patterns

4. **Try modifying:**
   - Add a new scenario to an existing feature
   - Run tests to see it fail
   - Implement the step definition
   - Watch it pass! ✅

5. **Create your own:**
   - Add a new feature file
   - Write scenarios in Gherkin
   - Implement step definitions
   - Verify with tests

## 💡 Key Concepts

### Living Documentation
These tests serve dual purposes:
- **Executable specifications** that validate behavior
- **Up-to-date documentation** that's always accurate

### Ubiquitous Language
Feature files use the same terminology as the business domain, creating a shared understanding between all stakeholders.

### Test Isolation
Each scenario runs independently with fresh test data, ensuring reliable and repeatable tests.

## 🤝 Contributing

When adding new features:
1. Write the feature file first (specification)
2. Run tests (they'll fail with missing steps)
3. Implement step definitions
4. Implement actual business logic
5. Verify tests pass

---

**Happy Testing!** 🎉

For questions or issues, refer to the [BDD_GUIDE.md](BDD_GUIDE.md) or SpecFlow documentation at https://docs.specflow.org/
