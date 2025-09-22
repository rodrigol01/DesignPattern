using DesignPattern.FactoryMethod.Objetos;

namespace DesignPattern.FactoryMethod.Factories;

public interface IDocumentoFactory
{
    IDocumento Criar<T>() where T : class, IDocumento;
}