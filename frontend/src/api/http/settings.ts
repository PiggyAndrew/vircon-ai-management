import http from './httpClient'
import type {
  WorkPackageType,
  WpStatus,
  WpPriority,
  WpVersion,
  WpCategory,
  WorkflowTransition,
  CustomFieldDef,
  ProjectStatusDef,
  ProjectLifecyclePhase
} from '../workPackages'

// ---- 类型 ----
export async function listTypes(): Promise<WorkPackageType[]> {
  return (await http.get('/api/work_package_types')) || []
}
export async function addType(t: Omit<WorkPackageType, 'id'>): Promise<WorkPackageType> {
  return await http.post('/api/work_package_types', t)
}

// ---- 状态 ----
export async function listStatuses(): Promise<WpStatus[]> {
  return (await http.get('/api/statuses')) || []
}
export async function addStatus(s: Omit<WpStatus, 'id'>): Promise<WpStatus> {
  return await http.post('/api/statuses', s)
}
export async function updateStatus(id: number, patch: Partial<WpStatus>): Promise<WpStatus> {
  return await http.put(`/api/statuses/${id}`, patch)
}

// ---- 优先级 ----
export async function listPriorities(): Promise<WpPriority[]> {
  return (await http.get('/api/priorities')) || []
}

// ---- 版本 ----
export async function listVersions(projectId?: number): Promise<WpVersion[]> {
  return (await http.get('/api/versions', { params: { projectId } })) || []
}
export async function addVersion(v: Omit<WpVersion, 'id'>): Promise<WpVersion> {
  return await http.post('/api/versions', v)
}

// ---- 类别 ----
export async function listCategories(projectId?: number): Promise<WpCategory[]> {
  return (await http.get('/api/categories', { params: { projectId } })) || []
}
export async function addCategory(c: Omit<WpCategory, 'id'>): Promise<WpCategory> {
  return await http.post('/api/categories', c)
}

// ---- 工作流流转 ----
export async function listTransitions(): Promise<WorkflowTransition[]> {
  return (await http.get('/api/workflows')) || []
}
export async function setTransitions(list: Omit<WorkflowTransition, 'id'>[]): Promise<WorkflowTransition[]> {
  return (await http.put('/api/workflows', { transitions: list })) || []
}

// ---- 自定义字段 ----
export async function listCustomFields(): Promise<CustomFieldDef[]> {
  return (await http.get('/api/custom_fields')) || []
}
export async function addCustomField(f: Omit<CustomFieldDef, 'id'>): Promise<CustomFieldDef> {
  return await http.post('/api/custom_fields', f)
}

// ---- 项目状态 / 生命周期 ----
export async function listProjectStatuses(): Promise<ProjectStatusDef[]> {
  return (await http.get('/api/projects/statuses')) || []
}
export async function listLifecyclePhases(): Promise<ProjectLifecyclePhase[]> {
  return (await http.get('/api/projects/lifecycle_phases')) || []
}

// ---- 项目模块 ----
export interface ProjectModuleDef {
  key: string
  name: string
  isDefault: boolean
}
export async function listModules(): Promise<ProjectModuleDef[]> {
  return (await http.get('/api/projects/modules')) || []
}