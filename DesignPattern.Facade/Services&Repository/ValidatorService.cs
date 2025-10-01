namespace DesignPattern.Facade.Services_Repository;

public class ValidatorService
{
    public void ValidateUser(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            throw new ArgumentException("E-mail inválido");

        if (password.Length < 6)
            throw new ArgumentException("Senha muito curta");
    }
}