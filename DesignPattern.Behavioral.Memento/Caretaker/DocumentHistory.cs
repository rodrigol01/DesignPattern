using DesignPattern.Behavioral.Memento.Memento;
using DesignPattern.Behavioral.Memento.Object;

namespace DesignPattern.Behavioral.Memento.Caretaker;

public class DocumentHistory
{
    private readonly Stack<DocumentMemento> _history = new();

    public void SaveVersion(Document document)
    {
        _history.Push(document.CreateMemento());
        Console.WriteLine("Versão salva no histórico.");
    }

    public void RestoreVersion(Document document)
    {
        if (_history.Count > 0)
        {
            var previousMemento = _history.Pop();
            document.Restore(previousMemento);
        }
        else
            Console.WriteLine("Nenhuma versão anterior disponível.");
    }
}