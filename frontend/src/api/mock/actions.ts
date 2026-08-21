import type {
  WorkPackage,
  WorkPackageQuery,
  TimeEntry,
  WikiPage,
  AiAgentRun
} from '../workPackages'
import {
  workPackages,
  timeEntries,
  wikiPages,
  aiRuns,
  projects,
  statuses,
  types,
  versions,
  categories,
  transitions
} from './data'

// ---- 简单 ID 生成 ----
let seq = { wp: 1000, te: 1000, wiki: 1000, run: 1000 }

const now = () => new Date().toISOString()
const delay = (ms = 200) => new Promise((r) => setTimeout(r, ms))
const byId = <T extends { id: number }>(list: T[], id: number): T | undefined => list.find((x) => x.id === id)

// 根据状态 id 找名称
export function statusName(id: number): string {
  return byId(statuses, id)?.name ?? '未知'
}
export function typeName(id: number): string {
  return byId(types, id)?.name ?? '未知'
}
export function versionName(id?: number): string {
  return id === undefined ? '' : byId(versions, id)?.name ?? ''
}
export function categoryName(id?: number): string {
  return id === undefined ? '' : byId(categories, id)?.name ?? ''
}
export function projectName(id: number): string {
  return byId(projects, id)?.name ?? ''
}
// 计算某工作包的已记工时（从 timeEntries 聚合）
export function loggedHoursOf(wpId: number): number {
  return timeEntries.filter((t) => t.workPackageId === wpId).reduce((s, t) => s + t.hours, 0)
}

// 可流转的状态（基于 transitions，可选角色）
export function allowedNextStatuses(statusId: number, roleName?: string): number[] {
  return transitions.filter((t) => t.fromStatusId === statusId && (!t.roleName || t.roleName === roleName)).map((t) => t.toStatusId)
}

// ---------- 工作包 CRUD ----------
export async function listWorkPackages(query: WorkPackageQuery = {}): Promise<WorkPackage[]> {
  await delay()
  return workPackages
    .filter((w) => (query.projectId ? w.projectId === query.projectId : true))
    .filter((w) => (query.typeId ? w.typeId === query.typeId : true))
    .filter((w) => (query.statusId ? w.statusId === query.statusId : true))
    .filter((w) => (query.assigneeId ? w.assigneeId === query.assigneeId : true))
    .filter((w) => (query.parentId !== undefined ? w.parentId === query.parentId : true))
    .filter((w) => (query.versionId ? w.versionId === query.versionId : true))
    .filter((w) => (query.search ? w.subject.toLowerCase().includes(query.search.toLowerCase()) : true))
    .slice()
}

export async function getWorkPackage(id: number): Promise<WorkPackage> {
  await delay(50)
  const wp = byId(workPackages, id)
  if (!wp) throw new Error('工作包不存在')
  return { ...wp }
}

export interface CreateWorkPackageInput {
  projectId: number
  typeId: number
  subject: string
  description?: string
  parentId?: number
  statusId?: number
  priorityId?: number
  assigneeId?: string
  startDate?: string
  dueDate?: string
  durationDays?: number
  estimatedHours?: number
  versionId?: number
  categoryId?: number
}

export async function createWorkPackage(input: CreateWorkPackageInput, currentUserId = '2'): Promise<WorkPackage> {
  await delay()
  const t = byId(types, input.typeId)
  const wp: WorkPackage = {
    id: ++seq.wp,
    projectId: input.projectId,
    parentId: input.parentId,
    typeId: input.typeId,
    subject: input.subject,
    description: input.description,
    statusId: input.statusId ?? (t?.isMilestone ? 1 : 1),
    priorityId: input.priorityId ?? 2,
    assigneeId: input.assigneeId,
    assigneeName: input.assigneeId ? memberName(input.assigneeId) : undefined,
    authorId: currentUserId,
    authorName: memberName(currentUserId),
    startDate: input.startDate,
    dueDate: input.dueDate,
    durationDays: input.durationDays,
    estimatedHours: input.estimatedHours,
    loggedHours: 0,
    percentDone: 0,
    versionId: input.versionId,
    categoryId: input.categoryId,
    customValues: [],
    watchers: [],
    journals: [{ userId: currentUserId, userDisplayName: memberName(currentUserId), action: 'create', createdAt: now() }],
    createdAt: now(),
    updatedAt: now()
  }
  workPackages.push(wp)
  return { ...wp }
}

export async function updateWorkPackage(id: number, patch: Partial<WorkPackage>): Promise<WorkPackage> {
  await delay()
  const wp = byId(workPackages, id)
  if (!wp) throw new Error('工作包不存在')
  Object.assign(wp, patch, { updatedAt: now() })
  return { ...wp }
}

export async function deleteWorkPackage(id: number): Promise<void> {
  await delay()
  const idx = workPackages.findIndex((w) => w.id === id)
  if (idx >= 0) workPackages.splice(idx, 1)
}

// 状态变更（带联动：更新工作包 + 自动推进子级完成度）
export async function changeWorkPackageStatus(id: number, statusId: number): Promise<WorkPackage> {
  await delay()
  const wp = byId(workPackages, id)
  if (!wp) throw new Error('工作包不存在')
  if (!allowedNextStatuses(wp.statusId).includes(statusId)) {
    throw new Error(`不允许从「${statusName(wp.statusId)}」流转到「${statusName(statusId)}」`)
  }
  wp.statusId = statusId
  if (statusId === 4) wp.percentDone = 100 // 已完成
  wp.updatedAt = now()
  return { ...wp }
}

// 指派
export async function assignWorkPackage(id: number, assigneeId: string): Promise<WorkPackage> {
  await delay()
  const wp = byId(workPackages, id)
  if (!wp) throw new Error('工作包不存在')
  wp.assigneeId = assigneeId
  wp.assigneeName = assigneeId ? memberName(assigneeId) : undefined
  wp.updatedAt = now()
  return { ...wp }
}

// 关注
export async function toggleWatcher(id: number, userId: string): Promise<WorkPackage> {
  await delay(50)
  const wp = byId(workPackages, id)
  if (!wp) throw new Error('工作包不存在')
  if (wp.watchers.includes(userId)) wp.watchers = wp.watchers.filter((w) => w !== userId)
  else wp.watchers.push(userId)
  return { ...wp }
}

// ---------- 成员 ----------
const members = [
  { userId: '2', displayName: '香港经理', roleName: '项目经理' },
  { userId: '3', displayName: '深圳建模', roleName: '成员' },
  { userId: '5', displayName: '深圳机电', roleName: '成员' }
]
export function memberName(userId: string): string {
  return members.find((m) => m.userId === userId)?.displayName ?? userId
}
export async function listMembers(): Promise<typeof members> {
  await delay(50)
  return members.slice()
}

// ---------- 时间追踪 ----------
export async function listTimeEntries(query: { workPackageId?: number; projectId?: number; userId?: string } = {}): Promise<TimeEntry[]> {
  await delay()
  return timeEntries
    .filter((t) => (query.workPackageId ? t.workPackageId === query.workPackageId : true))
    .filter((t) => (query.projectId ? t.projectId === query.projectId : true))
    .filter((t) => (query.userId ? t.userId === query.userId : true))
    .slice()
}

export interface CreateTimeEntryInput {
  workPackageId: number
  projectId: number
  hours: number
  spentOn: string
  comment?: string
}

export async function createTimeEntry(input: CreateTimeEntryInput, currentUserId = '3'): Promise<TimeEntry> {
  await delay()
  const te: TimeEntry = {
    id: ++seq.te,
    workPackageId: input.workPackageId,
    projectId: input.projectId,
    userId: currentUserId,
    userDisplayName: memberName(currentUserId),
    spentOn: input.spentOn,
    hours: input.hours,
    comment: input.comment,
    createdAt: now()
  }
  timeEntries.push(te)
  // 联动：更新工作包已记工时与进度估算
  const wp = byId(workPackages, input.workPackageId)
  if (wp) {
    wp.loggedHours = loggedHoursOf(wp.id)
    if (wp.estimatedHours && wp.estimatedHours > 0) {
      wp.percentDone = Math.min(100, Math.round((wp.loggedHours / wp.estimatedHours) * 100))
    }
    wp.updatedAt = now()
  }
  return te
}

export async function deleteTimeEntry(id: number): Promise<void> {
  await delay(50)
  const idx = timeEntries.findIndex((t) => t.id === id)
  if (idx >= 0) timeEntries.splice(idx, 1)
}

// ---------- Wiki ----------
export async function listWikiPages(projectId: number): Promise<WikiPage[]> {
  await delay()
  return wikiPages.filter((p) => p.projectId === projectId).slice()
}

export async function saveWikiPage(projectId: number, title: string, content: string, id?: number, currentUserId = '2'): Promise<WikiPage> {
  await delay()
  if (id !== undefined) {
    const p = byId(wikiPages, id)
    if (!p) throw new Error('页面不存在')
    p.title = title
    p.content = content
    p.version += 1
    p.updatedAt = now()
    return { ...p }
  }
  const page: WikiPage = {
    id: ++seq.wiki,
    projectId,
    title,
    content,
    version: 1,
    authorId: currentUserId,
    updatedAt: now()
  }
  wikiPages.push(page)
  return page
}

// ---------- AI 适配（模拟） ----------
export async function runAiAgent(agentName: string, inputSummary: string, outputSummary: string): Promise<AiAgentRun> {
  await delay(600)
  const run: AiAgentRun = {
    id: ++seq.run,
    agentName,
    inputSummary,
    outputSummary,
    status: 'Pending',
    succeeded: true,
    createdAt: now()
  }
  aiRuns.unshift(run)
  return { ...run }
}

export async function confirmAiRun(id: number, decision: 'Confirmed' | 'Rejected'): Promise<void> {
  await delay(100)
  const r = aiRuns.find((x) => x.id === id)
  if (r) r.status = decision
}

export async function listAiRuns(): Promise<AiAgentRun[]> {
  await delay()
  return aiRuns.slice()
}
