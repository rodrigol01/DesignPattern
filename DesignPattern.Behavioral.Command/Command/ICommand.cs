namespace DesignPatter.Behavioral.Command.Command;

public interface ICommand
{
    int CommandId { get; }
    void Execute();
    void Undo();
}