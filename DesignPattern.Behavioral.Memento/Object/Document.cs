using DesignPattern.Behavioral.Memento.Memento;

namespace DesignPattern.Behavioral.Memento.Object;

public class Document(string title, string content)
{
    public string Title { get; set; } = title;
    public string Content { get; set; } = content;
    public DateTime LastEdition { get; set; } = DateTime.Now;

    public void Edit(string newContent)
    {
        Content = newContent;
        LastEdition = DateTime.Now;
        Console.WriteLine($"Documento atualizado: {Content} (em {LastEdition:t})");
    }

    public void Restore(DocumentMemento documentMemento)
    {
        Title = documentMemento.Title;
        Content = documentMemento.Content;
        LastEdition = documentMemento.LastEdition;
        Console.WriteLine($"Documento restaurado para versão: {Content} (de {LastEdition:t})");
    }

    public DocumentMemento CreateMemento() => new(Title, Content, LastEdition);
}