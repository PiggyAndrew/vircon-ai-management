using FluentAssertions;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Entities;
using NSubstitute;

namespace HkSzBim.Tests;

public class ProjectServiceTests
{
    private readonly IProjectRepository _repo = Substitute.For<IProjectRepository>();
    private readonly IWorkPackageRepository _wpRepo = Substitute.For<IWorkPackageRepository>();
    private readonly ProjectService _service;

    public ProjectServiceTests()
    {
        _service = new ProjectService(_repo, _wpRepo);
    }

    private static CreateProjectRequest ValidCreate(string identifier = "PRJ-001") => new()
    {
        Identifier = identifier,
        Name = "测试项目",
        ClientName = "测试甲方",
        StatusId = 1
    };

    private static void SeedStatusDefs(IProjectRepository repo)
    {
        repo.GetProjectStatusDefsAsync(Arg.Any<CancellationToken>())
            .Returns(new List<ProjectStatusDef> { new() { Id = 1, Name = "准备", Color = "#909399" } });
        repo.GetLifecyclePhasesAsync(Arg.Any<CancellationToken>())
            .Returns(new List<ProjectLifecyclePhase>());
        repo.GetProjectRolesAsync(Arg.Any<CancellationToken>())
            .Returns(new List<Role>());
        repo.GetAllMembersAsync(Arg.Any<CancellationToken>())
            .Returns(new List<ProjectMember>());
        repo.GetDisplayNamesAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<Guid, string>());
    }

    [Fact]
    public async Task CreateAsync_标识已存在_应抛409()
    {
        _repo.GetByIdentifierAsync("PRJ-001", Arg.Any<CancellationToken>())
            .Returns(new Project { Id = 9, Identifier = "PRJ-001" });

        var act = () => _service.CreateAsync(ValidCreate());

        (await act.Should().ThrowAsync<BusinessException>())
            .Which.StatusCode.Should().Be(409);
        await _repo.DidNotReceive().AddAsync(Arg.Any<Project>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_标识或Name为空_应抛400()
    {
        var noId = ValidCreate();
        noId.Identifier = "  ";
        (await _service.Invoking(s => s.CreateAsync(noId)).Should().ThrowAsync<BusinessException>())
            .Which.StatusCode.Should().Be(400);

        var noName = ValidCreate();
        noName.Name = "";
        (await _service.Invoking(s => s.CreateAsync(noName)).Should().ThrowAsync<BusinessException>())
            .Which.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task CreateAsync_开始日期晚于结束日期_应抛400()
    {
        var request = ValidCreate();
        request.StartDate = new DateTime(2026, 9, 1);
        request.DueDate = new DateTime(2026, 8, 1);

        var act = () => _service.CreateAsync(request);

        (await act.Should().ThrowAsync<BusinessException>())
            .Which.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task CreateAsync_合法请求_应落库并返回Dto()
    {
        SeedStatusDefs(_repo);
        _repo.GetByIdentifierAsync("PRJ-002", Arg.Any<CancellationToken>()).Returns((Project?)null);
        Project? added = null;
        await _repo.AddAsync(Arg.Do<Project>(p => added = p), Arg.Any<CancellationToken>());

        var result = await _service.CreateAsync(ValidCreate("PRJ-002"));

        added.Should().NotBeNull();
        added!.Identifier.Should().Be("PRJ-002");
        result.Identifier.Should().Be("PRJ-002");
        result.StatusName.Should().Be("准备");
        result.TaskCount.Should().Be(0);
    }

    [Fact]
    public async Task CreateAsync_无时区日期_应规范化为UTC()
    {
        SeedStatusDefs(_repo);
        _repo.GetByIdentifierAsync("PRJ-003", Arg.Any<CancellationToken>()).Returns((Project?)null);
        Project? added = null;
        await _repo.AddAsync(Arg.Do<Project>(p => added = p), Arg.Any<CancellationToken>());

        var request = ValidCreate("PRJ-003");
        request.StartDate = new DateTime(2026, 8, 1); // Kind=Unspecified

        await _service.CreateAsync(request);

        added!.StartDate.Should().NotBeNull();
        added.StartDate!.Value.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public async Task UpdateAsync_项目不存在_应抛404()
    {
        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns((Project?)null);

        var act = () => _service.UpdateAsync(1, new UpdateProjectRequest());

        (await act.Should().ThrowAsync<BusinessException>())
            .Which.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task UpdateAsync_改标识与他人冲突_应抛409()
    {
        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Project { Id = 1, Identifier = "OLD-001", Name = "A", ClientName = "C" });
        _repo.GetByIdentifierAsync("PRJ-009", Arg.Any<CancellationToken>())
            .Returns(new Project { Id = 9, Identifier = "PRJ-009" });

        var act = () => _service.UpdateAsync(1, new UpdateProjectRequest { Identifier = "PRJ-009" });

        (await act.Should().ThrowAsync<BusinessException>())
            .Which.StatusCode.Should().Be(409);
    }

    [Fact]
    public async Task UpdateAsync_保留自身标识_不应视为冲突()
    {
        var project = new Project { Id = 1, Identifier = "PRJ-001", Name = "A", ClientName = "C" };
        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(project);

        var result = await _service.UpdateAsync(1, new UpdateProjectRequest { Name = "新名称" });

        result.Name.Should().Be("新名称");
        result.Identifier.Should().Be("PRJ-001");
        await _repo.Received(1).UpdateAsync(project, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ListAsync_应透传筛选条件并附带任务统计()
    {
        SeedStatusDefs(_repo);
        var query = new ProjectListQuery { StatusId = 1, TeamId = 2 };
        _repo.QueryAsync(query, Arg.Any<CancellationToken>()).Returns(new List<Project>
        {
            new() { Id = 1, Identifier = "P1", Name = "项目1", ClientName = "C", StatusId = 1 }
        });
        _repo.GetTaskCountsAsync(Arg.Any<IReadOnlyCollection<int>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<int, ProjectTaskCounts> { [1] = new() { Total = 5, Open = 2 } });

        var result = await _service.ListAsync(query);

        result.Should().HaveCount(1);
        result[0].TaskCount.Should().Be(5);
        result[0].OpenTaskCount.Should().Be(2);
        result[0].StatusName.Should().Be("准备");
    }
}