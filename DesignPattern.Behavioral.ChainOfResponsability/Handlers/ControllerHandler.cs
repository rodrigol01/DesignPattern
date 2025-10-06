using DesignPattern.ChainOfResponsability.Objeto;

namespace DesignPattern.ChainOfResponsability.Handlers;

public sealed class ControllerHandler : HttpHandler
{
    public override void Handle(HttpRequest request) =>
        Console.WriteLine($"🎯 Executando ação do Controller para {request.Path}");
}