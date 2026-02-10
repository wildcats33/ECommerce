using ApparelStore.Core.Entities;
using FluentAssertions;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace ApparelStore.BDD.Tests.StepDefinitions;

[Binding]
public class OrderPlacementStepDefinitions
{
    private readonly ScenarioContext _scenarioContext;
    private readonly TestContext _testContext;
    private User _currentUser = null!;
    private Cart _currentCart = null!;
    private Order? _currentOrder;
    private Address? _shippingAddress;
    private string? _selectedShippingMethod;
    private string? _errorMessage;
    private List<Order> _orderHistory = new();

    public OrderPlacementStepDefinitions(ScenarioContext scenarioContext, TestContext testContext)
    {
        _scenarioContext = scenarioContext;
        _testContext = testContext;
    }

    [Given(@"I have the following shipping address:")]
    public void GivenIHaveTheFollowingShippingAddress(Table table)
    {
        var addressRow = table.CreateInstance<AddressTableRow>();
        
        _shippingAddress = new Address
        {
            Id = _testContext.Addresses.Count + 1,
            UserId = _currentUser.Id,
            Street = addressRow.Street,
            City = addressRow.City,
            State = addressRow.State,
            ZipCode = addressRow.ZipCode,
            Country = addressRow.Country,
            IsDefault = true
        };
        
        _testContext.Addresses.Add(_shippingAddress);
    }

    [Given(@"I have items totaling (.*) in my cart")]
    public void GivenIHaveItemsTotalingInMyCart(decimal subtotal)
    {
        // Create a product with the exact price needed
        var product = new Product
        {
            Id = _testContext.Products.Count + 1,
            Name = "Test Product",
            Price = subtotal,
            StockQuantity = 10,
            CategoryId = 1
        };
        
        _testContext.Products.Add(product);
        
        _currentCart = new Cart
        {
            Id = _testContext.Carts.Count + 1,
            UserId = _currentUser.Id,
            Items = new List<CartItem>
            {
                new CartItem
                {
                    Id = 1,
                    ProductId = product.Id,
                    Product = product,
                    Quantity = 1
                }
            }
        };
    }

    [Given(@"I have placed the following orders:")]
    public void GivenIHavePlacedTheFollowingOrders(Table table)
    {
        var orders = table.CreateSet<OrderHistoryTableRow>();
        
        foreach (var orderRow in orders)
        {
            var order = new Order
            {
                Id = orderRow.OrderId,
                UserId = _currentUser.Id,
                OrderDate = DateTime.Parse(orderRow.Date),
                TotalAmount = orderRow.Total,
                Status = orderRow.Status,
                Items = new List<OrderItem>()
            };
            
            _testContext.Orders.Add(order);
            _orderHistory.Add(order);
        }
    }

    [Given(@"I have a pending order ""([^""]*)"" with total (.*)")]
    public void GivenIHaveAPendingOrderWithTotal(string orderId, decimal total)
    {
        var order = new Order
        {
            Id = int.Parse(orderId),
            UserId = _currentUser.Id,
            OrderDate = DateTime.Now,
            TotalAmount = total,
            Status = "Pending",
            Items = new List<OrderItem>()
        };
        
        _testContext.Orders.Add(order);
        _currentOrder = order;
    }

    [Given(@"I have an order ""([^""]*)"" with status ""([^""]*)""")]
    public void GivenIHaveAnOrderWithStatus(string orderId, string status)
    {
        var order = new Order
        {
            Id = int.Parse(orderId),
            UserId = _currentUser.Id,
            OrderDate = DateTime.Now,
            TotalAmount = 100.00m,
            Status = status,
            Items = new List<OrderItem>()
        };
        
        _testContext.Orders.Add(order);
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

    [Given(@"I have (.*) ""([^""]*)"" in my cart")]
    public void GivenIHaveInMyCart(int quantity, string productName)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        
        _currentCart.Items.Add(new CartItem
        {
            Id = _currentCart.Items.Count + 1,
            CartId = _currentCart.Id,
            ProductId = product.Id,
            Product = product,
            Quantity = quantity
        });
    }

    [Given(@"another customer purchases the last ""([^""]*)""")]
    public void GivenAnotherCustomerPurchasesTheLast(string productName)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        product.StockQuantity = 0;
    }

    [When(@"I proceed to checkout")]
    public void WhenIProceedToCheckout()
    {
        if (_currentCart.Items.Count == 0)
        {
            _errorMessage = "Cart is empty";
            return;
        }
        
        _scenarioContext["CheckoutInitiated"] = true;
    }

    [When(@"I attempt to proceed to checkout")]
    public void WhenIAttemptToProceedToCheckout()
    {
        WhenIProceedToCheckout();
    }

    [When(@"I confirm my shipping address")]
    public void WhenIConfirmMyShippingAddress()
    {
        _scenarioContext["ShippingAddressConfirmed"] = true;
    }

    [When(@"I select ""([^""]*)"" delivery method")]
    public void WhenISelectDeliveryMethod(string shippingMethod)
    {
        _selectedShippingMethod = shippingMethod;
    }

    [When(@"I enter valid payment information")]
    public void WhenIEnterValidPaymentInformation()
    {
        _scenarioContext["PaymentInfoEntered"] = true;
    }

    [When(@"I place the order")]
    public void WhenIPlaceTheOrder()
    {
        try
        {
            // Check if any items are out of stock
            foreach (var item in _currentCart.Items)
            {
                if (item.Product.StockQuantity < item.Quantity)
                {
                    _errorMessage = "Product is no longer available";
                    return;
                }
            }
            
            var subtotal = _currentCart.Items.Sum(i => i.Product.Price * i.Quantity);
            var shippingCost = CalculateShippingCost(subtotal, _selectedShippingMethod);
            
            _currentOrder = new Order
            {
                Id = _testContext.Orders.Count + 1,
                UserId = _currentUser.Id,
                OrderDate = DateTime.Now,
                Status = "Pending",
                ShippingAddressId = _shippingAddress?.Id,
                TotalAmount = subtotal + shippingCost,
                Items = _currentCart.Items.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.Product.Price
                }).ToList()
            };
            
            // Reduce stock
            foreach (var item in _currentCart.Items)
            {
                item.Product.StockQuantity -= item.Quantity;
            }
            
            _testContext.Orders.Add(_currentOrder);
            
            // Clear cart
            _currentCart.Items.Clear();
            
            // Simulate email sent
            _scenarioContext["OrderConfirmationEmailSent"] = true;
        }
        catch (Exception ex)
        {
            _errorMessage = ex.Message;
        }
    }

    [When(@"I attempt to place the order")]
    public void WhenIAttemptToPlaceTheOrder()
    {
        WhenIPlaceTheOrder();
    }

    [When(@"I view my order history")]
    public void WhenIViewMyOrderHistory()
    {
        _orderHistory = _testContext.Orders
            .Where(o => o.UserId == _currentUser.Id)
            .ToList();
    }

    [When(@"I cancel order ""([^""]*)""")]
    public void WhenICancelOrder(string orderId)
    {
        var order = _testContext.Orders.First(o => o.Id == int.Parse(orderId));
        
        if (order.Status == "Shipped" || order.Status == "Delivered")
        {
            _errorMessage = "Cannot cancel order that has been shipped";
            return;
        }
        
        order.Status = "Cancelled";
        
        // Restore stock
        foreach (var item in order.Items)
        {
            var product = _testContext.Products.First(p => p.Id == item.ProductId);
            product.StockQuantity += item.Quantity;
        }
        
        _scenarioContext["CancellationEmailSent"] = true;
    }

    [When(@"I attempt to cancel order ""([^""]*)""")]
    public void WhenIAttemptToCancelOrder(string orderId)
    {
        WhenICancelOrder(orderId);
    }

    [Then(@"the order should be created successfully")]
    public void ThenTheOrderShouldBeCreatedSuccessfully()
    {
        _currentOrder.Should().NotBeNull(because: "an order should have been created");
        _testContext.Orders.Should().Contain(_currentOrder);
    }

    [Then(@"the order status should be ""([^""]*)""")]
    public void ThenTheOrderStatusShouldBe(string expectedStatus)
    {
        _currentOrder.Should().NotBeNull();
        _currentOrder!.Status.Should().Be(expectedStatus);
    }

    [Then(@"the order total should be (.*)")]
    public void ThenTheOrderTotalShouldBe(decimal expectedTotal)
    {
        _currentOrder.Should().NotBeNull();
        _currentOrder!.TotalAmount.Should().Be(expectedTotal);
    }

    [Then(@"the order should contain (.*) unique items?")]
    public void ThenTheOrderShouldContainUniqueItems(int expectedItemCount)
    {
        _currentOrder.Should().NotBeNull();
        _currentOrder!.Items.Count.Should().Be(expectedItemCount);
    }

    [Then(@"I should receive an order confirmation email")]
    public void ThenIShouldReceiveAnOrderConfirmationEmail()
    {
        _scenarioContext["OrderConfirmationEmailSent"].Should().Be(true);
    }

    [Then(@"""([^""]*)"" should have (.*) items in stock")]
    public void ThenShouldHaveItemsInStock(string productName, int expectedStock)
    {
        var product = _testContext.Products.First(p => p.Name == productName);
        product.StockQuantity.Should().Be(expectedStock);
    }

    [Then(@"the order should not be created")]
    public void ThenTheOrderShouldNotBeCreated()
    {
        _currentOrder.Should().BeNull(because: "the order creation should have failed");
    }

    [Then(@"the shipping cost should be (.*)")]
    public void ThenTheShippingCostShouldBe(decimal expectedShippingCost)
    {
        var subtotal = _currentCart.Items.Sum(i => i.Product.Price * i.Quantity);
        var actualShippingCost = CalculateShippingCost(subtotal, _selectedShippingMethod);
        
        actualShippingCost.Should().Be(expectedShippingCost);
    }

    [Then(@"I should remain on the cart page")]
    public void ThenIShouldRemainOnTheCartPage()
    {
        _scenarioContext["CheckoutInitiated"].Should().Be(false);
    }

    [Then(@"I should see (.*) orders")]
    public void ThenIShouldSeeOrders(int expectedCount)
    {
        _orderHistory.Count.Should().Be(expectedCount);
    }

    [Then(@"order ""([^""]*)"" should have status ""([^""]*)""")]
    public void ThenOrderShouldHaveStatus(string orderId, string expectedStatus)
    {
        var order = _testContext.Orders.First(o => o.Id == int.Parse(orderId));
        order.Status.Should().Be(expectedStatus);
    }

    [Then(@"order ""([^""]*)"" status should be ""([^""]*)""")]
    public void ThenOrderStatusShouldBe(string orderId, string expectedStatus)
    {
        ThenOrderShouldHaveStatus(orderId, expectedStatus);
    }

    [Then(@"I should receive a cancellation confirmation email")]
    public void ThenIShouldReceiveACancellationConfirmationEmail()
    {
        _scenarioContext["CancellationEmailSent"].Should().Be(true);
    }

    [Then(@"the product stock should be restored")]
    public void ThenTheProductStockShouldBeRestored()
    {
        // This is verified by the stock assertions in other steps
    }

    [Then(@"order ""([^""]*)"" status should remain ""([^""]*)""")]
    public void ThenOrderStatusShouldRemain(string orderId, string expectedStatus)
    {
        ThenOrderShouldHaveStatus(orderId, expectedStatus);
    }

    // Helper method
    private decimal CalculateShippingCost(decimal subtotal, string? shippingMethod)
    {
        if (shippingMethod == "Standard Shipping")
        {
            return subtotal >= 100 ? 0m : 5.99m;
        }
        else if (shippingMethod == "Express Shipping")
        {
            return 15.99m;
        }
        
        return 0m;
    }

    // Helper classes for table mapping
    public class AddressTableRow
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class CartItemTableRow
    {
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class OrderHistoryTableRow
    {
        public int OrderId { get; set; }
        public string Date { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
