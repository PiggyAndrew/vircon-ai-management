import type { AuthResult } from './auth'
import type { DashboardOverview } from './dashboard'
import type { OrderDto, OrderSyncResult } from './orders'
import type { TimesheetDto, TimesheetQuery, CreateTimesheetRequest } from './timesheets'
import type { MonthlyReport } from './reports'
import type { ProjectDto, CreateProjectRequest, UpdateProjectRequest } from './projects'
import type {
  TaskCardDto,
  TaskQuery,
  CreateTaskRequest,
  UpdateTaskRequest
} from './tasks'
import type { DocumentDto, ProjectReadiness, UploadDocumentParams } from './documents'
import type { MemberDto } from './members'
// 复用 tasks/documents 的领域规则（函数体内延迟访问，模块间循环安全）
import { canTransition, resolveTaskStatus } from './tasks'
import { isAllowedDocFile } from './documents'

const users: Record<string, { password: string; token: string; user: AuthResult['user'] }> = {
  admin: {
    password: 'Passw0rd!',
    token: 'mock-token-admin',
    user: { userId: '1', username: 'admin', displayName: '管理员', role: 'CompanyAdmin', teamId: null }
  },
  hk1: {
    password: 'Passw0rd!',
    token: 'mock-token-hk1',
    user: { userId: '2', username: 'hk1', displayName: '香港经理', role: 'HkManager', teamId: 1 }
  },
  sz1: {
    password: 'Passw0rd!',
    token: 'mock-token-sz1',
    user: { userId: '3', username: 'sz1', displayName: '深圳建模', role: 'SzMember', teamId: 2 }
  },
  client: {
    password: 'Passw0rd!',
    token: 'mock-token-client',
    user: { userId: '4', username: 'client', displayName: '甲方只读', role: 'ClientViewer', teamId: null }
  }
}

export async function mockLogin(username: string, password: string): Promise<AuthResult> {
  const u = users[username]
  if (!u || u.password !== password) {
    throw new Error('用户名或密码错误')
  }
  return Promise.resolve({ token: u.token, user: u.user })
}

export async function mockOverview(): Promise<DashboardOverview> {
  return {
    summary: { totalTasks: 46, inProgress: 12, done: 24, doneThisWeek: 9, overdue: 6 },
    matrix: {
      projects: [
        { projectId: 1, code: 'DEMO-001', name: '示例项目', clientName: '示例甲方', status: '准备' },
        { projectId: 2, code: 'DEMO-002', name: '商业综合体', clientName: '某置业', status: '建模' },
        { projectId: 3, code: 'DEMO-003', name: '住宅小区', clientName: '某地产', status: '碰撞' }
      ],
      rows: [
        {
          teamId: 1,
          teamName: 'HK-01',
          kind: 'HK',
          pairTeamId: 2,
          cells: [
            { projectId: 1, taskCount: 10, doneCount: 9, completionRate: 90, overdueCount: 0, rating: 'Green' },
            { projectId: 2, taskCount: 8, doneCount: 5, completionRate: 62.5, overdueCount: 1, rating: 'Yellow' },
            { projectId: 3, taskCount: 6, doneCount: 2, completionRate: 33.33, overdueCount: 3, rating: 'Red' }
          ]
        },
        {
          teamId: 2,
          teamName: 'SZ-01',
          kind: 'SZ',
          pairTeamId: 1,
          cells: [
            { projectId: 1, taskCount: 8, doneCount: 6, completionRate: 75, overdueCount: 0, rating: 'Yellow' },
            { projectId: 2, taskCount: 10, doneCount: 2, completionRate: 20, overdueCount: 2, rating: 'Yellow' },
            { projectId: 3, taskCount: 4, doneCount: 0, completionRate: 0, overdueCount: 0, rating: 'Red' }
          ]
        }
      ]
    },
    generatedAt: new Date().toISOString()
  }
}

const mockOrderRows: OrderDto[] = [
  { id: 1, orderCode: 'ORD-2026-001', projectCode: 'DEMO-001', projectName: '示例项目', phaseName: '一期打款', amount: 300000, paymentStatus: '已收', dueDate: '2026-07-01T00:00:00Z', syncedAt: '2026-08-19T10:00:00Z' },
  { id: 2, orderCode: 'ORD-2026-001', projectCode: 'DEMO-001', projectName: '示例项目', phaseName: '二期打款', amount: 300000, paymentStatus: '未收', dueDate: '2026-09-10T00:00:00Z', syncedAt: '2026-08-19T10:00:00Z' },
  { id: 3, orderCode: 'ORD-2026-002', projectCode: 'DEMO-002', projectName: '商业综合体', phaseName: '模型交付款', amount: 150000, paymentStatus: '未收', dueDate: '2026-10-05T00:00:00Z', syncedAt: '2026-08-19T10:00:00Z' },
  { id: 4, orderCode: 'ORD-2026-003', projectCode: 'DEMO-003', projectName: '住宅小区', phaseName: '首期款', amount: 100000, paymentStatus: '逾期', dueDate: '2026-08-01T00:00:00Z', syncedAt: '2026-08-19T10:00:00Z' }
]

export async function mockOrders(projectCode?: string): Promise<OrderDto[]> {
  const rows = projectCode ? mockOrderRows.filter((o) => o.projectCode === projectCode) : mockOrderRows
  return Promise.resolve(rows)
}

export async function mockSyncOrders(): Promise<OrderSyncResult> {
  return Promise.resolve({ inserted: 2, updated: 1, unmatched: 1, syncedAt: new Date().toISOString(), mock: true })
}

const mockTimesheetRows: TimesheetDto[] = [
  { id: 1, userId: '2', userDisplayName: '香港经理', projectId: 1, projectCode: 'DEMO-001', projectName: '示例项目', taskId: null, workDate: '2026-08-18T00:00:00Z', hours: 8, note: '图纸复核' },
  { id: 2, userId: '3', userDisplayName: '深圳建模', projectId: 1, projectCode: 'DEMO-001', projectName: '示例项目', taskId: null, workDate: '2026-08-18T00:00:00Z', hours: 8, note: '建筑模型' },
  { id: 3, userId: '3', userDisplayName: '深圳建模', projectId: 2, projectCode: 'DEMO-002', projectName: '商业综合体', taskId: null, workDate: '2026-08-17T00:00:00Z', hours: 6, note: '' }
]

export async function mockTimesheets(query?: TimesheetQuery): Promise<TimesheetDto[]> {
  let rows = mockTimesheetRows
  if (query?.projectId) rows = rows.filter((t) => t.projectId === query.projectId)
  if (query?.from) rows = rows.filter((t) => t.workDate >= query.from!)
  if (query?.to) rows = rows.filter((t) => t.workDate <= query.to!)
  return Promise.resolve(rows)
}

export async function createMockTimesheet(request: CreateTimesheetRequest): Promise<TimesheetDto> {
  return Promise.resolve({
    id: mockTimesheetRows.length + 1,
    userId: '3',
    userDisplayName: '深圳建模',
    projectId: request.projectId,
    projectCode: 'DEMO-001',
    projectName: '示例项目',
    taskId: request.taskId ?? null,
    workDate: request.workDate,
    hours: request.hours,
    note: request.note
  })
}

export async function mockMonthlyReport(year: number, month: number): Promise<MonthlyReport> {
  const days = new Date(year, month, 0).getDate()
  const dailyCompleted = Array.from({ length: days }, (_, i) => ({
    date: `${year}-${String(month).padStart(2, '0')}-${String(i + 1).padStart(2, '0')}`,
    completed: (i * 7) % 5
  }))
  return Promise.resolve({
    year,
    month,
    totalTasks: 30,
    completedTasks: 18,
    overdueCount: 5,
    standardHours: 420,
    actualHours: 356,
    byTeam: [
      { teamId: 1, teamName: 'HK-01', completedTasks: 10, standardHours: 210, actualHours: 180, overdueCount: 2 },
      { teamId: 2, teamName: 'SZ-01', completedTasks: 8, standardHours: 210, actualHours: 176, overdueCount: 3 }
    ],
    dailyCompleted
  })
}

function hoursFromNow(hours: number): string {
  return new Date(Date.now() + hours * 3600000).toISOString()
}

function daysAgo(days: number): string {
  return new Date(Date.now() - days * 86400000).toISOString()
}

function delay(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms))
}

/* ===== members（后端无 GET /api/users，MEMBERS_API_PENDING 强制走此段） ===== */

const mockMemberRows: MemberDto[] = [
  { userId: '2', displayName: '香港经理', role: 'HkManager', teamId: 1 },
  { userId: '3', displayName: '深圳建模', role: 'SzMember', teamId: 2 },
  { userId: '5', displayName: '深圳机电', role: 'SzMember', teamId: 2 }
]

export async function mockMembers(role?: string): Promise<MemberDto[]> {
  return Promise.resolve(role ? mockMemberRows.filter((m) => m.role === role) : mockMemberRows.slice())
}

/* ===== projects（/api/projects 未就绪，PROJECTS_API_PENDING 强制走此段） ===== */

const mockProjectRows: ProjectDto[] = [
  { id: 1, code: 'DEMO-001', name: '示例项目', clientName: '示例甲方', status: '准备', startDate: '2026-06-01T00:00:00Z', endDate: null, createdAt: '2026-06-01T08:00:00Z' },
  { id: 2, code: 'DEMO-002', name: '商业综合体', clientName: '某置业', status: '建模', startDate: '2026-05-10T00:00:00Z', endDate: '2026-12-31T00:00:00Z', createdAt: '2026-05-10T08:00:00Z' },
  { id: 3, code: 'DEMO-003', name: '住宅小区', clientName: '某地产', status: '碰撞', startDate: '2026-04-01T00:00:00Z', endDate: null, createdAt: '2026-04-01T08:00:00Z' }
]

let mockProjectIdSeq = 100

export async function mockProjects(): Promise<ProjectDto[]> {
  return Promise.resolve(mockProjectRows.slice())
}

export async function createMockProject(request: CreateProjectRequest): Promise<ProjectDto> {
  if (mockProjectRows.some((p) => p.code === request.code)) {
    throw new Error('项目编码已存在')
  }
  const row: ProjectDto = {
    id: ++mockProjectIdSeq,
    code: request.code,
    name: request.name,
    clientName: request.clientName,
    status: request.status,
    startDate: request.startDate || null,
    endDate: request.endDate || null,
    createdAt: new Date().toISOString()
  }
  mockProjectRows.push(row)
  return Promise.resolve(row)
}

export async function updateMockProject(id: number, request: UpdateProjectRequest): Promise<ProjectDto> {
  const row = mockProjectRows.find((p) => p.id === id)
  if (!row) throw new Error('项目不存在')
  if (request.code && request.code !== row.code && mockProjectRows.some((p) => p.code === request.code)) {
    throw new Error('项目编码已存在')
  }
  Object.assign(row, {
    code: request.code ?? row.code,
    name: request.name ?? row.name,
    clientName: request.clientName ?? row.clientName,
    status: request.status ?? row.status,
    startDate: request.startDate !== undefined ? request.startDate || null : row.startDate,
    endDate: request.endDate !== undefined ? request.endDate || null : row.endDate
  })
  return Promise.resolve(row)
}

/* ===== tasks ===== */

function projectBriefOf(projectId: number): TaskCardDto['project'] {
  const p = mockProjectRows.find((row) => row.id === projectId)
  return { projectId, code: p?.code ?? `P-${projectId}`, name: p?.name ?? '未知项目' }
}

function deriveTask(task: Omit<TaskCardDto, 'isOverdue' | 'project'>): TaskCardDto {
  return {
    ...task,
    project: projectBriefOf(task.projectId),
    isOverdue: new Date(task.slaDeadline).getTime() < Date.now() && task.taskStatus !== 3
  }
}

const mockTaskRows: TaskCardDto[] = [
  deriveTask({ id: 1, projectId: 1, title: '建筑模型初稿', description: '首层至标准层建模', stdHours: 16, assignedToId: '3', assigneeName: '深圳建模', taskStatus: 1, statusName: 'InProgress', slaDeadline: hoursFromNow(30), docReadinessGateOk: true, readinessAtCreation: 100, createdAt: daysAgo(5) }),
  deriveTask({ id: 2, projectId: 1, title: '结构图纸复核', description: null, stdHours: 8, assignedToId: null, assigneeName: null, taskStatus: 0, statusName: 'Todo', slaDeadline: hoursFromNow(72), docReadinessGateOk: true, readinessAtCreation: 100, createdAt: daysAgo(3) }),
  deriveTask({ id: 3, projectId: 2, title: '机电管线综合', description: '风管/桥架避让', stdHours: 24, assignedToId: '5', assigneeName: '深圳机电', taskStatus: 1, statusName: 'InProgress', slaDeadline: hoursFromNow(-6), docReadinessGateOk: false, readinessAtCreation: 88, createdAt: daysAgo(8) }),
  deriveTask({ id: 4, projectId: 2, title: '碰撞检查报告', description: null, stdHours: 12, assignedToId: '3', assigneeName: '深圳建模', taskStatus: 2, statusName: 'Review', slaDeadline: hoursFromNow(50), docReadinessGateOk: false, readinessAtCreation: 88, createdAt: daysAgo(6) }),
  deriveTask({ id: 5, projectId: 3, title: '竣工图整理', description: null, stdHours: 20, assignedToId: '5', assigneeName: '深圳机电', taskStatus: 3, statusName: 'Done', slaDeadline: hoursFromNow(-100), docReadinessGateOk: false, readinessAtCreation: 60, createdAt: daysAgo(20) }),
  deriveTask({ id: 6, projectId: 3, title: '规范文档补录', description: null, stdHours: 4, assignedToId: null, assigneeName: null, taskStatus: 0, statusName: 'Todo', slaDeadline: hoursFromNow(10), docReadinessGateOk: false, readinessAtCreation: 60, createdAt: daysAgo(2) }),
  deriveTask({ id: 7, projectId: 1, title: '模型轻量化', description: '等待甲方提供最新版本图纸', stdHours: 6, assignedToId: '3', assigneeName: '深圳建模', taskStatus: 4, statusName: 'Blocked', slaDeadline: hoursFromNow(-2), docReadinessGateOk: true, readinessAtCreation: 100, createdAt: daysAgo(10) }),
  deriveTask({ id: 8, projectId: 2, title: '图纸版本更新', description: null, stdHours: 10, assignedToId: '5', assigneeName: '深圳机电', taskStatus: 1, statusName: 'InProgress', slaDeadline: hoursFromNow(120), docReadinessGateOk: false, readinessAtCreation: 88, createdAt: daysAgo(1) })
]

let mockTaskIdSeq = 100

export async function mockTasks(query?: TaskQuery): Promise<TaskCardDto[]> {
  let rows = mockTaskRows.slice()
  if (query?.projectId) rows = rows.filter((t) => t.projectId === query.projectId)
  if (query?.assigneeId) rows = rows.filter((t) => t.assignedToId === query.assigneeId)
  if (query?.status !== undefined && query.status !== '') {
    const status = query.status
    rows = typeof status === 'number'
      ? rows.filter((t) => t.taskStatus === status)
      : rows.filter((t) => t.statusName.toLowerCase() === String(status).toLowerCase())
  }
  return Promise.resolve(rows)
}

export async function createMockTask(request: CreateTaskRequest): Promise<TaskCardDto> {
  const readiness = mockReadinessData[request.projectId]
  if (readiness && readiness.readiness < 95) {
    throw new Error('资料齐备度未达95%，禁止派单')
  }
  const row = deriveTask({
    id: ++mockTaskIdSeq,
    projectId: request.projectId,
    title: request.title,
    description: request.description || null,
    stdHours: request.stdHours,
    assignedToId: null,
    assigneeName: null,
    taskStatus: 0,
    statusName: 'Todo',
    slaDeadline: request.slaDeadline,
    docReadinessGateOk: true,
    readinessAtCreation: readiness ? readiness.readiness : null,
    createdAt: new Date().toISOString()
  })
  mockTaskRows.push(row)
  return Promise.resolve(row)
}

export async function updateMockTask(id: number, request: UpdateTaskRequest): Promise<TaskCardDto> {
  const row = mockTaskRows.find((t) => t.id === id)
  if (!row) throw new Error('任务不存在')
  if (request.title !== undefined) row.title = request.title
  if (request.description !== undefined) row.description = request.description || null
  if (request.stdHours !== undefined) row.stdHours = request.stdHours
  if (request.slaDeadline !== undefined) {
    row.slaDeadline = request.slaDeadline
    row.isOverdue = new Date(request.slaDeadline).getTime() < Date.now() && row.taskStatus !== 3
  }
  return Promise.resolve(row)
}

export async function assignMockTask(id: number, assigneeId: string): Promise<TaskCardDto> {
  const row = mockTaskRows.find((t) => t.id === id)
  if (!row) throw new Error('任务不存在')
  const member = mockMemberRows.find((m) => m.userId === assigneeId)
  if (!member || member.role !== 'SzMember') {
    throw new Error('执行人必须是深圳团队角色（SzMember）')
  }
  row.assignedToId = member.userId
  row.assigneeName = member.displayName
  return Promise.resolve(row)
}

export async function changeMockTaskStatus(id: number, status: number | string): Promise<TaskCardDto> {
  const row = mockTaskRows.find((t) => t.id === id)
  if (!row) throw new Error('任务不存在')
  const target = resolveTaskStatus({ taskStatus: typeof status === 'number' ? status : Number.NaN, statusName: String(status) })
  const current = resolveTaskStatus(row)
  if (!canTransition(current, target)) {
    throw new Error(`非法状态流转：${current} → ${target} 不允许`)
  }
  row.taskStatus = { Todo: 0, InProgress: 1, Review: 2, Done: 3, Blocked: 4 }[target]
  row.statusName = target
  row.isOverdue = new Date(row.slaDeadline).getTime() < Date.now() && row.taskStatus !== 3
  return Promise.resolve(row)
}

/* ===== documents ===== */

const DOC_TYPE_NAMES = ['建筑图', '结构图', '机电图', '规范', '其他'] as const
const DOC_STATUS_NAMES = ['已收', '缺失', '待确认'] as const
/** docType → docStatus（0=已收 1=缺失 2=待确认），与 readiness 口径一致：已收数/5 取整 */
const mockReadinessData: Record<number, { items: { docType: number; status: number }[]; readiness: number }> = {
  1: {
    items: [0, 1, 2, 3, 4].map((docType) => ({ docType, status: 0 })),
    readiness: 100
  },
  2: {
    items: [
      { docType: 0, status: 0 },
      { docType: 1, status: 0 },
      { docType: 2, status: 0 },
      { docType: 3, status: 0 },
      { docType: 4, status: 1 }
    ],
    readiness: 80
  },
  3: {
    items: [
      { docType: 0, status: 0 },
      { docType: 1, status: 0 },
      { docType: 2, status: 2 },
      { docType: 3, status: 0 },
      { docType: 4, status: 1 }
    ],
    readiness: 60
  }
}

function recalcReadiness(projectId: number): void {
  const data = mockReadinessData[projectId]
  if (!data) return
  const received = data.items.filter((i) => i.status === 0).length
  data.readiness = Math.round((received / data.items.length) * 100)
}

const mockDocumentRows: DocumentDto[] = [
  { id: 1, projectId: 1, fileName: '建筑平面图_v3.dwg', docType: 0, docTypeName: '建筑图', storageKey: 'p1/arch.dwg', docStatus: 0, docStatusName: '已收', uploadedBy: '2', uploadedAt: daysAgo(12), url: null },
  { id: 2, projectId: 1, fileName: '结构计算书.pdf', docType: 1, docTypeName: '结构图', storageKey: 'p1/struct.pdf', docStatus: 0, docStatusName: '已收', uploadedBy: '2', uploadedAt: daysAgo(12), url: null },
  { id: 3, projectId: 1, fileName: '机电点位表.xlsx', docType: 2, docTypeName: '机电图', storageKey: 'p1/mep.xlsx', docStatus: 0, docStatusName: '已收', uploadedBy: '3', uploadedAt: daysAgo(10), url: null },
  { id: 4, projectId: 1, fileName: '建模规范.docx', docType: 3, docTypeName: '规范', storageKey: 'p1/std.docx', docStatus: 0, docStatusName: '已收', uploadedBy: '2', uploadedAt: daysAgo(15), url: null },
  { id: 5, projectId: 2, fileName: '商业体立面图.dwg', docType: 0, docTypeName: '建筑图', storageKey: 'p2/arch.dwg', docStatus: 0, docStatusName: '已收', uploadedBy: '2', uploadedAt: daysAgo(9), url: null },
  { id: 6, projectId: 2, fileName: '结构施工图.pdf', docType: 1, docTypeName: '结构图', storageKey: 'p2/struct.pdf', docStatus: 0, docStatusName: '已收', uploadedBy: '2', uploadedAt: daysAgo(9), url: null },
  { id: 7, projectId: 2, fileName: '管线综合图.dwg', docType: 2, docTypeName: '机电图', storageKey: 'p2/mep.dwg', docStatus: 0, docStatusName: '已收', uploadedBy: '5', uploadedAt: daysAgo(7), url: null },
  { id: 8, projectId: 3, fileName: '住宅总平面.dwg', docType: 0, docTypeName: '建筑图', storageKey: 'p3/arch.dwg', docStatus: 0, docStatusName: '已收', uploadedBy: '2', uploadedAt: daysAgo(18), url: null },
  { id: 9, projectId: 3, fileName: '地下室结构图.pdf', docType: 1, docTypeName: '结构图', storageKey: 'p3/struct.pdf', docStatus: 0, docStatusName: '已收', uploadedBy: '2', uploadedAt: daysAgo(18), url: null }
]

let mockDocumentIdSeq = 100

export async function mockDocuments(projectId: number): Promise<DocumentDto[]> {
  return Promise.resolve(mockDocumentRows.filter((d) => d.projectId === projectId))
}

export async function mockReadiness(projectId: number): Promise<ProjectReadiness> {
  const data = mockReadinessData[projectId]
  if (!data) throw new Error('项目不存在')
  return Promise.resolve({
    projectId,
    readiness: data.readiness,
    items: data.items.map((i) => ({
      docType: i.docType,
      docTypeName: DOC_TYPE_NAMES[i.docType] ?? '其他',
      status: i.status,
      statusName: DOC_STATUS_NAMES[i.status] ?? '待确认'
    })),
    gatePassed: data.readiness >= 95
  })
}

export async function mockUploadDocument(params: UploadDocumentParams): Promise<DocumentDto> {
  if (!isAllowedDocFile(params.file.name)) {
    throw new Error('不支持的文件类型（仅 dwg/pdf/doc/docx/xlsx/jpg/png）')
  }
  params.onUploadProgress?.(30)
  await delay(300)
  params.onUploadProgress?.(70)
  await delay(200)
  const data = mockReadinessData[params.projectId]
  const docType = params.docType ?? 4
  const row: DocumentDto = {
    id: ++mockDocumentIdSeq,
    projectId: params.projectId,
    fileName: params.file.name,
    docType,
    docTypeName: DOC_TYPE_NAMES[docType] ?? '其他',
    storageKey: `mock/${params.projectId}/${params.file.name}`,
    docStatus: 0,
    docStatusName: '已收',
    uploadedBy: '1',
    uploadedAt: new Date().toISOString(),
    url: null
  }
  mockDocumentRows.push(row)
  if (data) {
    const item = data.items.find((i) => i.docType === docType)
    if (item) item.status = 0
    recalcReadiness(params.projectId)
  }
  params.onUploadProgress?.(100)
  return Promise.resolve(row)
}
