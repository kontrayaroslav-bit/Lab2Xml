using System.Xml;
using Lab2Xml.Models;

namespace Lab2Xml.Services;
>
public class DomSearchStrategy : IXmlSearchStrategy
{
    public string Name => "DOM (XmlDocument + XPath)";

    public List<LessonRecord> Search(string xmlPath, SearchCriteria criteria)
    {
        var doc = new XmlDocument();
        doc.Load(xmlPath);

        string xpath = BuildXPath(criteria);
        var nodes = doc.SelectNodes(xpath);

        var result = new List<LessonRecord>();
        if (nodes == null) return result;

        foreach (XmlElement el in nodes)
        {
            var rec = new LessonRecord();
            foreach (XmlAttribute a in el.Attributes)
                rec.Attributes[a.Name] = a.Value;
            foreach (XmlNode ch in el.ChildNodes)
                if (ch is XmlElement ce)
                    rec.Children[ce.Name] = ce.InnerText;

            if (criteria.KeywordMatches(rec))
                result.Add(rec);
        }
        return result;
    }

    public static string BuildXPath(SearchCriteria c)
    {
        string xpath = $"//{XmlCatalog.MainNode}";
        if (c.HasAttributeFilter)
            xpath += $"[@{c.Attribute}={Literal(c.Value!)}]";
        return xpath;
    }

    private static string Literal(string s)
    {
        if (!s.Contains('\'')) return $"'{s}'";
        if (!s.Contains('"')) return $"\"{s}\"";
        var parts = s.Split('\'').Select(p => $"'{p}'");
        return "concat(" + string.Join(", \"'\", ", parts) + ")";
    }
}
