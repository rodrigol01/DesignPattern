using System.Text;

namespace DesignPattern.Builder.Objeto;

public class Report
{
    public string? Title { get; set; }
    public string? Content { get; set; }
    public string? Footer { get; set; }

    public override string ToString()
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrEmpty(Title))
            sb.AppendLine($"=== {Title} ===");

        if (!string.IsNullOrEmpty(Content))
            sb.AppendLine(Content);

        if (!string.IsNullOrEmpty(Footer))
            sb.AppendLine($"--- {Footer} ---");

        return sb.ToString();
    }
}