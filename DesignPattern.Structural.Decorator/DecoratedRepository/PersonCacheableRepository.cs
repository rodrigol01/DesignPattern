using DesignPattern.Structural.Decorator.Objects;
using DesignPattern.Structural.Decorator.Repository;

namespace DesignPattern.Structural.Decorator.DecoratedRepository;

public class PersonCacheableRepository() : CacheableRepository<Person>(new PersonRepository())
{
}