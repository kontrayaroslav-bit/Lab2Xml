using System.Text;
using System.Xml;
using Lab2Xml.Models;

namespace Lab2Xml.Services;

public class SaxSearchStrategy : IXmlSearchStrategy
{
    public string Name => "SAX (XmlReader)";

    public List<LessonRecord> Search(string xmlPath, SearchCriteria criteria)
    {
        var result = new List<LessonRecord>();
        var settings = new XmlReaderSettings { IgnoreWhitespace = true, IgnoreComments = true };

        using var reader = XmlReader.Create(xmlPath, settings);

        LessonRecord? current = null;
        int lessonDepth = -1;
        string? childName = null;
        var text = new StringBuilder();

        while (reader.Read())
        {
            switch (reader.NodeType)
            {
                case XmlNodeType.Element:
                    if (current == null && reader.Name == XmlCatalog.MainNode)
                    {
                        current = new LessonRecord();
                        lessonDepth = reader.Depth;
                        bool empty = reader.IsEmptyElement;
                        while (reader.MoveToNextAttribute())
                            current.Attributes[reader.Name] = reader.Value;
                        reader.MoveToElement();
                        if (empty) Finish(ref current, criteria, result);
                    }
                    else if (current != null && reader.Depth == lessonDepth + 1)
                    {
                        childName = reader.Name;
                        text.Clear();
                        if (reader.IsEmptyElement)
                        {
                            current.Children[childName] = "";
                            childName = null;
                        }
                    }
                    break;

                case XmlNodeType.Text:
                case XmlNodeType.CDATA:
                    if (current != null && childName != null)
                        text.Append(reader.Value);
                    break;

                case XmlNodeType.EndElement:
                    if (current != null && childName != null && reader.Depth == lessonDepth + 1)
                    {
                        current.Children[childName] = text.ToString();
                        childName = null;
                    }
                    else if (current != null && reader.Depth == lessonDepth)
                    {
                        Finish(ref current, criteria, result);
                    }
                    break;
            }
        }
        return result;
    }

    private static void Finish(ref LessonRecord? current, SearchCriteria c, List<LessonRecord> result)
    {
        var rec = current!;
        current = null;

        bool attrOk = !c.HasAttributeFilter
            || (rec.Attributes.TryGetValue(c.Attribute!, out var v) && v == c.Value);

        if (attrOk && c.KeywordMatches(rec))
            result.Add(rec);
    }
}
