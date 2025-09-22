using DesignPattern.Builder.Objeto;

namespace DesignPattern.Builder.Builder;

public sealed class WordReportBuilder : IReportBuilder
{
    private readonly Report _report = new();
    
    public void BuildTitle(string title) => _report.Title = $"[WORD] Title: {title}";

    public void BuildContent(string content) => _report.Content = $"[WORD] Content: {content}";

    public void BuildFooter(string footer) => _report.Footer = $"[WORD] Footer: {footer}";

    public Report GetReport() => _report;
}