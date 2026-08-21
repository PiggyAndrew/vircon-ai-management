namespace HkSzBim.Domain.Constants;

/// <summary>
/// 权限点常量（对齐 OpenProject 官方 config/initializers/permissions.rb 命名，见统一契约 §4 / 技术路线V2 §4.2）。
/// </summary>
public static class GlobalPermissions
{
    public const string AddProject = "add_project";
    public const string CreateUser = "create_user";
    public const string ManageUser = "manage_user";
    public const string ViewUserEmail = "view_user_email";
    public const string ManagePlaceholderUser = "manage_placeholder_user";
    public const string ManagePublicProjectQueries = "manage_public_project_queries";
    public const string ManageRoles = "manage_roles";

    public static readonly string[] All =
    {
        AddProject, CreateUser, ManageUser, ViewUserEmail,
        ManagePlaceholderUser, ManagePublicProjectQueries, ManageRoles
    };
}

public static class ProjectPermissions
{
    // 项目组
    public const string ViewProject = "view_project";
    public const string SearchProject = "search_project";
    public const string EditProject = "edit_project";
    public const string AddSubprojects = "add_subprojects";
    public const string CopyProjects = "copy_projects";
    public const string ArchiveProject = "archive_project";
    public const string ManageMembers = "manage_members";
    public const string ViewMembers = "view_members";
    public const string InviteMembersByEmail = "invite_members_by_email";
    public const string ManageVersions = "manage_versions";
    public const string ManageTypes = "manage_types";
    public const string ManageCategories = "manage_categories";
    public const string SelectProjectModules = "select_project_modules";
    public const string ViewProjectAttributes = "view_project_attributes";
    public const string EditProjectAttributes = "edit_project_attributes";

    // 工作包组
    public const string ViewWorkPackages = "view_work_packages";
    public const string AddWorkPackages = "add_work_packages";
    public const string EditWorkPackages = "edit_work_packages";
    public const string DeleteWorkPackages = "delete_work_packages";
    public const string ChangeWorkPackageStatus = "change_work_package_status";
    public const string AssignWorkPackages = "assign_work_packages";
    public const string WorkPackageAssigned = "work_package_assigned";
    public const string AssignVersions = "assign_versions";
    public const string ManageWorkPackageRelations = "manage_work_package_relations";
    public const string ManageSubtasks = "manage_subtasks";
    public const string AddWorkPackageComments = "add_work_package_comments";
    public const string EditWorkPackageComments = "edit_work_package_comments";
    public const string EditOwnWorkPackageComments = "edit_own_work_package_comments";
    public const string AddWorkPackageAttachments = "add_work_package_attachments";
    public const string ViewWorkPackageWatchers = "view_work_package_watchers";
    public const string AddWorkPackageWatchers = "add_work_package_watchers";
    public const string DeleteWorkPackageWatchers = "delete_work_package_watchers";
    public const string ExportWorkPackages = "export_work_packages";
    public const string CopyWorkPackages = "copy_work_packages";
    public const string MoveWorkPackages = "move_work_packages";

    // 时间追踪组
    public const string LogTime = "log_time";
    public const string ViewTimeEntries = "view_time_entries";

    // Wiki 组
    public const string ViewWikiPages = "view_wiki_pages";
    public const string EditWikiPages = "edit_wiki_pages";
    public const string ManageWiki = "manage_wiki";

    // 文档组
    public const string ViewDocuments = "view_documents";
    public const string ManageDocuments = "manage_documents";

    public static readonly string[] All =
    {
        ViewProject, SearchProject, EditProject, AddSubprojects, CopyProjects, ArchiveProject,
        ManageMembers, ViewMembers, InviteMembersByEmail, ManageVersions, ManageTypes,
        ManageCategories, SelectProjectModules, ViewProjectAttributes, EditProjectAttributes,
        ViewWorkPackages, AddWorkPackages, EditWorkPackages, DeleteWorkPackages,
        ChangeWorkPackageStatus, AssignWorkPackages, WorkPackageAssigned, AssignVersions, ManageWorkPackageRelations, ManageSubtasks,
        AddWorkPackageComments, EditWorkPackageComments, EditOwnWorkPackageComments,
        AddWorkPackageAttachments, ViewWorkPackageWatchers, AddWorkPackageWatchers,
        DeleteWorkPackageWatchers, ExportWorkPackages, CopyWorkPackages, MoveWorkPackages,
        LogTime, ViewTimeEntries,
        ViewWikiPages, EditWikiPages, ManageWiki,
        ViewDocuments, ManageDocuments
    };
}

/// <summary>工作包类型 kind 常量（小写，对齐前端 WorkPackageTypeKind）。</summary>
public static class WorkPackageTypeKinds
{
    public const string Task = "task";
    public const string Phase = "phase";
    public const string Milestone = "milestone";
    public const string Bug = "bug";
    public const string Feature = "feature";
    public const string Story = "story";

    public static readonly string[] All = { Task, Phase, Milestone, Bug, Feature, Story };
}

/// <summary>工作包关系类型常量（对齐前端 WorkPackageRelation.relationType）。</summary>
public static class WorkPackageRelationTypes
{
    public const string Precedes = "precedes";
    public const string Follows = "follows";
    public const string Blocks = "blocks";
    public const string IsBlockedBy = "is_blocked_by";
    public const string Duplicates = "duplicates";
    public const string DuplicatedBy = "duplicated_by";

    public static readonly string[] All = { Precedes, Follows, Blocks, IsBlockedBy, Duplicates, DuplicatedBy };
}

/// <summary>Journal action 常量（对齐前端 WpJournal.action）。</summary>
public static class JournalActions
{
    public const string Create = "create";
    public const string Update = "update";
    public const string Status = "status";
    public const string Assign = "assign";
    public const string Comment = "comment";
    public const string Time = "time";

    public static readonly string[] All = { Create, Update, Status, Assign, Comment, Time };
}

/// <summary>AI 运行状态常量（对齐前端 AiAgentRun.status）。</summary>
public static class AiRunStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Rejected = "Rejected";
}

/// <summary>项目模块清单（对齐 OpenProject enabled_modules：app/models/project.rb + 各插件 engine）。</summary>
public static class ProjectModules
{
    public const string WorkPackageTracking = "work_package_tracking";
    public const string Wiki = "wiki";
    public const string CalendarView = "calendar_view";
    public const string BoardView = "board_view";
    public const string Costs = "costs";
    public const string Documents = "documents";
    public const string Activity = "activity";

    public static readonly string[] All =
    {
        WorkPackageTracking, Wiki, CalendarView, BoardView, Costs, Documents, Activity
    };

    /// <summary>默认启用（新建项目默认开启的模块）。</summary>
    public static readonly string[] Defaults =
    {
        WorkPackageTracking, Wiki, CalendarView, BoardView, Costs
    };
}