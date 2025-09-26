using DesignPattern.Adapter.Adaptee;

namespace DesignPattern.Adapter.FakeService;

public class PrintService(ILogger logger) : IPrintService
{
    public void Print(string message)
    {
        logger.LogInformation("Start printing process...");
        Thread.Sleep(2000);
        logger.LogInformation("End printing process...");
    }
}