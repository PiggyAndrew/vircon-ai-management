import http from './http'
import { mockTasks, createMockTask, updateMockTask, assignMockTask, changeMockTaskStatus } from './mock'

const useMock = import.meta.env.VITE_USE_MOCK === 'true'

export type TaskStatusName = 'Todo' | 'InProgress' | 'Review' | 'Done' | 'Blocked'
export type TaskStatusCode = 0 | 1 | 2 | 3 | 4

export interface TaskStatusMeta {
  code: TaskStatusCode
  label: string
  tagType: 'info' | 'primary' | 'warning' | 'success' | 'danger'
}

export const TASK_STATUS: Record<TaskStatusName, TaskStatusMeta> = {
  Todo: { code: 0, label: '待处理', tagType: 'info' },
  InProgress: { code: 1, label: '进行中', tagType: 'primary' },
  Review: { code: 2, label: '待复核', tagType: 'warning' },
  Done: { code: 3, label: '已完成', tagType: 'success' },
  Blocked: { code: 4, label: '受阻', tagType: 'danger' }
}

/** 与后端 TaskStateMachine 一致的状态流转表 */
export const TASK_TRANSITIONS: Record<TaskStatusName, readonly TaskStatusName[]> = {
  Todo: ['InProgress', 'Blocked'],
  InProgress: ['Review', 'Blocked'],
  Review: ['Done', 'Blocked'],
  Done: ['Blocked'],
  Blocked: ['Todo', 'InProgress', 'Review', 'Done']
}

export function canTransition(from: TaskStatusName, to: TaskStatusName): boolean {
  return TASK_TRANSITIONS[from].includes(to)
}

function isTaskStatusName(v: string): v is TaskStatusName {
  return Object.prototype.hasOwnProperty.call(TASK_STATUS, v)
}

/** 状态解析：数字 code 反查名称；数字非法回退 statusName；均非法兜底 'Todo' */
export function resolveTaskStatus(task: { taskStatus: number; statusName: string }): TaskStatusName {
  for (const [name, meta] of Object.entries(TASK_STATUS) as [TaskStatusName, TaskStatusMeta][]) {
    if (meta.code === task.taskStatus) return name
  }
  return isTaskStatusName(task.statusName) ? task.statusName : 'Todo'
}

export interface SlaInfo {
  remainingMs: number
  overdue: boolean
  days: number
  hours: number
  text: string
}

/** SLA 倒计时（now 可注入，便于测试）。text：'剩 2天3小时' / '逾期 1天0小时' / '剩 45分钟' / '—' */
export function slaInfo(deadline: string, now: number = Date.now()): SlaInfo {
  const dl = new Date(deadline).getTime()
  if (Number.isNaN(dl)) {
    return { remainingMs: 0, overdue: false, days: 0, hours: 0, text: '—' }
  }
  const diff = dl - now
  const overdue = diff < 0
  const absMs = Math.abs(diff)
  const days = Math.floor(absMs / 86400000)
  const hours = Math.floor((absMs % 86400000) / 3600000)
  const minutes = Math.floor((absMs % 3600000) / 60000)
  let text: string
  if (absMs < 3600000) {
    text = `${overdue ? '逾期' : '剩'} ${minutes}分钟`
  } else {
    text = `${overdue ? '逾期' : '剩'} ${days}天${hours}小时`
  }
  return { remainingMs: diff, overdue, days, hours, text }
}

export interface TaskProjectBrief {
  projectId: number
  code: string
  name: string
}

export interface TaskCardDto {
  id: number
  projectId: number
  title: string
  description: string | null
  stdHours: number
  assignedToId: string | null
  assigneeName: string | null
  /** 0=Todo 1=InProgress 2=Review 3=Done 4=Blocked */
  taskStatus: number
  statusName: string
  slaDeadline: string
  docReadinessGateOk: boolean
  /** 创建时齐备度当时值（0-100） */
  readinessAtCreation: number | null
  createdAt: string
  isOverdue: boolean
  project: TaskProjectBrief
}

export interface TaskQuery {
  projectId?: number
  /** 注意：查询参数名是 assigneeId（不是 assignedToId） */
  assigneeId?: string
  status?: number | string
}

export interface CreateTaskRequest {
  projectId: number
  title: string
  description?: string
  stdHours: number
  slaDeadline: string
}

export type UpdateTaskRequest = Partial<CreateTaskRequest>

export async function getTasks(query?: TaskQuery): Promise<TaskCardDto[]> {
  if (useMock) return mockTasks(query)
  return http.get('/tasks', { params: query }) as Promise<TaskCardDto[]>
}

export async function createTask(request: CreateTaskRequest): Promise<TaskCardDto> {
  if (useMock) return createMockTask(request)
  return http.post('/tasks', request) as Promise<TaskCardDto>
}

export async function updateTask(id: number, request: UpdateTaskRequest): Promise<TaskCardDto> {
  if (useMock) return updateMockTask(id, request)
  return http.put(`/tasks/${id}`, request) as Promise<TaskCardDto>
}

export async function assignTask(id: number, assigneeId: string): Promise<TaskCardDto> {
  if (useMock) return assignMockTask(id, assigneeId)
  return http.post(`/tasks/${id}/assign`, { assigneeId }) as Promise<TaskCardDto>
}

export async function changeTaskStatus(id: number, status: number | string): Promise<TaskCardDto> {
  if (useMock) return changeMockTaskStatus(id, status)
  return http.post(`/tasks/${id}/status`, { status }) as Promise<TaskCardDto>
}
