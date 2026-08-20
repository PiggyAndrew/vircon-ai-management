using FluentAssertions;
using HkSzBim.Application.Dashboard;
using HkSzBim.Application.DTOs;

namespace HkSzBim.Tests;

public class DashboardRatingRulesTests
{
    [Fact]
    public void Rate_无逾期且完成率大于等于80_应为绿()
    {
        DashboardRatingRules.Rate(10, 9, 0).Should().Be(DashboardRating.Green);
        DashboardRatingRules.Rate(10, 8, 0).Should().Be(DashboardRating.Green);
    }

    [Fact]
    public void Rate_有逾期1到2个_应为黄()
    {
        DashboardRatingRules.Rate(10, 9, 1).Should().Be(DashboardRating.Yellow);
        DashboardRatingRules.Rate(10, 9, 2).Should().Be(DashboardRating.Yellow);
    }

    [Fact]
    public void Rate_完成率在50到80之间_应为黄()
    {
        DashboardRatingRules.Rate(10, 5, 0).Should().Be(DashboardRating.Yellow);
        DashboardRatingRules.Rate(10, 6, 0).Should().Be(DashboardRating.Yellow);
        DashboardRatingRules.Rate(10, 7, 0).Should().Be(DashboardRating.Yellow);
    }

    [Fact]
    public void Rate_逾期超过2个_应为红()
    {
        DashboardRatingRules.Rate(10, 9, 3).Should().Be(DashboardRating.Red);
    }

    [Fact]
    public void Rate_完成率低于50_应为红()
    {
        DashboardRatingRules.Rate(10, 4, 0).Should().Be(DashboardRating.Red);
        DashboardRatingRules.Rate(10, 0, 0).Should().Be(DashboardRating.Red);
    }

    [Fact]
    public void Rate_无任务_应视为绿()
    {
        DashboardRatingRules.Rate(0, 0, 0).Should().Be(DashboardRating.Green);
    }

    [Fact]
    public void CompletionRate_计算百分比()
    {
        DashboardRatingRules.CompletionRate(10, 5).Should().Be(50m);
        DashboardRatingRules.CompletionRate(3, 1).Should().Be(Math.Round(100m / 3, 2));
        DashboardRatingRules.CompletionRate(0, 0).Should().Be(100m);
    }
}