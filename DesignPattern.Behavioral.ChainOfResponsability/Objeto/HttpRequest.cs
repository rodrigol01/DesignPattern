namespace DesignPattern.ChainOfResponsability.Objeto;

public class HttpRequest
{
    public string Path { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}