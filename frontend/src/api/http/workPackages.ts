import http from './httpClient'
import type { WorkPackage, WorkPackageQuery, TimeEntry, WikiPage, WorkflowTransition } from '../workPackages'

// 本地缓存的工作流流转（同步计算 allowedNextStatuses，避免视图改异步）
let transitionsCache: WorkflowTransition[] | null = null
let transitionsLoading: Promise<WorkflowTransition[]> | null = null

async function ensureTransitions(): Promise<WorkflowTransition[]> {
  if (transitionsCache) return transitionsCache
  if (!transitionsLoading) {
    transitionsLoading = http.get('/api/workflows').then((d: WorkflowTransition[]) => {
      transitionsCache = d || []
      return transitionsCache
    })
  }
  return transitionsLoading
}

// 后端 WorkPackageDto → 前端 WorkPackage 类型（字段对齐，无需转换差异时直接透传）
const toWorkPackage = (dto: any): WorkPackage => ({ ...dto })

export async function listWorkPackages(query: WorkPackageQuery = {}): Promise<WorkPackage[]> {
  const data = await http.get('/api/work_packages', { params: query })
  return (data || []).map(toWorkPackage)
}

export async function getWorkPackage(id: number): Promise<WorkPackage> {
  return toWorkPackage(await http.get(`/api/work_packages/${id}`))
}

export async function createWorkPackage(input: any, _currentUserId = ''): Promise<WorkPackage> {
  return toWorkPackage(await http.post('/api/work_packages', input))
}

export async function updateWorkPackage(id: number, patch: Partial<WorkPackage>): Promise<WorkPackage> {
  return toWorkPackage(await http.put(`/api/work_packages/${id}`, patch))
}

export async function deleteWorkPackage(id: number): Promise<void> {
  await http.delete(`/api/work_packages/${id}`)
}

export async function changeWorkPackageStatus(id: number, statusId: number): Promise<WorkPackage> {
  return toWorkPackage(await http.put(`/api/work_packages/${id}/status`, { statusId }))
}

export async function assignWorkPackage(id: number, assigneeId?: string): Promise<WorkPackage> {
  return toWorkPackage(await http.put(`/api/work_packages/${id}/assignee`, { assigneeId: assigneeId || null }))
}

// 设置责任人（OpenProject responsible，对齐官方）
export async function setResponsible(id: number, responsibleId?: string | null): Promise<WorkPackage> {
  return toWorkPackage(await http.put(`/api/work_packages/${id}/responsible`, { responsibleId: responsibleId || null }))
}

// 评论 / 活动
export async function addComment(id: number, note: string): Promise<any> {
  return await http.post(`/api/work_packages/${id}/journals`, { note })
}
export async function listJournals(id: number): Promise<any[]> {
  return (await http.get(`/api/work_packages/${id}/journals`)) || []
}

export async function toggleWatcher(id: number, _userId = ''): Promise<string[]> {
  const data = await http.post(`/api/work_packages/${id}/watch`)
  return data || []
}

// 按状态查允许流转的目标状态（同步：基于缓存的工作流流转规则）
export function allowedNextStatuses(statusId: number, roleName?: string): number[] {
  const list = transitionsCache || []
  return list
    .filter((t) => t.fromStatusId === statusId && (!t.roleName || t.roleName === roleName))
    .map((t) => t.toStatusId)
}

// 预热工作流缓存（应用启动或页面加载时调用一次）
export function preloadTransitions(): Promise<WorkflowTransition[]> {
  return ensureTransitions()
}

// 成员（后端无全局成员接口：聚合所有项目的项目成员，按 userId 去重）
export async function listMembers(): Promise<{ userId: string; displayName: string; roleName: string }[]> {
  const projects = (await http.get('/api/projects')) || []
  const map = new Map<string, { userId: string; displayName: string; roleName: string }>()
  for (const p of projects) {
    const members = p.members || []
    for (const m of members) {
      if (!map.has(m.userId)) {
        map.set(m.userId, {
          userId: m.userId,
          displayName: m.userDisplayName || m.userId,
          roleName: (m.roleNames || [])[0] || ''
        })
      }
    }
  }
  return [...map.values()]
}

// 成员名（assigneeName 组装用）
export async function memberName(userId: string): Promise<string | undefined> {
  if (!userId) return undefined
  const list = await listMembers()
  return list.find((m) => m.userId === userId)?.displayName
}

// ---------- 时间追踪 ----------
export async function listTimeEntries(query: { workPackageId?: number; projectId?: number; userId?: string } = {}): Promise<TimeEntry[]> {
  const data = await http.get('/api/time_entries', { params: query })
  return (data || []).map((d: any) => ({
    id: d.id,
    workPackageId: d.workPackageId,
    projectId: d.projectId,
    userId: d.userId,
    userDisplayName: d.userDisplayName,
    spentOn: d.spentOn,
    hours: d.hours,
    activityId: d.activityId,
    comment: d.comment,
    createdAt: d.createdAt
  }))
}

export async function createTimeEntry(input: any, _currentUserId = ''): Promise<TimeEntry> {
  return await http.post('/api/time_entries', input)
}

export async function deleteTimeEntry(id: number): Promise<void> {
  await http.delete(`/api/time_entries/${id}`)
}

// ---------- Wiki ----------
export async function listWikiPages(projectId: number): Promise<WikiPage[]> {
  const data = await http.get('/api/wiki_pages', { params: { projectId } })
  return (data || []).map((d: any) => ({
    id: d.id,
    projectId: d.projectId,
    title: d.title,
    content: d.content,
    version: d.version,
    authorId: d.authorId,
    updatedAt: d.updatedAt
  }))
}

export async function saveWikiPage(projectId: number, title: string, content: string, id?: number, _authorId = ''): Promise<WikiPage> {
  const body = { title, content }
  if (id !== undefined) return await http.put(`/api/wiki_pages/${id}`, body)
  return await http.post('/api/wiki_pages', body, { params: { projectId } })
}