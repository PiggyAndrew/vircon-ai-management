using FluentAssertions;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using NSubstitute;

namespace HkSzBim.Tests;

public class GateServiceTests
{
    [Fact]
    public async Task CanDispatchAsync_齐备度达到95_应返回true()
    {
        var readiness = Substitute.For<IReadinessService>();
        readiness.GetReadinessAsync(1, Arg.Any<CancellationToken>())
            .Returns(new ProjectReadinessDto { ProjectId = 1, Readiness = 100, GatePassed = true });
        var gate = new GateService(readiness);

        (await gate.CanDispatchAsync(1)).Should().BeTrue();
        (await gate.GetReadinessAsync(1)).Should().Be(100);
    }

    [Fact]
    public async Task CanDispatchAsync_齐备度低于95_应返回false()
    {
        var readiness = Substitute.For<IReadinessService>();
        readiness.GetReadinessAsync(1, Arg.Any<CancellationToken>())
            .Returns(new ProjectReadinessDto { ProjectId = 1, Readiness = 80, GatePassed = false });
        var gate = new GateService(readiness);

        (await gate.CanDispatchAsync(1)).Should().BeFalse();
    }
}