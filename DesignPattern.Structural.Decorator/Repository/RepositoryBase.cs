namespace DesignPattern.Structural.Decorator.Repository;

public abstract class RepositoryBase<TEntity> : IRepository<TEntity> where TEntity : class
{
    private readonly List<TEntity> _items = [];

    public void Add(TEntity item)
    {
        Console.WriteLine($"Adding... {item}");
        _items.Add(item);   
    }

    public IEnumerable<TEntity> Get()
    {
        Console.WriteLine($"Getting {_items.Count} items...");
        return _items;
    } 
}