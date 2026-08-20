import http from './http'
import { mockProjects, createMockProject, updateMockProject } from './mock'

// Agent1 的 /api/projects 尚未合入（契约 §6 已定义）。合入后删除本常量与 || 分支即切真实接口。
const PROJECTS_API_PENDING = true

const useMock = import.meta.env.VITE_USE_MOCK === 'true' || PROJECTS_API_PENDING

export type ProjectStatus = '准备' | '建模' | '碰撞' | '竣工' | '交付'

export const PROJECT_STATUSES: readonly ProjectStatus[] = ['准备', '建模', '碰撞', '竣工', '交付']

export interface ProjectDto {
  id: number
  code: string
  name: string
  clientName: string
  /** 后端 DTO 未定：数字枚举 0-4 或中文字符串（dashboard 侧为中文字符串），展示前统一走 normalizeProjectStatus */
  status: string | number
  startDate: string | null
  endDate: string | null
  createdAt: string
}

export interface CreateProjectRequest {
  code: string
  name: string
  clientName: string
  status: ProjectStatus
  startDate?: string
  endDate?: string
}

export type UpdateProjectRequest = Partial<CreateProjectRequest>

/** 状态归一化：数字索引 → 中文；中文原样；未知值兜底 '准备'（tag 永不崩） */
export function normalizeProjectStatus(status: string | number): ProjectStatus {
  if (typeof status === 'number') {
    const byIndex = PROJECT_STATUSES[status]
    return byIndex ?? '准备'
  }
  return (PROJECT_STATUSES as readonly string[]).includes(status) ? (status as ProjectStatus) : '准备'
}

export function projectStatusTagType(status: string | number): 'info' | 'primary' | 'warning' | 'success' {
  switch (normalizeProjectStatus(status)) {
    case '准备':
      return 'info'
    case '建模':
      return 'primary'
    case '碰撞':
      return 'warning'
    case '竣工':
    case '交付':
      return 'success'
  }
}

export async function getProjects(): Promise<ProjectDto[]> {
  if (useMock) return mockProjects()
  return http.get('/projects') as Promise<ProjectDto[]>
}

export async function createProject(request: CreateProjectRequest): Promise<ProjectDto> {
  if (useMock) return createMockProject(request)
  return http.post('/projects', request) as Promise<ProjectDto>
}

export async function updateProject(id: number, request: UpdateProjectRequest): Promise<ProjectDto> {
  if (useMock) return updateMockProject(id, request)
  return http.put(`/projects/${id}`, request) as Promise<ProjectDto>
}
