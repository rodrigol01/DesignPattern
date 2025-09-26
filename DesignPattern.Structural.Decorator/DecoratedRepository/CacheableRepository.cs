using DesignPattern.Structural.Decorator.Repository;

namespace DesignPattern.Structural.Decorator.DecoratedRepository;

public class CacheableRepository<TEntity>(IRepository<TEntity> repository)
    : RepositoryDecoratorBase<TEntity>(repository) where TEntity : class
{
    public override void Add(TEntity item)
    {
        Console.WriteLine($"Caching... {item}");
        base.Add(item);
    }

    public override IEnumerable<TEntity> Get()
    {
        var itens = base.Get().ToList();
        Console.WriteLine($"Caching all items returned {itens.Count}...");
        return itens;
    }
}