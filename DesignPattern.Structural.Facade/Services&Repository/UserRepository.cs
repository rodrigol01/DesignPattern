namespace DesignPattern.Facade.Services_Repository;

public class UserRepository
{
    public void Save(string email) => Console.WriteLine($"[DB] Usuário {email} salvo no banco.");
}