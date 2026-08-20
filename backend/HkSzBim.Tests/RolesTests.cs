using FluentAssertions;
using HkSzBim.Domain.Constants;

namespace HkSzBim.Tests;

public class RolesTests
{
    [Fact]
    public void All_应包含四个角色()
    {
        Roles.All.Should().HaveCount(4);
        Roles.All.Should().Contain(new[]
        {
            Roles.CompanyAdmin,
            Roles.HkManager,
            Roles.SzMember,
            Roles.ClientViewer
        });
    }
}
