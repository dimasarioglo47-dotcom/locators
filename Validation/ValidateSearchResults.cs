using NUnit.Framework;
using FluentAssertions;
using FluentAssertions.Execution;

namespace selenium.Validation;

public static class FileValidation
{
    public static void ValidateFileDownloaded(bool actual,bool expected)
    {
        actual.Should().Be(expected, "File is not downloaded");
    }
}

public static class SaveSlideValidation
{
    public static void ValidateResult(SaveSlide actual,SaveSlide expected)
    {
        using (new AssertionScope())
        {
            actual.Should().Be(expected.UrlResult);
            actual.Should().Be(expected.TitleResult);
        }
    }

}