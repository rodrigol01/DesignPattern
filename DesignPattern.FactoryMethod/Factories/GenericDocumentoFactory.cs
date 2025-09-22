using DesignPattern.FactoryMethod.Objetos;

namespace DesignPattern.FactoryMethod.Factories;

public sealed class GenericDocumentoFactory : IGenericDocumentoFactory
{
    public T Criar<T>() where T : class, IDocumento, new() => new();
}