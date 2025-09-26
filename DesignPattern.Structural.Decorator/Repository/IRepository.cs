namespace DesignPattern.Structural.Decorator.Repository;

public interface IRepository<TEntity> where TEntity : class
{
    void Add(TEntity item);
    IEnumerable<TEntity> Get();
}