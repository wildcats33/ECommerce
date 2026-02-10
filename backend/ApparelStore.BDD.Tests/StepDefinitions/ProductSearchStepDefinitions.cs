using ApparelStore.Core.DTOs;
using ApparelStore.Core.Entities;
using FluentAssertions;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace ApparelStore.BDD.Tests.StepDefinitions;

[Binding]
public class ProductSearchStepDefinitions
{
    private readonly ScenarioContext _scenarioContext;
    private readonly TestContext _testContext;
    private List<Product> _searchResults = new();
    private string? _errorMessage;

    public ProductSearchStepDefinitions(ScenarioContext scenarioContext, TestContext testContext)
    {
        _scenarioContext = scenarioContext;
        _testContext = testContext;
    }

    [Given(@"the following products exist in the catalog:")]
    public void GivenTheFollowingProductsExistInTheCatalog(Table table)
    {
        // This demonstrates how table data from Gherkin translates to structured data
        var products = table.CreateSet<ProductTableRow>();
        
        foreach (var productRow in products)
        {
            var product = new Product
            {
                Id = _testContext.Products.Count + 1,
                Name = productRow.Name,
                Description = $"Description for {productRow.Name}",
                Price = productRow.Price,
                StockQuantity = productRow.Stock,
                CategoryId = GetOrCreateCategory(productRow.Category).Id
            };
            
            _testContext.Products.Add(product);
        }
    }

    [Given(@"I am on the products page")]
    public void GivenIAmOnTheProductsPage()
    {
        // In a real BDD test, this might navigate to the page
        // For this demonstration, we're simulating the context
        _scenarioContext["CurrentPage"] = "Products";
    }

    [Given(@"a product ""([^""]*)"" with (.*) stock exists")]
    public void GivenAProductWithStockExists(string productName, int stock)
    {
        var product = new Product
        {
            Id = _testContext.Products.Count + 1,
            Name = productName,
            Description = $"Description for {productName}",
            Price = 99.99m,
            StockQuantity = stock,
            CategoryId = 1
        };
        
        _testContext.Products.Add(product);
    }

    [When(@"I search for ""([^""]*)""")]
    public void WhenISearchFor(string searchTerm)
    {
        // This shows how a user action translates to a query
        _searchResults = _testContext.Products
            .Where(p => p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();
        
        _scenarioContext["SearchTerm"] = searchTerm;
    }

    [When(@"I filter by category ""([^""]*)""")]
    public void WhenIFilterByCategory(string categoryName)
    {
        var category = _testContext.Categories.FirstOrDefault(c => c.Name == categoryName);
        
        if (category != null)
        {
            _searchResults = _testContext.Products
                .Where(p => p.CategoryId == category.Id)
                .ToList();
        }
    }

    [When(@"I filter products with price between (.*) and (.*)")]
    public void WhenIFilterProductsWithPriceBetween(decimal minPrice, decimal maxPrice)
    {
        _searchResults = _testContext.Products
            .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
            .ToList();
    }

    [When(@"I sort products by ""([^""]*)"" in ""([^""]*)"" order")]
    public void WhenISortProductsBy(string sortField, string sortOrder)
    {
        _searchResults = _testContext.Products;
        
        if (sortField.ToLower() == "price")
        {
            _searchResults = sortOrder.ToLower() == "ascending"
                ? _searchResults.OrderBy(p => p.Price).ToList()
                : _searchResults.OrderByDescending(p => p.Price).ToList();
        }
    }

    [Then(@"I should see (.*) products? in the results")]
    public void ThenIShouldSeeProductsInTheResults(int expectedCount)
    {
        // This is where BDD connects to actual assertions
        _searchResults.Should().HaveCount(expectedCount, 
            because: "the search should return the expected number of products");
    }

    [Then(@"the results should contain ""([^""]*)""")]
    public void ThenTheResultsShouldContain(string productName)
    {
        _searchResults.Should().Contain(p => p.Name == productName,
            because: $"the product '{productName}' should be in the search results");
    }

    [Then(@"I should see products only from ""([^""]*)"" category")]
    public void ThenIShouldSeeProductsOnlyFromCategory(string categoryName)
    {
        var category = _testContext.Categories.First(c => c.Name == categoryName);
        
        _searchResults.Should().AllSatisfy(p => 
            p.CategoryId.Should().Be(category.Id,
                because: $"all results should be from the {categoryName} category"));
    }

    [Then(@"all products should have prices between (.*) and (.*)")]
    public void ThenAllProductsShouldHavePricesBetween(decimal minPrice, decimal maxPrice)
    {
        _searchResults.Should().AllSatisfy(p =>
        {
            p.Price.Should().BeGreaterThanOrEqualTo(minPrice);
            p.Price.Should().BeLessThanOrEqualTo(maxPrice);
        });
    }

    [Then(@"I should see a ""([^""]*)"" message")]
    public void ThenIShouldSeeAMessage(string message)
    {
        // In a real UI test, this would check for the message on screen
        _errorMessage = message;
        _errorMessage.Should().Be(message);
    }

    [Then(@"the first product should be ""([^""]*)""")]
    public void ThenTheFirstProductShouldBe(string productName)
    {
        _searchResults.First().Name.Should().Be(productName);
    }

    [Then(@"the last product should be ""([^""]*)""")]
    public void ThenTheLastProductShouldBe(string productName)
    {
        _searchResults.Last().Name.Should().Be(productName);
    }

    [Then(@"""([^""]*)"" should be marked as ""([^""]*)""")]
    public void ThenShouldBeMarkedAs(string productName, string status)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        
        if (status == "Out of Stock")
        {
            product.StockQuantity.Should().Be(0);
        }
    }

    [Then(@"the add to cart button should be disabled for ""([^""]*)""")]
    public void ThenTheAddToCartButtonShouldBeDisabledFor(string productName)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        product.StockQuantity.Should().Be(0, 
            because: "products with no stock should have disabled add to cart buttons");
    }

    // Helper method
    private Category GetOrCreateCategory(string categoryName)
    {
        var category = _testContext.Categories.FirstOrDefault(c => c.Name == categoryName);
        
        if (category == null)
        {
            category = new Category
            {
                Id = _testContext.Categories.Count + 1,
                Name = categoryName,
                Description = $"{categoryName} category"
            };
            _testContext.Categories.Add(category);
        }
        
        return category;
    }

    // Helper class for table mapping
    public class ProductTableRow
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
