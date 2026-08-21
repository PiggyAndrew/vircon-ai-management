import type { Project } from '../workPackages'
import { projects } from './data'
import { users, projectMembers } from './admin'

const delay = (ms = 200) => new Promise((r) => setTimeout(r, ms))
const now = () => new Date().toISOString()
const byId = (id: number) => projects.find((p) => p.id === id)

let seq = 100

// 附带成员显示名（头像栈/成员列使用）
function withMembers(p: Project): Project {
  const rec = projectMembers.find((x) => x.projectId === p.id)
  return {
    ...p,
    members: (rec?.members || []).map((m) => ({
      userId: m.userId,
      displayName: users.find((u) => u.id === m.userId)?.displayName ?? m.userId,
      roleName: m.roleNames?.join('、') ?? ''
    }))
  }
}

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
  fromTemplateId?: number // 从模板复制
}

export async function listProjects(): Promise<Project[]> {
  await delay()
  return projects.map(withMembers)
}

export async function getProject(id: number): Promise<Project> {
  await delay(50)
  const p = byId(id)
  if (!p) throw new Error('项目不存在')
  return withMembers({ ...p })
}

export async function createProject(input: CreateProjectInput): Promise<Project> {
  await delay()
  if (projects.some((p) => p.identifier === input.identifier)) {
    throw new Error('项目标识已存在')
  }
  const p: Project = {
    id: ++seq,
    identifier: input.identifier,
    name: input.name,
    description: input.description,
    parentId: input.parentId,
    statusId: input.statusId ?? 1,
    startDate: input.startDate,
    dueDate: input.dueDate,
    isTemplate: input.isTemplate ?? false,
    lifecyclePhaseId: input.lifecyclePhaseId,
    clientName: input.clientName,
    members: [],
    createdAt: now()
  }
  projects.push(p)
  return { ...p }
}

export async function updateProject(id: number, patch: Partial<Project>): Promise<Project> {
  await delay()
  const p = byId(id)
  if (!p) throw new Error('项目不存在')
  Object.assign(p, patch)
  return { ...p }
}

export async function deleteProject(id: number): Promise<void> {
  await delay()
  const idx = projects.findIndex((p) => p.id === id)
  if (idx >= 0) projects.splice(idx, 1)
}
