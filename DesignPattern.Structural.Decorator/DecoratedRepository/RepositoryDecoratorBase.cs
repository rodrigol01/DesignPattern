using DesignPattern.Structural.Decorator.Repository;

namespace DesignPattern.Structural.Decorator.DecoratedRepository;

public abstract class RepositoryDecoratorBase<TEntity>(IRepository<TEntity> repository)
    : IRepository<TEntity> where TEntity : class
{
    public virtual void Add(TEntity item) => repository.Add(item);

    public virtual IEnumerable<TEntity> Get() => repository.Get();
}