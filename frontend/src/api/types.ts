// 基层领域类型（对齐 OpenProject 权限模型）
// 双层权限：全局角色（绑定用户，管理级）+ 项目角色（绑定到项目成员，项目内）
// 角色不绑定地域，谁在哪个项目担什么角色由分配决定。

// ---------- 用户 ----------
export interface User {
  id: string
  username: string
  displayName: string
  email?: string
  status: 'active' | 'locked' | 'invited'
  createdAt: string
}

// ---------- 权限点（细粒度，对齐 OpenProject 官方 config/initializers/permissions.rb） ----------
// 全局权限：不依赖具体项目，由全局角色持有（对应 OpenProject permissible_on: :global）
export type GlobalPermissionKey =
  | 'add_project'               // 创建项目
  | 'create_user'               // 创建用户
  | 'manage_user'               // 管理用户
  | 'view_user_email'           // 查看用户邮箱
  | 'manage_placeholder_user'   // 管理占位用户
  | 'manage_public_project_queries' // 管理公共项目查询
  | 'manage_roles'              // 管理角色（OpenProject 中角色管理属 admin 后台）

// 项目权限：在具体项目内生效，由项目角色持有（对应 OpenProject permissible_on: :project）
export type ProjectPermissionKey =
  // 项目
  | 'view_project'              // 查看项目
  | 'search_project'            // 搜索项目
  | 'edit_project'              // 编辑项目
  | 'add_subprojects'           // 添加子项目
  | 'copy_projects'             // 复制项目
  | 'archive_project'           // 归档项目
  | 'manage_members'            // 管理项目成员
  | 'view_members'              // 查看成员
  | 'invite_members_by_email'   // 通过邮箱邀请成员
  | 'manage_versions'           // 管理版本
  | 'manage_types'              // 管理工作包类型
  | 'manage_categories'         // 管理类别
  | 'select_project_modules'    // 选择项目模块
  | 'view_project_attributes'   // 查看项目属性
  | 'edit_project_attributes'   // 编辑项目属性
  // 工作包
  | 'view_work_packages'        // 查看工作包
  | 'add_work_packages'         // 创建工作包
  | 'edit_work_packages'        // 编辑工作包
  | 'delete_work_packages'      // 删除工作包
  | 'change_work_package_status'// 变更工作包状态
  | 'assign_work_packages'     // 分配负责人
  | 'work_package_assigned'    // 可被指派为负责人/执行人（被动权限）
  | 'assign_versions'           // 分配版本
  | 'manage_work_package_relations' // 管理工作包关系
  | 'manage_subtasks'           // 管理子任务
  | 'add_work_package_comments' // 添加工作包评论
  | 'edit_work_package_comments'// 编辑工作包评论
  | 'edit_own_work_package_comments' // 编辑自己的评论
  | 'add_work_package_attachments' // 添加附件
  | 'view_work_package_watchers'// 查看关注者
  | 'add_work_package_watchers' // 添加关注者
  | 'delete_work_package_watchers' // 删除关注者
  | 'export_work_packages'      // 导出工作包
  | 'copy_work_packages'        // 复制工作包
  | 'move_work_packages'        // 移动工作包
  // 时间追踪
  | 'log_time'                  // 记工时
  | 'view_time_entries'         // 查看工时
  // Wiki
  | 'view_wiki_pages'           // 查看 Wiki 页面
  | 'edit_wiki_pages'           // 编辑 Wiki 页面
  | 'manage_wiki'               // 管理 Wiki
  // 文档
  | 'view_documents'            // 查看文档
  | 'manage_documents'          // 管理文档

// 统一权限键（全局 + 项目 并集）
export type PermissionKey = GlobalPermissionKey | ProjectPermissionKey

// 权限点元数据（名称 + 分组，用于角色配置界面）
export interface GlobalPermissionDef {
  key: GlobalPermissionKey
  name: string
}
export interface ProjectPermissionDef {
  key: ProjectPermissionKey
  name: string
  group: '项目' | '工作包' | '时间追踪' | 'Wiki' | '文档'
}

// ---------- 全局角色（绑定用户，管理级，不依赖项目） ----------
export interface GlobalRole {
  id: number
  name: string
  description?: string
  permissions: GlobalPermissionKey[]
  isBuiltin?: boolean
  builtinKind?: 'company_admin' | 'none'
}

// ---------- 项目角色（绑定到项目成员，项目内） ----------
export interface Role {
  id: number
  name: string
  description?: string
  permissions: ProjectPermissionKey[]
  isBuiltin?: boolean
  builtinKind?: 'admin' | 'member' | 'reader' | 'none'
}

// ---------- 项目成员（用户 + 项目角色，绑定到具体项目） ----------
export interface ProjectMember {
  userId: string
  userDisplayName?: string
  roleIds: number[]
  roleNames?: string[]
}

// 用户全局角色绑定（用户 + 全局角色）
export interface UserGlobalRole {
  userId: string
  globalRoleIds: number[]
}

// 登录用户在某项目中的权限快照
export interface ProjectPermissions {
  projectId: number
  roleIds: number[]
  roleNames: string[]
  permissions: Set<ProjectPermissionKey>
}

// 登录用户的全局权限快照
export interface GlobalPermissions {
  globalRoleIds: number[]
  globalRoleNames: string[]
  permissions: Set<GlobalPermissionKey>
}
