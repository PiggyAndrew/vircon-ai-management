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
import { types, statuses, priorities, versions, categories, transitions, customFields, projectStatuses, lifecyclePhases } from './data'

const delay = (ms = 200) => new Promise((r) => setTimeout(r, ms))

// ---- 类型 ----
export async function listTypes(): Promise<WorkPackageType[]> {
  await delay(50)
  return types.slice()
}
export async function addType(t: Omit<WorkPackageType, 'id'>): Promise<WorkPackageType> {
  await delay(50)
  const row: WorkPackageType = { ...t, id: Math.max(0, ...types.map((x) => x.id)) + 1 }
  types.push(row)
  return row
}

// ---- 状态 ----
export async function listStatuses(): Promise<WpStatus[]> {
  await delay(50)
  return statuses.slice()
}
export async function addStatus(s: Omit<WpStatus, 'id'>): Promise<WpStatus> {
  await delay(50)
  const row: WpStatus = { ...s, id: Math.max(0, ...statuses.map((x) => x.id)) + 1 }
  statuses.push(row)
  return row
}
export async function updateStatus(id: number, patch: Partial<WpStatus>): Promise<WpStatus> {
  await delay(50)
  const s = statuses.find((x) => x.id === id)
  if (!s) throw new Error('状态不存在')
  Object.assign(s, patch)
  return s
}

// ---- 优先级 ----
export async function listPriorities(): Promise<WpPriority[]> {
  await delay(50)
  return priorities.slice()
}

// ---- 版本 ----
export async function listVersions(projectId?: number): Promise<WpVersion[]> {
  await delay(50)
  return versions.filter((v) => (projectId ? v.projectId === projectId : true)).slice()
}
export async function addVersion(v: Omit<WpVersion, 'id'>): Promise<WpVersion> {
  await delay(50)
  const row: WpVersion = { ...v, id: Math.max(0, ...versions.map((x) => x.id)) + 1 }
  versions.push(row)
  return row
}

// ---- 类别 ----
export async function listCategories(projectId?: number): Promise<WpCategory[]> {
  await delay(50)
  return categories.filter((c) => (projectId ? c.projectId === projectId : true)).slice()
}
export async function addCategory(c: Omit<WpCategory, 'id'>): Promise<WpCategory> {
  await delay(50)
  const row: WpCategory = { ...c, id: Math.max(0, ...categories.map((x) => x.id)) + 1 }
  categories.push(row)
  return row
}

// ---- 工作流流转 ----
export async function listTransitions(): Promise<WorkflowTransition[]> {
  await delay(50)
  return transitions.slice()
}
export async function setTransitions(list: Omit<WorkflowTransition, 'id'>[]): Promise<WorkflowTransition[]> {
  await delay()
  transitions.length = 0
  list.forEach((t, i) => transitions.push({ ...t, id: i + 1 }))
  return transitions.slice()
}

// ---- 自定义字段 ----
export async function listCustomFields(): Promise<CustomFieldDef[]> {
  await delay(50)
  return customFields.slice()
}
export async function addCustomField(f: Omit<CustomFieldDef, 'id'>): Promise<CustomFieldDef> {
  await delay(50)
  const row: CustomFieldDef = { ...f, id: Math.max(0, ...customFields.map((x) => x.id)) + 1 }
  customFields.push(row)
  return row
}

// ---- 项目状态 / 生命周期 ----
export async function listProjectStatuses(): Promise<ProjectStatusDef[]> {
  await delay(50)
  return projectStatuses.slice()
}
export async function listLifecyclePhases(): Promise<ProjectLifecyclePhase[]> {
  await delay(50)
  return lifecyclePhases.slice()
}
