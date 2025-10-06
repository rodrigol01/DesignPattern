// Simulando uma pipeline de middlewares usando chain of responsability pattern

using DesignPattern.ChainOfResponsability.Handlers;
using DesignPattern.ChainOfResponsability.Objeto;

var auth = new AuthenticationHandler();
var log = new LoggingHandler();
var validation = new ValidationHandler();
var controller = new ControllerHandler();

auth.SetNext(log);
log.SetNext(validation);
validation.SetNext(controller);

// simulando request http válida
var request = new HttpRequest
{
    AuthToken = "token",
    Path = "/api/orders",
    Body = "{ \"id\": 1, \"value\": 100 }"
};

Console.WriteLine("---- Executando requisição válida ----");
auth.Handle(request);

// simulando requisição sem token
var badRequest = new HttpRequest
{
    Path = "/api/orders",
    AuthToken = "",
    Body = "{ \"id\": 2 }"
};

Console.WriteLine("\n---- Executando requisição inválida ----");
auth.Handle(badRequest);