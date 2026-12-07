namespace Lab2Xml.Models;

public record SearchCriteria(string? Attribute = null, string? Value = null, string? Keyword = null)
{
    public bool HasAttributeFilter =>
        !string.IsNullOrWhiteSpace(Attribute) && !string.IsNullOrEmpty(Value);

    public bool HasKeyword => !string.IsNullOrWhiteSpace(Keyword);

    public bool KeywordMatches(LessonRecord r)
    {
        if (!HasKeyword) return true;
        var kw = Keyword!.Trim();
        return r.Attributes.Values.Any(v => v.Contains(kw, StringComparison.OrdinalIgnoreCase))
            || r.Children.Values.Any(v => v.Contains(kw, StringComparison.OrdinalIgnoreCase));
    }
}
