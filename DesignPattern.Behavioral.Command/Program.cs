using DesignPatter.Behavioral.Command;
using DesignPatter.Behavioral.Command.Command;
using DesignPatter.Behavioral.Command.InvokerOrExecutor;
using DesignPatter.Behavioral.Command.Services;

var orderService = new OrderService();
var invoker = new CommandInvoker();

ICommand createOrder1 = new CreateOrderCommand(orderService, "Notebook");
invoker.ExecuteCommand(createOrder1);

createOrder1 = new UpdateOrderCommand(orderService, "Notebook", "Notebook Avell");
invoker.ExecuteCommand(createOrder1);

var createOrder2 = new CreateOrderCommand(orderService, "Smartphone");

invoker.ExecuteCommand(createOrder2);

invoker.UndoLastCommand();
invoker.UndoLastCommand();
invoker.UndoLastCommand();
invoker.UndoLastCommand();