namespace DesignPattern.AbstractFactory.Objetos;

public class NotificadorEmail : INotificacao
{
    public void Notificar(string mensagem) => Console.WriteLine("Enviando email: " + mensagem);
}