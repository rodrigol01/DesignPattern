namespace DesignPattern.Facade.Services_Repository;

public class PerfilService
{
    public void CreateDefaultPerfil(string email) => Console.WriteLine($"[Perfil] Perfil padrão criado para {email}.");
}