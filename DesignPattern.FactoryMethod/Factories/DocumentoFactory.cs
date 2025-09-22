using DesignPattern.FactoryMethod.Objetos;

namespace DesignPattern.FactoryMethod.Factories;

public sealed class DocumentoFactory : IDocumentoFactory
{
    private readonly Dictionary<Type, Func<IDocumento>> _documentos = new()
    {
        { typeof(PdfDocumento), () => new PdfDocumento() },
        { typeof(WordDocumento), () => new WordDocumento() }
    };

    public IDocumento Criar<T>() where T : class, IDocumento
    {
        if(!_documentos.TryGetValue(typeof(T), out var documento))
            throw new InvalidOperationException(
                "É necessário registrar a instancia do documento para gerá-lo a partir da factory");

        return documento.Invoke();
    }
}