using DesignPattern.ChainOfResponsability.Objeto;

namespace DesignPattern.ChainOfResponsability.Handlers;

public sealed class ValidationHandler : HttpHandler
{
    public override void Handle(HttpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Body))
        {
            Console.WriteLine("[400] - [Bad Request]: Invalid body");
            return;
        }

        Console.WriteLine("[200] - [OK]: Valid payload");
        Next?.Handle(request);
    }
}