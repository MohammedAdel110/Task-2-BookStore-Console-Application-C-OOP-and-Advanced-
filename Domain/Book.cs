using System.Text.Json.Serialization;

namespace BookStoreApp.Domain;

[JsonDerivedType(typeof(PaperbackBook), typeDiscriminator: "Paperback")]
[JsonDerivedType(typeof(EBook), typeDiscriminator: "EBook")]
[JsonDerivedType(typeof(AudioBook), typeDiscriminator: "Audiobook")]
public abstract class Book : EntityBase
{
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string Category { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    
    public abstract string FormatName { get; }
    
    public event EventHandler<Book>? OutOfStockReached;
    
    public void DecreaseStock(int quantity)
    {
        if (Stock >= quantity)
        {
            Stock -= quantity;
            if (Stock == 0)
            {
                OutOfStockReached?.Invoke(this, this);
            }
        }
        else
        {
            throw new InvalidOperationException($"Not enough stock for '{Title}'. Available: {Stock}, Requested: {quantity}");
        }
    }
}
