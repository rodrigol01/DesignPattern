namespace DesignPattern.Facade.Services_Repository;

public class LogService
{
    public void Log(string mensagem) => Console.WriteLine($"[Log] {mensagem}");
}