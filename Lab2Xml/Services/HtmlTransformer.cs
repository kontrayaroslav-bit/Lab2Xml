using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using Lab2Xml.Models;

namespace Lab2Xml.Services;

public class HtmlTransformer
{
    /// <param name="xsl">потік з *.xsl</param>
    /// <param name="outputPath">куди записати *.html</param>
    public void Transform(IEnumerable<LessonRecord> records, string strategyName, Stream xsl, string outputPath)
    {
        var source = BuildXml(records, strategyName);

        var xslt = new XslCompiledTransform();
        using (var xslReader = XmlReader.Create(xsl))
            xslt.Load(xslReader);

        using var input = source.CreateReader();
        using var writer = XmlWriter.Create(outputPath, xslt.OutputSettings);
        xslt.Transform(input, writer);
    }

    public static XDocument BuildXml(IEnumerable<LessonRecord> records, string strategyName)
    {
        var root = new XElement("schedule",
            new XAttribute("generated", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")),
            new XAttribute("method", strategyName));

        foreach (var r in records)
        {
            var el = new XElement(XmlCatalog.MainNode);
            foreach (var a in r.Attributes) el.SetAttributeValue(a.Key, a.Value);
            foreach (var c in r.Children) el.Add(new XElement(c.Key, c.Value));
            root.Add(el);
        }
        return new XDocument(root);
    }
}
