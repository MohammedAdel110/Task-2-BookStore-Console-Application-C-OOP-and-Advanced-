using BookStoreApp.Domain;
using BookStoreApp.Repositories;

namespace BookStoreApp.Services;

public class BookService
{
    private readonly IRepository<Book> _bookRepo;

    public BookService(IRepository<Book> bookRepo)
    {
        _bookRepo = bookRepo;
    }

    public void AddBook(Book book) => _bookRepo.Add(book);
    
    public void RemoveBook(int id) => _bookRepo.Remove(id);
    
    public IEnumerable<Book> GetAllBooks() => _bookRepo.GetAll();
    
    public IEnumerable<Book> SearchBooks(string keyword)
    {
        return _bookRepo.Find(b => b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) || 
                                   b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }
    
    public IEnumerable<Book> FilterBooks(string? category, string? author, decimal? minPrice, decimal? maxPrice)
    {
        return _bookRepo.Find(b => 
            (string.IsNullOrEmpty(category) || b.Category.Equals(category, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(author) || b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)) &&
            (!minPrice.HasValue || b.Price >= minPrice.Value) &&
            (!maxPrice.HasValue || b.Price <= maxPrice.Value)
        );
    }
    
    public void ApplyCustomRule(Action<Book> rule)
    {
        foreach (var book in _bookRepo.GetAll())
        {
            rule(book);
        }
    }
}
