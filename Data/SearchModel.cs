using System.Text.Json;
using selenium.Core;

namespace selenium.Data;

public class TestData
{
    public List<SearchModel> JobSearch { get; set; }
    public string FileName { get; set; }

    public int SliderCount { get; set; }

    public static TestData Load()
    {
        return JsonSerializer.Deserialize<TestData>(File.ReadAllText(Config.TestDataPath)) ??
               throw new InvalidOperationException();
    }
}

public class SearchModel
{
    public string ProgramLanguage { get; set; }
    public string Country { get; set; }
}