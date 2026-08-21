import { reactive } from 'vue'
import type {
  User,
  GlobalRole,
  GlobalPermissionKey,
  Role,
  ProjectPermissionKey,
  ProjectMember,
  GlobalPermissionDef,
  ProjectPermissionDef,
  UserGlobalRole
} from '../types'

const now = () => new Date().toISOString()
const delay = (ms = 150) => new Promise((r) => setTimeout(r, ms))

// ---------- 权限点清单（配置界面用，对齐 OpenProject 官方） ----------
export const globalPermissionDefs: GlobalPermissionDef[] = [
  { key: 'add_project', name: '创建项目' },
  { key: 'create_user', name: '创建用户' },
  { key: 'manage_user', name: '管理用户' },
  { key: 'view_user_email', name: '查看用户邮箱' },
  { key: 'manage_placeholder_user', name: '管理占位用户' },
  { key: 'manage_public_project_queries', name: '管理公共项目查询' },
  { key: 'manage_roles', name: '管理角色' }
]

export const projectPermissionDefs: ProjectPermissionDef[] = [
  // 项目组
  { key: 'view_project', name: '查看项目', group: '项目' },
  { key: 'search_project', name: '搜索项目', group: '项目' },
  { key: 'edit_project', name: '编辑项目', group: '项目' },
  { key: 'add_subprojects', name: '添加子项目', group: '项目' },
  { key: 'copy_projects', name: '复制项目', group: '项目' },
  { key: 'archive_project', name: '归档项目', group: '项目' },
  { key: 'manage_members', name: '管理成员', group: '项目' },
  { key: 'view_members', name: '查看成员', group: '项目' },
  { key: 'invite_members_by_email', name: '邮箱邀请成员', group: '项目' },
  { key: 'manage_versions', name: '管理版本', group: '项目' },
  { key: 'manage_types', name: '管理工作包类型', group: '项目' },
  { key: 'manage_categories', name: '管理类别', group: '项目' },
  { key: 'select_project_modules', name: '选择项目模块', group: '项目' },
  { key: 'view_project_attributes', name: '查看项目属性', group: '项目' },
  { key: 'edit_project_attributes', name: '编辑项目属性', group: '项目' },
  // 工作包组
  { key: 'view_work_packages', name: '查看工作包', group: '工作包' },
  { key: 'add_work_packages', name: '创建工作包', group: '工作包' },
  { key: 'edit_work_packages', name: '编辑工作包', group: '工作包' },
  { key: 'delete_work_packages', name: '删除工作包', group: '工作包' },
  { key: 'change_work_package_status', name: '变更状态', group: '工作包' },
  { key: 'assign_work_packages', name: '分配负责人', group: '工作包' },
  { key: 'work_package_assigned', name: '可被指派为负责人', group: '工作包' },
  { key: 'assign_versions', name: '分配版本', group: '工作包' },
  { key: 'manage_work_package_relations', name: '管理工作包关系', group: '工作包' },
  { key: 'manage_subtasks', name: '管理子任务', group: '工作包' },
  { key: 'add_work_package_comments', name: '添加评论', group: '工作包' },
  { key: 'edit_work_package_comments', name: '编辑评论', group: '工作包' },
  { key: 'edit_own_work_package_comments', name: '编辑自己的评论', group: '工作包' },
  { key: 'add_work_package_attachments', name: '添加附件', group: '工作包' },
  { key: 'view_work_package_watchers', name: '查看关注者', group: '工作包' },
  { key: 'add_work_package_watchers', name: '添加关注者', group: '工作包' },
  { key: 'delete_work_package_watchers', name: '删除关注者', group: '工作包' },
  { key: 'export_work_packages', name: '导出工作包', group: '工作包' },
  { key: 'copy_work_packages', name: '复制工作包', group: '工作包' },
  { key: 'move_work_packages', name: '移动工作包', group: '工作包' },
  // 时间追踪组
  { key: 'log_time', name: '记工时', group: '时间追踪' },
  { key: 'view_time_entries', name: '查看工时', group: '时间追踪' },
  // Wiki 组
  { key: 'view_wiki_pages', name: '查看 Wiki', group: 'Wiki' },
  { key: 'edit_wiki_pages', name: '编辑 Wiki', group: 'Wiki' },
  { key: 'manage_wiki', name: '管理 Wiki', group: 'Wiki' },
  // 文档组
  { key: 'view_documents', name: '查看文档', group: '文档' },
  { key: 'manage_documents', name: '管理文档', group: '文档' }
]

// 权限点清单（配置界面用）：项目内权限
export async function listPermissionDefs(): Promise<ProjectPermissionDef[]> {
  await delay()
  return projectPermissionDefs.map((p) => ({ ...p }))
}

// ---------- 用户 ----------
export const users = reactive<User[]>([
  { id: '1', username: 'admin', displayName: '系统管理员', email: 'admin@corp.com', status: 'active', createdAt: now() },
  { id: '2', username: 'hk1', displayName: '王经理', email: 'hk1@corp.com', status: 'active', createdAt: now() },
  { id: '3', username: 'sz1', displayName: '李建模', email: 'sz1@corp.com', status: 'active', createdAt: now() },
  { id: '4', username: 'client', displayName: '甲方代表', email: 'client@client.com', status: 'active', createdAt: now() },
  { id: '5', username: 'sz2', displayName: '张机电', email: 'sz2@corp.com', status: 'active', createdAt: now() }
])

let userSeq = 100
export async function listUsers(): Promise<User[]> {
  await delay()
  return users.slice()
}
export async function createUser(input: { username: string; displayName: string; email?: string }): Promise<User> {
  await delay()
  if (users.some((u) => u.username === input.username)) throw new Error('用户名已存在')
  const u: User = { id: String(++userSeq), username: input.username, displayName: input.displayName, email: input.email, status: 'active', createdAt: now() }
  users.push(u)
  return u
}
export async function updateUser(id: string, patch: Partial<User>): Promise<User> {
  await delay()
  const u = users.find((x) => x.id === id)
  if (!u) throw new Error('用户不存在')
  Object.assign(u, patch)
  return { ...u }
}
export async function deleteUser(id: string): Promise<void> {
  await delay()
  const idx = users.findIndex((x) => x.id === id)
  if (idx >= 0) users.splice(idx, 1)
}

// ---------- 全局角色（绑定用户，管理级） ----------
export const globalRoles = reactive<GlobalRole[]>([
  {
    id: 1,
    name: '公司管理员',
    description: '系统级管理员，持有全局管理权限',
    isBuiltin: true,
    builtinKind: 'company_admin',
    permissions: ['add_project', 'create_user', 'manage_user', 'view_user_email', 'manage_placeholder_user', 'manage_public_project_queries', 'manage_roles']
  }
])

let globalRoleSeq = 100
export async function listGlobalRoles(): Promise<GlobalRole[]> {
  await delay()
  return globalRoles.slice()
}
export async function createGlobalRole(input: { name: string; description?: string; permissions: GlobalPermissionKey[] }): Promise<GlobalRole> {
  await delay()
  const r: GlobalRole = { id: ++globalRoleSeq, name: input.name, description: input.description, permissions: [...input.permissions] }
  globalRoles.push(r)
  return r
}
export async function updateGlobalRole(id: number, patch: Partial<GlobalRole>): Promise<GlobalRole> {
  await delay()
  const r = globalRoles.find((x) => x.id === id)
  if (!r) throw new Error('全局角色不存在')
  Object.assign(r, patch)
  return { ...r }
}
export async function deleteGlobalRole(id: number): Promise<void> {
  await delay()
  const r = globalRoles.find((x) => x.id === id)
  if (!r) throw new Error('全局角色不存在')
  if (r.isBuiltin) throw new Error('内置全局角色不可删除')
  const idx = globalRoles.findIndex((x) => x.id === id)
  if (idx >= 0) globalRoles.splice(idx, 1)
  // 清理用户绑定
  userGlobalRoles.forEach((u) => { u.globalRoleIds = u.globalRoleIds.filter((g) => g !== id) })
}

// 用户 → 全局角色绑定
export const userGlobalRoles = reactive<UserGlobalRole[]>([
  { userId: '1', globalRoleIds: [1] }, // admin 是公司管理员
  { userId: '2', globalRoleIds: [] },
  { userId: '3', globalRoleIds: [] },
  { userId: '4', globalRoleIds: [] },
  { userId: '5', globalRoleIds: [] }
])

// ---------- 项目角色（绑定到项目成员，项目内） ----------
export const roles = reactive<Role[]>([
  { id: 1, name: '项目管理员', description: '项目内全权管理', isBuiltin: true, builtinKind: 'admin', permissions: projectPermissionDefs.map((p) => p.key) },
  { id: 2, name: '项目成员', description: '执行与协作（可记工时/评论，可被指派为负责人，不可改任务属性或分配负责人）', isBuiltin: true, builtinKind: 'member', permissions: ['view_project', 'view_members', 'view_work_packages', 'work_package_assigned', 'add_work_package_comments', 'edit_own_work_package_comments', 'add_work_package_attachments', 'log_time', 'view_time_entries', 'view_wiki_pages', 'edit_wiki_pages', 'view_documents'] },
  { id: 3, name: '只读', description: '仅查看', isBuiltin: true, builtinKind: 'reader', permissions: ['view_project', 'view_members', 'view_work_packages', 'view_time_entries', 'view_wiki_pages', 'view_documents'] }
])

let roleSeq = 100
export async function listRoles(): Promise<Role[]> {
  await delay()
  return roles.slice()
}
export async function createRole(input: { name: string; description?: string; permissions: ProjectPermissionKey[] }): Promise<Role> {
  await delay()
  const r: Role = { id: ++roleSeq, name: input.name, description: input.description, permissions: [...input.permissions] }
  roles.push(r)
  return r
}
export async function updateRole(id: number, patch: Partial<Role>): Promise<Role> {
  await delay()
  const r = roles.find((x) => x.id === id)
  if (!r) throw new Error('角色不存在')
  Object.assign(r, patch)
  return { ...r }
}
export async function deleteRole(id: number): Promise<void> {
  await delay()
  const r = roles.find((x) => x.id === id)
  if (!r) throw new Error('角色不存在')
  if (r.isBuiltin) throw new Error('内置角色不可删除')
  const idx = roles.findIndex((x) => x.id === id)
  if (idx >= 0) roles.splice(idx, 1)
}

// ---------- 项目成员（项目级：用户 + 项目角色） ----------
export const projectMembers = reactive<{ projectId: number; members: ProjectMember[] }[]>([
  {
    projectId: 1,
    members: [
      { userId: '1', roleIds: [1], roleNames: ['项目管理员'] },
      { userId: '2', roleIds: [1], roleNames: ['项目管理员'] },
      { userId: '3', roleIds: [2], roleNames: ['项目成员'] },
      { userId: '5', roleIds: [2], roleNames: ['项目成员'] },
      { userId: '4', roleIds: [3], roleNames: ['只读'] }
    ]
  },
  {
    projectId: 2,
    members: [
      { userId: '1', roleIds: [1], roleNames: ['项目管理员'] },
      { userId: '2', roleIds: [1], roleNames: ['项目管理员'] },
      { userId: '3', roleIds: [2], roleNames: ['项目成员'] },
      { userId: '5', roleIds: [2], roleNames: ['项目成员'] }
    ]
  },
  {
    projectId: 3,
    members: [{ userId: '1', roleIds: [1], roleNames: ['项目管理员'] }]
  }
])

function memberList(projectId: number): ProjectMember[] {
  const rec = projectMembers.find((p) => p.projectId === projectId)
  if (!rec) {
    const created: { projectId: number; members: ProjectMember[] } = { projectId, members: [] }
    projectMembers.push(created)
    return created.members
  }
  return rec.members
}

export async function listProjectMembers(projectId: number): Promise<ProjectMember[]> {
  await delay()
  return memberList(projectId).map((m) => ({
    ...m,
    userDisplayName: users.find((u) => u.id === m.userId)?.displayName ?? m.userId
  }))
}
export async function addProjectMember(projectId: number, userId: string, roleIds: number[]): Promise<ProjectMember[]> {
  await delay()
  const list = memberList(projectId)
  const existing = list.find((m) => m.userId === userId)
  if (existing) existing.roleIds = [...new Set([...existing.roleIds, ...roleIds])]
  else list.push({ userId, roleIds: [...roleIds] })
  return listProjectMembers(projectId)
}
export async function updateProjectMemberRoles(projectId: number, userId: string, roleIds: number[]): Promise<ProjectMember[]> {
  await delay()
  const m = memberList(projectId).find((x) => x.userId === userId)
  if (m) m.roleIds = roleIds
  return listProjectMembers(projectId)
}
export async function removeProjectMember(projectId: number, userId: string): Promise<ProjectMember[]> {
  await delay()
  const list = memberList(projectId)
  const idx = list.findIndex((x) => x.userId === userId)
  if (idx >= 0) list.splice(idx, 1)
  return listProjectMembers(projectId)
}

// ---------- 用户全局角色分配 ----------
export async function setUserGlobalRoles(userId: string, globalRoleIds: number[]): Promise<UserGlobalRole[]> {
  await delay()
  const rec = userGlobalRoles.find((g) => g.userId === userId)
  if (rec) rec.globalRoleIds = globalRoleIds
  else userGlobalRoles.push({ userId, globalRoleIds })
  return userGlobalRoles.slice()
}
export async function getUserGlobalRoles(userId: string): Promise<number[]> {
  await delay(50)
  return userGlobalRoles.find((g) => g.userId === userId)?.globalRoleIds ?? []
}
