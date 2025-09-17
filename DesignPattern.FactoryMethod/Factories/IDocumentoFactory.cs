namespace DesignPattern.FactoryMethod;

public interface IDocumentoFactory
{
    IDocumento Criar<T>() where T : class, IDocumento;
}