namespace HkSzBim.Application.DTOs;

// ---------- 角色 / 权限（对齐 OpenProject 双层：全局 + 项目） ----------

public class PermissionDefDto
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    /// <summary>项目权限的分组：项目 / 工作包 / 时间追踪 / Wiki / 文档（全局权限为空）。</summary>
    public string? Group { get; set; }
}

public class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = new();
    public bool IsBuiltin { get; set; }
    public string? BuiltinKind { get; set; }
}

public class SaveRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = new();
}

public class GlobalRoleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = new();
    public bool IsBuiltin { get; set; }
    public string? BuiltinKind { get; set; }
}

public class SaveGlobalRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = new();
}

public class UserGlobalRoleDto
{
    public Guid UserId { get; set; }
    public List<int> GlobalRoleIds { get; set; } = new();
}

public class SetUserGlobalRolesRequest
{
    public List<int> GlobalRoleIds { get; set; } = new();
}

// ---------- 用户管理（Admin） ----------

public class UserAdminDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int? TeamId { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int? TeamId { get; set; }
    public string Password { get; set; } = string.Empty;
    public string? Role { get; set; }
}

public class UpdateUserRequest
{
    public string? DisplayName { get; set; }
    public string? Email { get; set; }
    public int? TeamId { get; set; }
}