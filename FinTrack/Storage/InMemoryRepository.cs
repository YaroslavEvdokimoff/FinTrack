using System;
using System.Collections.Generic;

namespace FinTrack.Storage;

public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    T? GetById(Guid id);
    IReadOnlyList<T> GetAll();
    bool Remove(Guid id);
}

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));

        if (_items.Exists(x => x.Id == item.Id))
        {
            throw new ArgumentException($"Элемент с Id {item.Id} уже существует.", nameof(item));
        }

        _items.Add(item);
    }

    public T? GetById(Guid id) => _items.Find(x => x.Id == id);

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public bool Remove(Guid id)
    {
        T? item = GetById(id);
        return item != null && _items.Remove(item);
    }
}
