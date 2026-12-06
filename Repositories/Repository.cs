namespace VetClinic.Repositories;

public class Repository<T> where T : class
{
    private readonly List<T> _storage = new();
    private readonly Func<T, int> _idSelector;

    public Repository(Func<T, int> idSelector)
    {
        _idSelector = idSelector;
    }

    public void Add(T entity) => _storage.Add(entity);

    public void Remove(int id)
    {
        var entity = FindById(id);
        if (entity != null) _storage.Remove(entity);
    }

    public T? FindById(int id) => _storage.FirstOrDefault(e => _idSelector(e) == id);

    public List<T> FindAll() => new(_storage);

    public void Update(T entity)
    {
        int id = _idSelector(entity);
        int index = _storage.FindIndex(e => _idSelector(e) == id);
        if (index != -1) _storage[index] = entity;
    }
}
