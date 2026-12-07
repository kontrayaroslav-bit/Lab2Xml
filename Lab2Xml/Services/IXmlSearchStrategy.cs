using Lab2Xml.Models;

namespace Lab2Xml.Services;

public interface IXmlSearchStrategy
{
    string Name { get; }
    List<LessonRecord> Search(string xmlPath, SearchCriteria criteria);
}
