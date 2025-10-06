using DesignPattern.ChainOfResponsability.Objeto;

namespace DesignPattern.ChainOfResponsability.Handlers;

public interface IHttpHandler
{
    void SetNext(IHttpHandler next);
    void Handle(HttpRequest request);
}