using System.Xml.Linq;

namespace Lab2Xml.Services;

public static class XmlCatalog
{
    public const string MainNode = "lesson";

    public static SortedDictionary<string, SortedSet<string>> ReadAttributeValues(string xmlPath)
    {
        var result = new SortedDictionary<string, SortedSet<string>>(StringComparer.CurrentCulture);
        var doc = XDocument.Load(xmlPath);

        foreach (var lesson in doc.Descendants(MainNode))
            foreach (var attr in lesson.Attributes())
            {
                var name = attr.Name.LocalName;
                if (!result.TryGetValue(name, out var set))
                    result[name] = set = new SortedSet<string>(StringComparer.CurrentCulture);
                set.Add(attr.Value);
            }
        return result;
    }
}
