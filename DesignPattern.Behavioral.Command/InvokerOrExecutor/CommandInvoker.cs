using DesignPatter.Behavioral.Command.Command;

namespace DesignPatter.Behavioral.Command.InvokerOrExecutor;

public class CommandInvoker
{
    private readonly Stack<ICommand> _history = new();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _history.Push(command);
    }

    public void UndoLastCommand()
    {
        if (_history.Count > 0)
        {
            var lastCommand = _history.Pop();
            Console.WriteLine("undoing last command, id: " + lastCommand.CommandId);
            lastCommand.Undo();
        }
        else
        {
            Console.WriteLine("Nothing to undo");
        }
    }
}