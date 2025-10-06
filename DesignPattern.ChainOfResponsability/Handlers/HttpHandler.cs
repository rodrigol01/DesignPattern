using DesignPattern.ChainOfResponsability.Objeto;

namespace DesignPattern.ChainOfResponsability.Handlers;

public abstract class HttpHandler : IHttpHandler
{
    protected IHttpHandler? Next;
    public void SetNext(IHttpHandler next) => Next = next;
    public abstract void Handle(HttpRequest request);
}