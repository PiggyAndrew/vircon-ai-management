using FluentAssertions;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;
using HkSzBim.Infrastructure.Data;
using HkSzBim.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace HkSzBim.Tests;

public class OrderSyncServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly HkSzBimDbContext _db;

    public OrderSyncServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _db = new HkSzBimDbContext(
            new DbContextOptionsBuilder<HkSzBimDbContext>().UseSqlite(_connection).Options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private OrderSyncService CreateService(FakeLark lark)
        => new(_db, lark, NullLogger<OrderSyncService>.Instance);

    [Fact]
    public async Task SyncAsync_同一订单两次同步_不产生重复行()
    {
        _db.Projects.Add(new Project { Identifier = "DEMO-001", Name = "示例项目", ClientName = "甲方" });
        await _db.SaveChangesAsync();

        var lark = new FakeLark();
        lark.Orders.Add(new LarkOrderDto
        {
            OrderCode = "ORD-1",
            ProjectCode = "DEMO-001",
            PhaseName = "一期打款",
            Amount = 100m,
            PaymentStatus = PaymentStatus.未收,
            UpdatedAt = DateTime.UtcNow
        });
        var service = CreateService(lark);

        var first = await service.SyncAsync();
        first.Inserted.Should().Be(1);
        first.Updated.Should().Be(0);

        var second = await service.SyncAsync();
        second.Inserted.Should().Be(0);
        second.Updated.Should().Be(1);

        _db.OrderSyncs.Count().Should().Be(1);
    }

    [Fact]
    public async Task SyncAsync_同一订单多期次_按订单加期次各自一行()
    {
        _db.Projects.Add(new Project { Identifier = "DEMO-001", Name = "示例项目", ClientName = "甲方" });
        await _db.SaveChangesAsync();

        var lark = new FakeLark();
        lark.Orders.Add(new LarkOrderDto { OrderCode = "ORD-1", ProjectCode = "DEMO-001", PhaseName = "一期", Amount = 100m, UpdatedAt = DateTime.UtcNow });
        lark.Orders.Add(new LarkOrderDto { OrderCode = "ORD-1", ProjectCode = "DEMO-001", PhaseName = "二期", Amount = 200m, UpdatedAt = DateTime.UtcNow });
        var service = CreateService(lark);

        var result = await service.SyncAsync();
        result.Inserted.Should().Be(2);
        _db.OrderSyncs.Count().Should().Be(2);
    }

    [Fact]
    public async Task SyncAsync_未匹配项目_记录警告且不丢数据()
    {
        var lark = new FakeLark();
        lark.Orders.Add(new LarkOrderDto
        {
            OrderCode = "ORD-9",
            ProjectCode = "NOPE-999",
            PhaseName = "首期款",
            Amount = 50m,
            PaymentStatus = PaymentStatus.逾期,
            UpdatedAt = DateTime.UtcNow
        });
        var service = CreateService(lark);

        var result = await service.SyncAsync();

        result.Unmatched.Should().Be(1);
        result.Inserted.Should().Be(1);
        _db.OrderSyncs.Count().Should().Be(1);
        _db.OrderSyncs.Single().ProjectCode.Should().Be("NOPE-999");
    }

    [Fact]
    public async Task SyncAsync_飞书调用失败_降级不抛异常()
    {
        var lark = new FakeLark { ThrowOnFetch = true };
        var service = CreateService(lark);

        var result = await service.SyncAsync();

        result.Inserted.Should().Be(0);
        result.Updated.Should().Be(0);
        result.Mock.Should().BeTrue();
    }

    private sealed class FakeLark : ILarkApiClient
    {
        public bool IsMock => true;
        public bool ThrowOnFetch { get; set; }
        public List<LarkOrderDto> Orders { get; } = new();

        public Task<IReadOnlyList<LarkOrderDto>> FetchOrdersAsync(CancellationToken ct = default)
        {
            if (ThrowOnFetch)
                throw new InvalidOperationException("飞书不可用");
            return Task.FromResult<IReadOnlyList<LarkOrderDto>>(Orders);
        }
    }
}