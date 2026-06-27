namespace BookStoreApp.Domain;

public class OrderItem
{
    public int BookId { get; set; }
    public int Quantity { get; set; }
    public decimal PriceAtPurchase { get; set; }
}
