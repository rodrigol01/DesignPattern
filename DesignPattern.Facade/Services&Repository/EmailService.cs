namespace DesignPattern.Facade.Services_Repository;

public class EmailService
{
    public void SendWelcomeNotification(string email) =>
        Console.WriteLine($"[E-mail] Boas-vindas enviadas para {email}.");
}