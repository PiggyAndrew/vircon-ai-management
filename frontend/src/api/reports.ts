import http from './http'
import { mockMonthlyReport } from './mock'

const useMock = import.meta.env.VITE_USE_MOCK === 'true'

export interface TeamMonthly {
  teamId: number
  teamName: string
  completedTasks: number
  standardHours: number
  actualHours: number
  overdueCount: number
}

export interface DailyTask {
  date: string
  completed: number
}

export interface MonthlyReport {
  year: number
  month: number
  totalTasks: number
  completedTasks: number
  overdueCount: number
  standardHours: number
  actualHours: number
  byTeam: TeamMonthly[]
  dailyCompleted: DailyTask[]
}

export async function getMonthlyReport(year: number, month: number): Promise<MonthlyReport> {
  if (useMock) return mockMonthlyReport(year, month)
  return http.get('/reports/monthly', { params: { year, month } }) as Promise<MonthlyReport>
}