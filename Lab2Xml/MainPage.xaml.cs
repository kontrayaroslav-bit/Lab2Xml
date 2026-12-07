using System.Text;
using Lab2Xml.Models;
using Lab2Xml.Services;

namespace Lab2Xml;

public partial class MainPage : ContentPage
{
    private readonly IXmlSearchStrategy[] _strategies =
    {
        new SaxSearchStrategy(),
        new DomSearchStrategy(),
        new LinqSearchStrategy()
    };

    private readonly XmlAnalyzer _analyzer;
    private readonly HtmlTransformer _transformer = new();

    private string? _xmlPath;
    private SortedDictionary<string, SortedSet<string>> _catalog = new();
    private List<LessonRecord> _lastResult = new();

    public MainPage()
    {
        InitializeComponent();

        _analyzer = new XmlAnalyzer(_strategies[0]);
        StrategyPicker.ItemsSource = _strategies.Select(s => s.Name).ToList();
        StrategyPicker.SelectedIndex = 0;
    }


    private async void OnOpenClicked(object? sender, EventArgs e)
    {
        var xmlType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".xml" } },
            { DevicePlatform.MacCatalyst, new[] { "xml" } },
            { DevicePlatform.Android, new[] { "text/xml", "application/xml" } },
            { DevicePlatform.iOS, new[] { "public.xml" } }
        });

        var file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Оберіть XML-файл",
            FileTypes = xmlType
        });

        if (file != null)
            await LoadFileAsync(file.FullPath);
    }

    private async void OnOpenSampleClicked(object? sender, EventArgs e)
    {
        string target = Path.Combine(FileSystem.CacheDirectory, "schedule.xml");
        using (var src = await FileSystem.OpenAppPackageFileAsync("schedule.xml"))
        using (var dst = File.Create(target))
            await src.CopyToAsync(dst);

        await LoadFileAsync(target);
    }

    private async Task LoadFileAsync(string path)
    {
        try
        {
            _catalog = XmlCatalog.ReadAttributeValues(path);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка", "Не вдалося прочитати XML-файл:\n" + ex.Message, "OK");
            return;
        }

        _xmlPath = path;
        FileLabel.Text = "Файл: " + path;
        AttributePicker.ItemsSource = _catalog.Keys.ToList();
        ValuePicker.ItemsSource = null;
        OutputEditor.Text = "";
        _lastResult.Clear();
        StatusLabel.Text = $"Файл завантажено. Знайдено атрибутів: {_catalog.Count}.";
    }

    private void OnAttributeChanged(object? sender, EventArgs e)
    {
        if (AttributePicker.SelectedItem is string name && _catalog.TryGetValue(name, out var values))
            ValuePicker.ItemsSource = values.ToList();
        else
            ValuePicker.ItemsSource = null;
    }


    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        if (_xmlPath == null)
        {
            await DisplayAlert("Увага", "Спочатку відкрийте XML-файл.", "OK");
            return;
        }

        var criteria = new SearchCriteria(
            AttributePicker.SelectedItem as string,
            ValuePicker.SelectedItem as string,
            KeywordEntry.Text);

        try
        {
            _analyzer.Strategy = _strategies[Math.Max(0, StrategyPicker.SelectedIndex)];
            _lastResult = _analyzer.Analyze(_xmlPath, criteria);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка", "Помилка при аналізі файлу:\n" + ex.Message, "OK");
            return;
        }

        var sb = new StringBuilder();
        int i = 1;
        foreach (var r in _lastResult)
            sb.AppendLine($"{i++}. {r.Describe()}").AppendLine();

        OutputEditor.Text = sb.ToString();
        StatusLabel.Text = $"Спосіб: {_analyzer.Strategy.Name}. Знайдено записів: {_lastResult.Count}.";
    }


    private async void OnTransformClicked(object? sender, EventArgs e)
    {
        if (_lastResult.Count == 0)
        {
            await DisplayAlert("Увага", "Спочатку виконайте пошук: перетворюється знайдений фрагмент.", "OK");
            return;
        }

        string output = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            $"schedule_{DateTime.Now:yyyyMMdd_HHmmss}.html");

        try
        {
            using var xsl = await FileSystem.OpenAppPackageFileAsync("schedule.xsl");
            _transformer.Transform(_lastResult, _analyzer.Strategy.Name, xsl, output);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка", "Не вдалося виконати перетворення:\n" + ex.Message, "OK");
            return;
        }

        StatusLabel.Text = "HTML збережено: " + output;
        try
        {
            await Launcher.Default.OpenAsync(new OpenFileRequest("Результат", new ReadOnlyFile(output)));
        }
        catch
        {
            await DisplayAlert("Готово", "HTML збережено у файл:\n" + output, "OK");
        }
    }


    private void OnClearClicked(object? sender, EventArgs e)
    {
        OutputEditor.Text = "";
        KeywordEntry.Text = "";
        AttributePicker.SelectedIndex = -1;
        ValuePicker.ItemsSource = null;
        ValuePicker.SelectedIndex = -1;
        _lastResult.Clear();
        StatusLabel.Text = "";
    }

    private async void OnExitClicked(object? sender, EventArgs e)
    {
        bool yes = await DisplayAlert("Підтвердження",
            "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні");
        if (yes)
            Application.Current?.Quit();
    }


    private async void OnHelpClicked(object? sender, EventArgs e)
    {
        await DisplayAlert("Допомога",
            "1. Відкрийте XML-файл (Файл > Відкрити XML) або приклад.\n" +
            "2. Оберіть спосіб аналізу: SAX, DOM або LINQ to XML.\n" +
            "3. За потреби оберіть атрибут і його значення зі списку та/або введіть ключове слово.\n" +
            "4. Натисніть «Шукати». Без умов буде показано всі записи.\n" +
            "5. «Перетворити в HTML» зберігає знайдене у файл HTML (через XSL) і відкриває його.\n" +
            "6. «Clear» очищає результат і параметри пошуку.",
            "OK");
    }

    private async void OnAboutClicked(object? sender, EventArgs e)
    {
        await DisplayAlert("Про програму",
            "Лабораторна робота №2: робота з XML-файлами.\n" +
            "Тема: «Розклад».\n" +
            "Аналіз: SAX, DOM, LINQ to XML (шаблон «Стратегія»). Перетворення в HTML: XSL.\n" +
            "Автор: Кондратенко Ярослав Андрійович, 2 курс, група К-26.",
            "OK");
    }
}
