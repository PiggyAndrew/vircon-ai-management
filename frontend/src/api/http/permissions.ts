import type {
  GlobalPermissionKey,
  ProjectPermissionKey,
  ProjectPermissions,
  GlobalPermissions
} from '../types'

// 项目角色 id → 项目权限集（并集）
export function rolesToPermissions(
  roleIds: number[],
  roles: { id: number; name: string; permissions: ProjectPermissionKey[] }[]
): { roleNames: string[]; permissions: Set<ProjectPermissionKey> } {
  const matched = roles.filter((r) => roleIds.includes(r.id))
  const perms = new Set<ProjectPermissionKey>()
  matched.forEach((r) => r.permissions.forEach((p) => perms.add(p)))
  return { roleNames: matched.map((r) => r.name), permissions: perms }
}

// 全局角色 id → 全局权限集（并集）
export function globalRolesToPermissions(
  globalRoleIds: number[],
  globalRoles: { id: number; name: string; permissions: GlobalPermissionKey[] }[]
): { roleNames: string[]; permissions: Set<GlobalPermissionKey> } {
  const matched = globalRoles.filter((r) => globalRoleIds.includes(r.id))
  const perms = new Set<GlobalPermissionKey>()
  matched.forEach((r) => r.permissions.forEach((p) => perms.add(p)))
  return { roleNames: matched.map((r) => r.name), permissions: perms }
}

// 计算当前用户在某项目的项目权限快照（由该用户的成员角色推导）
export function buildProjectPermissions(
  projectId: number,
  userId: string,
  members: { userId: string; roleIds: number[] }[],
  roles: { id: number; name: string; permissions: ProjectPermissionKey[] }[]
): ProjectPermissions {
  const me = members.find((m) => m.userId === userId)
  const roleIds = me ? me.roleIds : []
  const { roleNames, permissions } = rolesToPermissions(roleIds, roles)
  return { projectId, roleIds, roleNames, permissions }
}

// 计算当前用户的全局权限快照（由全局角色推导）
export function buildGlobalPermissions(
  userId: string,
  userGlobalRoles: { userId: string; globalRoleIds: number[] }[],
  globalRoles: { id: number; name: string; permissions: GlobalPermissionKey[] }[]
): GlobalPermissions {
  const me = userGlobalRoles.find((g) => g.userId === userId)
  const globalRoleIds = me ? me.globalRoleIds : []
  const { roleNames, permissions } = globalRolesToPermissions(globalRoleIds, globalRoles)
  return { globalRoleIds, globalRoleNames: roleNames, permissions }
}

// 便捷判断
export function hasPermission<K extends ProjectPermissionKey | GlobalPermissionKey>(
  perms: Set<ProjectPermissionKey> | Set<GlobalPermissionKey>,
  key: K
): boolean {
  return (perms as Set<K>).has(key)
}