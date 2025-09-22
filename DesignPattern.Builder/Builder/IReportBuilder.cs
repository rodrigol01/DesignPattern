using DesignPattern.Builder.Objeto;

namespace DesignPattern.Builder.Builder;

public interface IReportBuilder
{
    void BuildTitle(string title);
    void BuildContent(string content);
    void BuildFooter(string footer);
    
    Report GetReport();
}