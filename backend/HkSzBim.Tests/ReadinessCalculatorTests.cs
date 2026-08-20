using FluentAssertions;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Tests;

public class ReadinessCalculatorTests
{
    [Fact]
    public void Calculate_缺一个类别_应返回正确百分比且不通过门禁()
    {
        var result = ReadinessCalculator.Calculate(1,
            new[] { DocType.建筑图, DocType.结构图, DocType.机电图, DocType.规范 });

        result.ProjectId.Should().Be(1);
        result.Readiness.Should().Be(80);
        result.GatePassed.Should().BeFalse();
        result.Items.Should().HaveCount(5);
        result.Items.Single(i => i.DocType == (int)DocType.其他).Status.Should().Be((int)DocStatus.缺失);
    }

    [Fact]
    public void Calculate_五类齐全_应为100且通过门禁()
    {
        var result = ReadinessCalculator.Calculate(1, Enum.GetValues<DocType>());

        result.Readiness.Should().Be(100);
        result.GatePassed.Should().BeTrue();
        result.Items.All(i => i.Status == (int)DocStatus.已收).Should().BeTrue();
    }

    [Fact]
    public void Calculate_空资料_应为0且不通过门禁()
    {
        var result = ReadinessCalculator.Calculate(1, Array.Empty<DocType>());

        result.Readiness.Should().Be(0);
        result.GatePassed.Should().BeFalse();
    }

    [Fact]
    public void Calculate_重复类别_应去重计数()
    {
        var result = ReadinessCalculator.Calculate(1,
            new[] { DocType.建筑图, DocType.建筑图, DocType.结构图, DocType.机电图, DocType.规范, DocType.其他 });

        result.Readiness.Should().Be(100);
        result.GatePassed.Should().BeTrue();
    }
}