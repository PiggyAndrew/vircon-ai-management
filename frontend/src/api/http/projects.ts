import http from './httpClient'
import type { Project } from '../workPackages'

export interface CreateProjectInput {
  identifier: string
  name: string
  description?: string
  parentId?: number
  statusId?: number
  startDate?: string
  dueDate?: string
  isTemplate?: boolean
  lifecyclePhaseId?: number
  clientName?: string
  fromTemplateId?: number
}

// 后端 ProjectDto → 前端 Project（members 为项目成员，createdAt 存在）
const toProject = (dto: any): Project => ({
  id: dto.id,
  parentId: dto.parentId,
  identifier: dto.identifier,
  name: dto.name,
  description: dto.description,
  statusId: dto.statusId,
  startDate: dto.startDate,
  dueDate: dto.dueDate,
  isTemplate: dto.isTemplate,
  lifecyclePhaseId: dto.lifecyclePhaseId,
  clientName: dto.clientName,
  enabledModules: dto.enabledModules || [],
  members: (dto.members || []).map((m: any) => ({
    userId: m.userId,
    displayName: m.userDisplayName || m.userId,
    roleName: (m.roleNames || [])[0] || ''
  })),
  createdAt: dto.createdAt,
  favorited: dto.favorited || false,
  isActive: dto.isActive !== false,
  archivedAt: dto.archivedAt || undefined
})

export async function listProjects(includeArchived = false): Promise<Project[]> {
  const data = await http.get('/api/projects', { params: { includeArchived } })
  return (data || []).map(toProject)
}

export async function getProject(id: number): Promise<Project> {
  return toProject(await http.get(`/api/projects/${id}`))
}

export async function createProject(input: CreateProjectInput): Promise<Project> {
  return toProject(await http.post('/api/projects', input))
}

export async function updateProject(id: number, patch: Partial<Project>): Promise<Project> {
  return toProject(await http.put(`/api/projects/${id}`, patch))
}

export async function deleteProject(id: number): Promise<void> {
  await http.delete(`/api/projects/${id}`)
}

export async function addFavorite(id: number): Promise<void> {
  await http.post(`/api/projects/${id}/favorite`)
}

export async function removeFavorite(id: number): Promise<void> {
  await http.delete(`/api/projects/${id}/favorite`)
}

export async function archiveProject(id: number): Promise<void> {
  await http.post(`/api/projects/${id}/archive`)
}

export async function activateProject(id: number): Promise<void> {
  await http.post(`/api/projects/${id}/activate`)
}

// 可选用户列表（项目成员"添加成员"下拉，对所有登录用户开放）
export async function listAssignableUsers(): Promise<{ userId: string; username: string; displayName: string }[]> {
  return (await http.get('/api/projects/assignable_users')) || []
}