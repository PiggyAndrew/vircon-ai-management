using FluentAssertions;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Tests;

public class DocTypeClassifierTests
{
    [Theory]
    [InlineData("a.pdf", DocType.规范)]
    [InlineData("a.doc", DocType.规范)]
    [InlineData("a.docx", DocType.规范)]
    [InlineData("a.dwg", DocType.其他)]
    [InlineData("a.xlsx", DocType.其他)]
    [InlineData("a.jpg", DocType.其他)]
    [InlineData("a.png", DocType.其他)]
    public void Classify_按扩展名推断(string fileName, DocType expected)
    {
        DocTypeClassifier.Classify(fileName).Should().Be(expected);
    }

    [Fact]
    public void Classify_显式docType_应优先于扩展名()
    {
        DocTypeClassifier.Classify("a.pdf", "建筑图").Should().Be(DocType.建筑图);
    }

    [Theory]
    [InlineData("a.pdf", true)]
    [InlineData("a.dwg", true)]
    [InlineData("a.DWG", true)]
    [InlineData("a.exe", false)]
    [InlineData("a.txt", false)]
    public void IsAllowed_白名单校验(string fileName, bool expected)
    {
        DocTypeClassifier.IsAllowed(fileName).Should().Be(expected);
    }
}