using DesignPattern.Adapter.Adaptee;

namespace DesignPattern.Adapter.Adapter;

public class LegacyLoggerAdapter(LegacyLogger legacyLogger) : ILogger
{

    public void LogInformation(string message) => legacyLogger.LogInformation($"[v2] {message}]");

    public void LogWarning(string message) => legacyLogger.LogWarning($"[v2] {message}");

    public void LogError(string message) => legacyLogger.LogError($"[v2] {message}");
}