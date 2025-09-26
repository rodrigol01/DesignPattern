namespace DesignPattern.AbstractFactory.Objetos;

public class NotificadorSms : INotificacao
{
    public void Notificar(string mensagem) => Console.WriteLine("Enviando sms: " + mensagem);
}