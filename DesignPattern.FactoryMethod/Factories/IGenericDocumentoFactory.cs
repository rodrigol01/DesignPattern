namespace DesignPattern.FactoryMethod;

public interface IGenericDocumentoFactory
{
    T Criar<T>() where T : class, IDocumento, new();
}