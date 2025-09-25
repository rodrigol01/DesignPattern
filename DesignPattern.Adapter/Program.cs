// See https://aka.ms/new-console-template for more information

using DesignPattern.Adapter.Adaptee;
using DesignPattern.Adapter.Adapter;
using DesignPattern.Adapter.FakeService;

var logger = new LegacyLoggerAdapter(new LegacyLogger());

IPrintService printService = new PrintService(logger);
printService.Print("Fake document to print");
logger.LogWarning("End application!");