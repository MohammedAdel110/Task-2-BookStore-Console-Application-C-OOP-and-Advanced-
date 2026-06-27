using BookStoreApp.Domain;
using BookStoreApp.Repositories;

namespace BookStoreApp.Services;

public class OrderService
{
    private readonly IRepository<Order> _orderRepo;
    private readonly IRepository<Book> _bookRepo;
    private readonly IRepository<Customer> _customerRepo;
    private readonly object _orderLock = new();

    public OrderService(IRepository<Order> orderRepo, IRepository<Book> bookRepo, IRepository<Customer> customerRepo)
    {
        _orderRepo = orderRepo;
        _bookRepo = bookRepo;
        _customerRepo = customerRepo;
    }

    public Order CreateOrder(int customerId, Dictionary<int, int> bookQuantities)
    {
        // Thread safety for concurrent purchases
        lock (_orderLock)
        {
            var customer = _customerRepo.GetById(customerId) 
                ?? throw new ArgumentException("Customer not found.");

            var order = new Order { CustomerId = customerId };

            foreach (var kvp in bookQuantities)
            {
                var bookId = kvp.Key;
                var quantity = kvp.Value;

                var book = _bookRepo.GetById(bookId) 
                    ?? throw new ArgumentException($"Book with ID {bookId} not found.");

                // Subscribe to out of stock event
                EventHandler<Book> handler = (sender, b) => 
                {
                    Console.WriteLine($"\n*** ALERT: The book '{b.Title}' is now out of stock! ***\n");
                };
                book.OutOfStockReached += handler;

                try
                {
                    book.DecreaseStock(quantity);
                    order.Items.Add(new OrderItem
                    {
                        BookId = book.Id,
                        Quantity = quantity,
                        PriceAtPurchase = book.Price
                    });
                }
                finally
                {
                    book.OutOfStockReached -= handler;
                }
            }

            _orderRepo.Add(order);
            return order;
        }
    }
    
    public decimal GetTotalRevenue()
    {
        return _orderRepo.GetAll().Sum(o => o.TotalAmount);
    }
    
    public Customer? GetTopCustomer()
    {
        var topCustId = _orderRepo.GetAll()
            .GroupBy(o => o.CustomerId)
            .Select(g => new { CustomerId = g.Key, TotalSpent = g.Sum(o => o.TotalAmount) })
            .OrderByDescending(x => x.TotalSpent)
            .FirstOrDefault()?.CustomerId;
            
        return topCustId.HasValue ? _customerRepo.GetById(topCustId.Value) : null;
    }
    
    public Book? GetBestSellingBook()
    {
        var topBookId = _orderRepo.GetAll()
            .SelectMany(o => o.Items)
            .GroupBy(i => i.BookId)
            .Select(g => new { BookId = g.Key, TotalSold = g.Sum(i => i.Quantity) })
            .OrderByDescending(x => x.TotalSold)
            .FirstOrDefault()?.BookId;
            
        return topBookId.HasValue ? _bookRepo.GetById(topBookId.Value) : null;
    }
}
