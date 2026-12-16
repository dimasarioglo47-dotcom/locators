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
            actual.UrlResult.Should().Be(expected.UrlResult);
            actual.TitleResult.Should().Be(expected.TitleResult);
        }
    }

}

public static class RemoteJobSearch
{
    public static void ValidateJobSearch(bool actual,bool expected)
    {
        actual.Should().Be(expected);
    }
}