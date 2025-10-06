using DesignPattern.ChainOfResponsability.Objeto;

namespace DesignPattern.ChainOfResponsability.Handlers;

public sealed class LoggingHandler : HttpHandler
{
    public override void Handle(HttpRequest request)
    {
        Console.WriteLine("[Log] - Request received: {0}", request.Path);
        Next?.Handle(request);
    }
}