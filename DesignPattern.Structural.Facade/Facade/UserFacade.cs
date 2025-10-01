using DesignPattern.Facade.Services_Repository;

namespace DesignPattern.Facade.Facade;

public class UserFacade : IUserFacade
{
    private readonly LogService _log = new();
    private readonly ValidatorService _validator = new();
    private readonly UserRepository _repository = new();
    private readonly PerfilService _perfil = new();
    private readonly EmailService _emailService = new();
    
    public void RegisterUser(string email, string password)
    {
        _log.Log($"Iniciando cadastro de {email}");

        _validator.ValidateUser(email, password);
        _repository.Save(email);
        _perfil.CreateDefaultPerfil(email);
        _emailService.SendWelcomeNotification(email);

        _log.Log($"Cadastro finalizado para {email}");
    }
}