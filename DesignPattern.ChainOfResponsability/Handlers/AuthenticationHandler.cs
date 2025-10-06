using DesignPattern.ChainOfResponsability.Objeto;

namespace DesignPattern.ChainOfResponsability.Handlers;

public sealed class AuthenticationHandler : HttpHandler
{
    public override void Handle(HttpRequest request)
    {
        if (string.IsNullOrEmpty(request.AuthToken))
        {
            Console.WriteLine("[401] - [Unauthorized]: No auth token provided");
            return;
        }

        Console.WriteLine("[200] - [OK]: Authenticated");
        Next?.Handle(request);
    }
}