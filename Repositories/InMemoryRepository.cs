using System.Text.Json;
using BookStoreApp.Domain;

namespace BookStoreApp.Repositories;

public class InMemoryRepository<T> : IRepository<T> where T : EntityBase
{
    private readonly List<T> _items = new();
    private readonly object _lockObj = new();
    private int _nextId = 1;

    public void Add(T entity)
    {
        lock (_lockObj)
        {
            if (entity.Id == 0)
            {
                entity.Id = _nextId++;
            }
            else if (entity.Id >= _nextId)
            {
                _nextId = entity.Id + 1;
            }
            _items.Add(entity);
        }
    }

    public IEnumerable<T> Find(Func<T, bool> predicate)
    {
        lock (_lockObj)
        {
            return _items.Where(predicate).ToList();
        }
    }

    public IEnumerable<T> GetAll()
    {
        lock (_lockObj)
        {
            return _items.ToList();
        }
    }

    public T? GetById(int id)
    {
        lock (_lockObj)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }
    }

    public void Remove(int id)
    {
        lock (_lockObj)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                _items.Remove(item);
            }
        }
    }

    public async Task LoadAsync(string filePath)
    {
        if (!File.Exists(filePath)) return;
        
        try
        {
            using var stream = File.OpenRead(filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            if (items != null)
            {
                lock (_lockObj)
                {
                    _items.Clear();
                    _items.AddRange(items);
                    if (_items.Any())
                    {
                        _nextId = _items.Max(i => i.Id) + 1;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not load data from {filePath}. {ex.Message}");
        }
    }

    public async Task SaveAsync(string filePath)
    {
        List<T> copy;
        lock (_lockObj)
        {
            copy = _items.ToList();
        }

        try
        {
            await using var stream = File.Create(filePath);
            await JsonSerializer.SerializeAsync(stream, copy, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not save data to {filePath}. {ex.Message}");
        }
    }
}
