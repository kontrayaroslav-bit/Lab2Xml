using System.Xml.Linq;
using Lab2Xml.Models;

namespace Lab2Xml.Services;

public class LinqSearchStrategy : IXmlSearchStrategy
{
    public string Name => "LINQ to XML";

    public List<LessonRecord> Search(string xmlPath, SearchCriteria criteria)
    {
        var doc = XDocument.Load(xmlPath);

        IEnumerable<XElement> query = doc.Descendants(XmlCatalog.MainNode);

        if (criteria.HasAttributeFilter)
            query = query.Where(e => (string?)e.Attribute(criteria.Attribute!) == criteria.Value);

        var records = query.Select(e =>
        {
            var rec = new LessonRecord();
            foreach (var a in e.Attributes())
                rec.Attributes[a.Name.LocalName] = a.Value;
            foreach (var ch in e.Elements())
                rec.Children[ch.Name.LocalName] = ch.Value;
            return rec;
        });

        if (criteria.HasKeyword)
            records = records.Where(criteria.KeywordMatches);

        return records.ToList();
    }
}
