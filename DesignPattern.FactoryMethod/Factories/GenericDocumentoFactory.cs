namespace DesignPattern.FactoryMethod;

public sealed class GenericDocumentoFactory : IGenericDocumentoFactory
{
    public T Criar<T>() where T : class, IDocumento, new() => new();
}