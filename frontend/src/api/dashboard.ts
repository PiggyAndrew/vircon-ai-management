import http from './http'
import { mockOverview } from './mock'
import * as signalR from '@microsoft/signalr'

const useMock = import.meta.env.VITE_USE_MOCK === 'true'

export type DashboardRating = 'Green' | 'Yellow' | 'Red'

export interface DashboardSummary {
  totalTasks: number
  inProgress: number
  done: number
  doneThisWeek: number
  overdue: number
}

export interface ProjectBrief {
  projectId: number
  code: string
  name: string
  clientName: string
  status: string
}

export interface MatrixCell {
  projectId: number
  taskCount: number
  doneCount: number
  completionRate: number
  overdueCount: number
  rating: DashboardRating
}

export interface TeamMatrixRow {
  teamId: number
  teamName: string
  kind: 'HK' | 'SZ'
  pairTeamId: number
  cells: MatrixCell[]
}

export interface DashboardOverview {
  summary: DashboardSummary
  matrix: { projects: ProjectBrief[]; rows: TeamMatrixRow[] }
  generatedAt: string
}

export interface DashboardUpdatePayload {
  event: string
  at: string
  projectCodes: string[]
  reason?: string
}

export async function getOverview(): Promise<DashboardOverview> {
  if (useMock) return mockOverview()
  return http.get('/dashboard/overview') as Promise<DashboardOverview>
}

export interface DashboardSubscription {
  stop: () => void
}

export function createDashboardConnection(onUpdate: (payload: DashboardUpdatePayload) => void): DashboardSubscription {
  if (useMock) {
    const timer = window.setInterval(() => {
      onUpdate({ event: 'dashboard.updated', at: new Date().toISOString(), projectCodes: [], reason: 'mock-refresh' })
    }, 30000)
    return { stop: () => window.clearInterval(timer) }
  }

  const connection = new signalR.HubConnectionBuilder()
    .withUrl('/hubs/dashboard')
    .withAutomaticReconnect()
    .build()

  connection.on('dashboard.updated', (payload: DashboardUpdatePayload) => onUpdate(payload))
  connection.start().catch(() => {
    // 连接失败静默处理，前端仍可用手动刷新
  })

  return {
    stop: () => {
      void connection.stop()
    }
  }
}