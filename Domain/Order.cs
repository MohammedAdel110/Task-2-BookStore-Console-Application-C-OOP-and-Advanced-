namespace BookStoreApp.Domain;

public class Order : EntityBase
{
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public List<OrderItem> Items { get; set; } = new();
    
    public decimal TotalAmount => Items.Sum(i => i.Quantity * i.PriceAtPurchase);
}
