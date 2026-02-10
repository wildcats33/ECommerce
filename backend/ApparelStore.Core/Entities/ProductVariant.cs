namespace ApparelStore.Core.Entities;

public class ProductVariant
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Size { get; set; } = string.Empty; // XS, S, M, L, XL, XXL
    public string Color { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public string? ColorHex { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public Product Product { get; set; } = null!;
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
