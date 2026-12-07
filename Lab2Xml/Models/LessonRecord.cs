using System.Text;

namespace Lab2Xml.Models;

public class LessonRecord
{
    public Dictionary<string, string> Attributes { get; } = new();
    public Dictionary<string, string> Children { get; } = new();

    public string Describe()
    {
        var sb = new StringBuilder();
        foreach (var a in Attributes)
            sb.Append(a.Key).Append(": ").Append(a.Value).Append("; ");
        foreach (var c in Children)
            sb.Append(c.Key).Append(": ").Append(c.Value).Append("; ");
        return sb.ToString().TrimEnd(' ', ';');
    }
}
