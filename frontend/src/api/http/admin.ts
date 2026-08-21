import http from './httpClient'

// ---------- 用户 ----------
export async function listUsers(): Promise<any[]> {
  return (await http.get('/api/admin/users')) || []
}
export async function createUser(input: any): Promise<any> {
  return await http.post('/api/admin/users', input)
}
export async function updateUser(id: string, patch: Partial<any>): Promise<any> {
  return await http.put(`/api/admin/users/${id}`, patch)
}
export async function deleteUser(id: string): Promise<void> {
  await http.delete(`/api/admin/users/${id}`)
}

// ---------- 项目角色 ----------
export async function listRoles(): Promise<any[]> {
  return (await http.get('/api/roles')) || []
}
export async function createRole(input: { name: string; description?: string; permissions: string[] }): Promise<any> {
  return await http.post('/api/roles', input)
}
export async function updateRole(id: number, patch: Partial<any>): Promise<any> {
  return await http.put(`/api/roles/${id}`, patch)
}
export async function deleteRole(id: number): Promise<void> {
  await http.delete(`/api/roles/${id}`)
}

// ---------- 全局角色 ----------
export async function listGlobalRoles(): Promise<any[]> {
  return (await http.get('/api/global_roles')) || []
}
export async function createGlobalRole(input: { name: string; description?: string; permissions: string[] }): Promise<any> {
  return await http.post('/api/global_roles', input)
}
export async function updateGlobalRole(id: number, patch: Partial<any>): Promise<any> {
  return await http.put(`/api/global_roles/${id}`, patch)
}
export async function deleteGlobalRole(id: number): Promise<void> {
  await http.delete(`/api/global_roles/${id}`)
}

// ---------- 用户 → 全局角色绑定 ----------
export async function getUserGlobalRoles(userId: string): Promise<number[]> {
  return (await http.get(`/api/user_global_roles/${userId}`)) || []
}
export async function setUserGlobalRoles(userId: string, globalRoleIds: number[]): Promise<any> {
  return await http.put(`/api/user_global_roles/${userId}`, { globalRoleIds })
}

// ---------- 项目成员 ----------
export async function listProjectMembers(projectId: number): Promise<any[]> {
  return (await http.get(`/api/projects/${projectId}/members`)) || []
}
export async function addProjectMember(projectId: number, userId: string, roleIds: number[]): Promise<any[]> {
  return (await http.post(`/api/projects/${projectId}/members`, { userId, roleIds })) || []
}
export async function updateProjectMemberRoles(projectId: number, userId: string, roleIds: number[]): Promise<any[]> {
  return (await http.put(`/api/projects/${projectId}/members/${userId}`, { roleIds })) || []
}
export async function removeProjectMember(projectId: number, userId: string): Promise<any[]> {
  return (await http.delete(`/api/projects/${projectId}/members/${userId}`)) || []
}

// ---------- 权限点清单 ----------
export async function listPermissionDefs(): Promise<any[]> {
  return (await http.get('/api/permission_defs/project')) || []
}
export async function listGlobalPermissionDefs(): Promise<any[]> {
  return (await http.get('/api/permission_defs/global')) || []
}