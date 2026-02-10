using ApparelStore.Core.Entities;
using FluentAssertions;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace ApparelStore.BDD.Tests.StepDefinitions;

[Binding]
public class ShoppingCartStepDefinitions
{
    private readonly ScenarioContext _scenarioContext;
    private readonly TestContext _testContext;
    private User _currentUser = null!;
    private Cart _currentCart = null!;
    private string? _errorMessage;

    public ShoppingCartStepDefinitions(ScenarioContext scenarioContext, TestContext testContext)
    {
        _scenarioContext = scenarioContext;
        _testContext = testContext;
    }

    [Given(@"I am a registered user ""([^""]*)""")]
    public void GivenIAmARegisteredUser(string email)
    {
        _currentUser = new User
        {
            Id = _testContext.Users.Count + 1,
            Email = email,
            FirstName = "John",
            LastName = "Doe",
            PasswordHash = "hashedpassword"
        };
        
        _testContext.Users.Add(_currentUser);
        _scenarioContext["CurrentUser"] = _currentUser;
    }

    [Given(@"I am logged in")]
    public void GivenIAmLoggedIn()
    {
        _scenarioContext["IsLoggedIn"] = true;
        
        // Create a cart for the user if it doesn't exist
        _currentCart = new Cart
        {
            Id = _testContext.Carts.Count + 1,
            UserId = _currentUser.Id,
            Items = new List<CartItem>()
        };
        
        _testContext.Carts.Add(_currentCart);
    }

    [Given(@"the following products are available:")]
    public void GivenTheFollowingProductsAreAvailable(Table table)
    {
        var products = table.CreateSet<ProductAvailabilityTableRow>();
        
        foreach (var productRow in products)
        {
            var product = new Product
            {
                Id = productRow.ProductId,
                Name = productRow.Name,
                Description = $"Description for {productRow.Name}",
                Price = productRow.Price,
                StockQuantity = productRow.Stock,
                CategoryId = 1
            };
            
            _testContext.Products.Add(product);
        }
    }

    [Given(@"my shopping cart is empty")]
    public void GivenMyShoppingCartIsEmpty()
    {
        _currentCart.Items.Clear();
    }

    [Given(@"I have the following items in my cart:")]
    public void GivenIHaveTheFollowingItemsInMyCart(Table table)
    {
        var items = table.CreateSet<CartItemTableRow>();
        
        foreach (var itemRow in items)
        {
            var product = _testContext.Products.First(p => p.Name == itemRow.Product);
            
            var cartItem = new CartItem
            {
                Id = _currentCart.Items.Count + 1,
                CartId = _currentCart.Id,
                ProductId = product.Id,
                Product = product,
                Quantity = itemRow.Quantity
            };
            
            _currentCart.Items.Add(cartItem);
        }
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

    [Given(@"""([^""]*)"" has (.*) items in stock")]
    public void GivenHasItemsInStock(string productName, int stock)
    {
        var product = _testContext.Products.FirstOrDefault(p => p.Name == productName);
        if (product != null)
        {
            product.StockQuantity = stock;
        }
    }

    [When(@"I add (.*) ""([^""]*)"" to my cart")]
    public void WhenIAddToMyCart(int quantity, string productName)
    {
        try
        {
            var product = _testContext.Products.First(p => p.Name == productName);
            
            // Check stock
            if (product.StockQuantity == 0)
            {
                _errorMessage = "Product is out of stock";
                return;
            }
            
            if (quantity > product.StockQuantity)
            {
                _errorMessage = "Insufficient stock available";
                return;
            }
            
            // Check if item already exists in cart
            var existingItem = _currentCart.Items.FirstOrDefault(i => i.ProductId == product.Id);
            
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    Id = _currentCart.Items.Count + 1,
                    CartId = _currentCart.Id,
                    ProductId = product.Id,
                    Product = product,
                    Quantity = quantity
                };
                
                _currentCart.Items.Add(cartItem);
            }
            
            _errorMessage = null;
        }
        catch (Exception ex)
        {
            _errorMessage = ex.Message;
        }
    }

    [When(@"I attempt to add (.*) ""([^""]*)"" to my cart")]
    public void WhenIAttemptToAddToMyCart(int quantity, string productName)
    {
        // Same as WhenIAddToMyCart but we expect it might fail
        WhenIAddToMyCart(quantity, productName);
    }

    [When(@"I update ""([^""]*)"" quantity to (.*)")]
    public void WhenIUpdateQuantityTo(string productName, int newQuantity)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        var cartItem = _currentCart.Items.First(i => i.ProductId == product.Id);
        
        cartItem.Quantity = newQuantity;
    }

    [When(@"I remove ""([^""]*)"" from my cart")]
    public void WhenIRemoveFromMyCart(string productName)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        var cartItem = _currentCart.Items.First(i => i.ProductId == product.Id);
        
        _currentCart.Items.Remove(cartItem);
    }

    [When(@"I clear my cart")]
    public void WhenIClearMyCart()
    {
        _currentCart.Items.Clear();
    }

    [When(@"I log out")]
    public void WhenILogOut()
    {
        _scenarioContext["IsLoggedIn"] = false;
    }

    [When(@"I log in as ""([^""]*)""")]
    public void WhenILogInAs(string email)
    {
        _currentUser = _testContext.Users.First(u => u.Email == email);
        _currentCart = _testContext.Carts.First(c => c.UserId == _currentUser.Id);
        _scenarioContext["IsLoggedIn"] = true;
    }

    [Then(@"my cart should contain (.*) (?:item|unique items?)")]
    public void ThenMyCartShouldContainItems(int expectedCount)
    {
        _currentCart.Items.Count.Should().Be(expectedCount,
            because: "the cart should contain the expected number of items");
    }

    [Then(@"the cart total should be (.*)")]
    public void ThenTheCartTotalShouldBe(decimal expectedTotal)
    {
        var actualTotal = _currentCart.Items.Sum(i => i.Product.Price * i.Quantity);
        
        actualTotal.Should().Be(expectedTotal,
            because: "the cart total should match the sum of all item prices");
    }

    [Then(@"the quantity of ""([^""]*)"" should be (.*)")]
    public void ThenTheQuantityOfShouldBe(string productName, int expectedQuantity)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        var cartItem = _currentCart.Items.FirstOrDefault(i => i.ProductId == product.Id);
        
        if (expectedQuantity == 0)
        {
            cartItem.Should().BeNull(because: "the item should not be in the cart");
        }
        else
        {
            cartItem.Should().NotBeNull();
            cartItem!.Quantity.Should().Be(expectedQuantity);
        }
    }

    [Then(@"my cart should be empty")]
    public void ThenMyCartShouldBeEmpty()
    {
        _currentCart.Items.Should().BeEmpty(because: "the cart was cleared");
    }

    [Then(@"the cart should not contain ""([^""]*)""")]
    public void ThenTheCartShouldNotContain(string productName)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        
        _currentCart.Items.Should().NotContain(i => i.ProductId == product.Id,
            because: $"the product '{productName}' should not be in the cart");
    }

    [Then(@"the cart should contain ""([^""]*)"" with quantity (.*)")]
    public void ThenTheCartShouldContainWithQuantity(string productName, int quantity)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        var cartItem = _currentCart.Items.First(i => i.ProductId == product.Id);
        
        cartItem.Quantity.Should().Be(quantity);
    }

    [Then(@"I should see an error ""([^""]*)""")]
    public void ThenIShouldSeeAnError(string expectedError)
    {
        _errorMessage.Should().Be(expectedError,
            because: "the operation should have produced the expected error message");
    }

    // Helper classes for table mapping
    public class ProductAvailabilityTableRow
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class CartItemTableRow
    {
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
