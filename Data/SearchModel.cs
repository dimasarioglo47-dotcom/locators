using System.Text.Json;
using selenium.Core;

namespace selenium.Data;

public class TestData
{
    public required List<SearchModel> JobSearch { get; set; }
    public required string FileName { get; set; }

    public int SliderCount { get; set; }

    public static TestData Load()
    {
        return JsonSerializer.Deserialize<TestData>(File.ReadAllText(Config.TestDataPath)) ??
               throw new InvalidOperationException();
    }
}

public class SearchModel
{
    public required string ProgramLanguage { get; set; }
    public required string Country { get; set; }
}