import http from './http'
import { mockTimesheets, createMockTimesheet } from './mock'

const useMock = import.meta.env.VITE_USE_MOCK === 'true'

export interface TimesheetDto {
  id: number
  userId: string
  userDisplayName: string
  projectId: number
  projectCode: string
  projectName: string
  taskId: number | null
  workDate: string
  hours: number
  note?: string
}

export interface CreateTimesheetRequest {
  projectId: number
  taskId?: number | null
  workDate: string
  hours: number
  note?: string
}

export interface TimesheetQuery {
  projectId?: number
  from?: string
  to?: string
}

export async function getTimesheets(query?: TimesheetQuery): Promise<TimesheetDto[]> {
  if (useMock) return mockTimesheets(query)
  return http.get('/timesheets', { params: query }) as Promise<TimesheetDto[]>
}

export async function createTimesheet(request: CreateTimesheetRequest): Promise<TimesheetDto> {
  if (useMock) return createMockTimesheet(request)
  return http.post('/timesheets', request) as Promise<TimesheetDto>
}