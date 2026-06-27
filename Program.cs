using BookStoreApp.Domain;
using BookStoreApp.Repositories;
using BookStoreApp.Services;
using BookStoreApp.Extensions;

var bookRepo = new InMemoryRepository<Book>();
var custRepo = new InMemoryRepository<Customer>();
var orderRepo = new InMemoryRepository<Order>();

// Async file operations to load data
await bookRepo.LoadAsync("books.json");
await custRepo.LoadAsync("customers.json");
await orderRepo.LoadAsync("orders.json");

var bookService = new BookService(bookRepo);
var customerService = new CustomerService(custRepo);
var orderService = new OrderService(orderRepo, bookRepo, custRepo);

bool running = true;

while (running)
{
    Console.Clear();
    "BookStore Management System".PrintMenuHeader();
    Console.WriteLine("1. Add a Book");
    Console.WriteLine("2. Remove a Book");
    Console.WriteLine("3. Search & List Books");
    Console.WriteLine("4. Register a Customer");
    Console.WriteLine("5. Record a Purchase");
    Console.WriteLine("6. View Statistics");
    Console.WriteLine("7. Apply 10% Discount to All Books (Custom Rule)");
    Console.WriteLine("8. Exit");
    
    Console.Write("\nSelect an option: ");
    var input = Console.ReadLine();
    
    try 
    {
        switch (input)
        {
            case "1": AddBook(bookService); break;
            case "2": RemoveBook(bookService); break;
            case "3": SearchBooks(bookService); break;
            case "4": RegisterCustomer(customerService); break;
            case "5": RecordPurchase(orderService, bookService, customerService); break;
            case "6": ViewStats(orderService); break;
            case "7": ApplyDiscount(bookService); break;
            case "8": running = false; break;
            default:
                Console.WriteLine("Invalid option. Press any key to try again.");
                Console.ReadKey();
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[ERROR] An unexpected error occurred: {ex.Message}");
        Console.WriteLine("Press any key to continue.");
        Console.ReadKey();
    }
}

// Async file operations to save data before exiting
await bookRepo.SaveAsync("books.json");
await custRepo.SaveAsync("customers.json");
await orderRepo.SaveAsync("orders.json");

Console.WriteLine("Data saved. Exiting...");

// Helper methods

void AddBook(BookService svc)
{
    "Add a Book".PrintMenuHeader();
    Console.WriteLine("Select format: 1. Paperback  2. E-Book  3. Audiobook");
    var format = Console.ReadLine();
    
    Console.Write("Title: ");
    string title = Console.ReadLine() ?? "Unknown";
    if (string.IsNullOrWhiteSpace(title)) { Console.WriteLine("Invalid Title."); Console.ReadKey(); return; }

    Console.Write("Author: ");
    string author = Console.ReadLine() ?? "Unknown";

    Console.Write("Category: ");
    string category = Console.ReadLine() ?? "Unknown";

    Book book = format switch
    {
        "1" => new PaperbackBook() { Title = title, Author = author, Category = category },
        "2" => new EBook() { Title = title, Author = author, Category = category },
        "3" => new AudioBook() { Title = title, Author = author, Category = category },
        _ => throw new ArgumentException("Invalid format selected.")
    };

    Console.Write("Price: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
    {
        Console.WriteLine("Invalid price. Must be a positive number.");
        Console.ReadKey();
        return;
    }
    book.Price = price;

    Console.Write("Stock: ");
    if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
    {
        Console.WriteLine("Invalid stock. Must be zero or a positive number.");
        Console.ReadKey();
        return;
    }
    book.Stock = stock;

    svc.AddBook(book);
    Console.WriteLine("Book added successfully! Press any key to continue.");
    Console.ReadKey();
}

void RemoveBook(BookService svc)
{
    "Remove a Book".PrintMenuHeader();
    Console.Write("Enter Book ID to remove: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        svc.RemoveBook(id);
        Console.WriteLine("Action completed. Press any key to continue.");
    }
    else
    {
        Console.WriteLine("Invalid ID.");
    }
    Console.ReadKey();
}

void SearchBooks(BookService svc)
{
    "Search & Filter Books".PrintMenuHeader();
    Console.WriteLine("1. List All");
    Console.WriteLine("2. Search by Keyword");
    Console.WriteLine("3. Advanced Filter");
    var choice = Console.ReadLine();
    
    IEnumerable<Book> results = new List<Book>();

    if (choice == "1")
    {
        results = svc.GetAllBooks();
    }
    else if (choice == "2")
    {
        Console.Write("Enter keyword: ");
        results = svc.SearchBooks(Console.ReadLine() ?? "");
    }
    else if (choice == "3")
    {
        Console.Write("Category (leave empty to skip): ");
        var cat = Console.ReadLine();
        Console.Write("Author (leave empty to skip): ");
        var auth = Console.ReadLine();
        Console.Write("Min Price (leave empty to skip): ");
        decimal? minPrice = decimal.TryParse(Console.ReadLine(), out decimal minP) ? minP : null;
        Console.Write("Max Price (leave empty to skip): ");
        decimal? maxPrice = decimal.TryParse(Console.ReadLine(), out decimal maxP) ? maxP : null;
        
        results = svc.FilterBooks(cat, auth, minPrice, maxPrice);
    }

    Console.WriteLine("\nResults:");
    foreach (var b in results)
    {
        Console.WriteLine($"[{b.Id}] {b.Title} by {b.Author} | {b.Category} | {b.FormatName} | {b.Price.ToCurrencyString()} | Stock: {b.Stock}");
    }
    Console.WriteLine("\nPress any key to continue.");
    Console.ReadKey();
}

void RegisterCustomer(CustomerService svc)
{
    "Register Customer".PrintMenuHeader();
    Console.Write("Name: ");
    var name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name)) { Console.WriteLine("Invalid Name."); Console.ReadKey(); return; }

    Console.Write("Email: ");
    var email = Console.ReadLine();

    svc.AddCustomer(new Customer { Name = name, Email = email ?? "" });
    Console.WriteLine("Customer registered! Press any key to continue.");
    Console.ReadKey();
}

void RecordPurchase(OrderService orderSvc, BookService bookSvc, CustomerService custSvc)
{
    "Record a Purchase".PrintMenuHeader();
    
    Console.Write("Customer ID: ");
    if (!int.TryParse(Console.ReadLine(), out int custId))
    {
        Console.WriteLine("Invalid Customer ID."); Console.ReadKey(); return;
    }
    
    var dict = new Dictionary<int, int>();
    while (true)
    {
        Console.Write("Enter Book ID (or 0 to finish): ");
        if (!int.TryParse(Console.ReadLine(), out int bookId)) continue;
        if (bookId == 0) break;
        
        Console.Write("Enter Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
        {
            Console.WriteLine("Invalid quantity."); continue;
        }
        
        if (dict.ContainsKey(bookId)) dict[bookId] += qty;
        else dict[bookId] = qty;
    }

    if (dict.Count == 0)
    {
        Console.WriteLine("No items to purchase.");
        Console.ReadKey();
        return;
    }

    try
    {
        var order = orderSvc.CreateOrder(custId, dict);
        Console.WriteLine($"Order successful! Total: {order.TotalAmount.ToCurrencyString()}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Purchase failed: {ex.Message}");
    }
    Console.ReadKey();
}

void ViewStats(OrderService svc)
{
    "Statistics".PrintMenuHeader();
    Console.WriteLine($"Total Revenue: {svc.GetTotalRevenue().ToCurrencyString()}");
    
    var topCustomer = svc.GetTopCustomer();
    if (topCustomer != null) Console.WriteLine($"Top Customer: {topCustomer.Name}");
    
    var topBook = svc.GetBestSellingBook();
    if (topBook != null) Console.WriteLine($"Best Selling Book: {topBook.Title}");
    
    Console.WriteLine("\nPress any key to continue.");
    Console.ReadKey();
}

void ApplyDiscount(BookService svc)
{
    // Applies custom rule logic required by assignment
    svc.ApplyCustomRule(book => {
        book.Price *= 0.9m; // 10% discount
    });
    Console.WriteLine("10% discount applied to all books! Press any key to continue.");
    Console.ReadKey();
}
