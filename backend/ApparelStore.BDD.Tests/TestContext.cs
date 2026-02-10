using ApparelStore.Core.Entities;

namespace ApparelStore.BDD.Tests;

/// <summary>
/// Shared test context that maintains state across step definitions within a scenario.
/// This is injected into step definition classes via dependency injection.
/// </summary>
public class TestContext
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<User> Users { get; set; } = new();
    public List<Cart> Carts { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
    public List<Address> Addresses { get; set; } = new();
    
    /// <summary>
    /// Resets all test data - called before each scenario
    /// </summary>
    public void Reset()
    {
        Products.Clear();
        Categories.Clear();
        Users.Clear();
        Carts.Clear();
        Orders.Clear();
        Addresses.Clear();
    }
}
