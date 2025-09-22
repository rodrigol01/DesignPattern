using DesignPattern.FactoryMethod.Objetos;

namespace DesignPattern.FactoryMethod.Factories;

public interface IGenericDocumentoFactory
{
    T Criar<T>() where T : class, IDocumento, new();
}