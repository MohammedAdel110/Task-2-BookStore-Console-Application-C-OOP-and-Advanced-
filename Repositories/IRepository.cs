using BookStoreApp.Domain;

namespace BookStoreApp.Repositories;

public interface IRepository<T> where T : EntityBase
{
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    void Remove(int id);
    IEnumerable<T> Find(Func<T, bool> predicate);
    
    Task SaveAsync(string filePath);
    Task LoadAsync(string filePath);
}
