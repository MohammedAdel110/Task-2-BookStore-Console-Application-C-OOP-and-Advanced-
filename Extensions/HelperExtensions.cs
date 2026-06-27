namespace BookStoreApp.Extensions;

public static class HelperExtensions
{
    public static string ToCurrencyString(this decimal amount)
    {
        return amount.ToString("C");
    }
    
    public static void PrintMenuHeader(this string header)
    {
        Console.WriteLine($"\n=== {header} ===");
    }
}
