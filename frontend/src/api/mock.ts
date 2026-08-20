import type { AuthResult } from './auth'
import type { DashboardOverview } from './dashboard'
import type { OrderDto, OrderSyncResult } from './orders'
import type { TimesheetDto, TimesheetQuery, CreateTimesheetRequest } from './timesheets'
import type { MonthlyReport } from './reports'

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
