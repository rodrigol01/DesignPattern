using DesignPattern.Builder.Objeto;

namespace DesignPattern.Builder.Builder;

public sealed class PdfReportBuilder : IReportBuilder
{
    private readonly Report _report = new();
    
    public void BuildTitle(string title) => _report.Title = $"[PDF] Title: {title}";

    public void BuildContent(string content) => _report.Content = $"[PDF] Content: {content}";

    public void BuildFooter(string footer) => _report.Footer = $"[PDF] Footer: {footer}";

    public Report GetReport() => _report;
}