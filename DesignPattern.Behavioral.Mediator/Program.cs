using DesignPattern.Behavioral.Mediator.Colleagues;
using DesignPattern.Behavioral.Mediator.Mediator;

var mediator = new ErpMediator();

var financial = new FinancialModule(mediator); 
var inventory = new InventoryModule(mediator); 

//registrando os colegas
mediator.RegisterModule(financial);
mediator.RegisterModule(inventory);

//simulando uma reserva de pedido

inventory.ReserveItem("prod123");

//simulando o pagamento do pedido

financial.RegisterPayment("prod123");