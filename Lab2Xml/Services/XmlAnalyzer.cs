using Lab2Xml.Models;

namespace Lab2Xml.Services;

public class XmlAnalyzer
{
    public IXmlSearchStrategy Strategy { get; set; }

    public XmlAnalyzer(IXmlSearchStrategy strategy) => Strategy = strategy;

    public List<LessonRecord> Analyze(string xmlPath, SearchCriteria criteria)
        => Strategy.Search(xmlPath, criteria);
}
